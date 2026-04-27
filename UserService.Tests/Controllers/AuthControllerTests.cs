using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NUnit.Framework;
using UserService.Tests.Helpers;

namespace UserService.Tests.Controllers
{
    [TestFixture]
    public class AuthControllerTests
    {
        private AuthController CreateController(UserDbContext db)
        {
            var config = new Mock<IConfiguration>();
            config.Setup(c => c["Jwt:Key"]).Returns("THIS_IS_SECRET_KEY_MORE_ADDITION_TO_THIS_12345");
            config.Setup(c => c["Jwt:Issuer"]).Returns("RailRes");

            var jwt = new JwtService(config.Object);
            var repo = new UserRepository(db);
            var logger = NullLogger<AuthController>.Instance;
            var emailClient = new Mock<IEmailClient>().Object;
            return new AuthController(repo, jwt, logger, emailClient);
        }

        // ── Register ────────────────────────────────────────────────

        [Test]
        public async Task Register_NewUser_ReturnsOk()
        {
            using var db = DbHelper.CreateInMemoryDb(nameof(Register_NewUser_ReturnsOk));
            var controller = CreateController(db);

            var req = new RegisterRequest { Name = "Alice", Email = "alice@test.com", Password = "Pass@123", ConfirmPassword = "Pass@123" };

            var result = await controller.Register(req);

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            var user = ok!.Value as User;
            Assert.That(user, Is.Not.Null);
            Assert.That(user!.Email, Is.EqualTo("alice@test.com"));
            Assert.That(user.Role, Is.EqualTo("Passenger"));
        }

        [Test]
        public async Task Register_DuplicateEmail_ReturnsBadRequest()
        {
            using var db = DbHelper.CreateInMemoryDb(nameof(Register_DuplicateEmail_ReturnsBadRequest));
            db.Userss.Add(new User { Name = "Alice", Email = "alice@test.com", Password = "Pass@123", Role = "Passenger" });
            await db.SaveChangesAsync();

            var controller = CreateController(db);
            var req = new RegisterRequest { Name = "Alice2", Email = "alice@test.com", Password = "Pass@456", ConfirmPassword = "Pass@456" };

            var result = await controller.Register(req);

            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Email already exists."));
        }

        // ── Login ────────────────────────────────────────────────────

        [Test]
        public async Task Login_ValidCredentials_ReturnsTokenAndRole()
        {
            using var db = DbHelper.CreateInMemoryDb(nameof(Login_ValidCredentials_ReturnsTokenAndRole));
            db.Userss.Add(new User { Name = "Bob", Email = "bob@test.com", Password = "secret", Role = "Passenger" });
            await db.SaveChangesAsync();

            var controller = CreateController(db);
            var req = new LoginRequest { Email = "bob@test.com", Password = "secret" };

            var result = await controller.Login(req);

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            var json = ok!.Value!.ToString()!;
            Assert.That(json, Does.Contain("token"));
            Assert.That(json, Does.Contain("Passenger"));
        }

        [Test]
        public async Task Login_WrongPassword_ReturnsUnauthorized()
        {
            using var db = DbHelper.CreateInMemoryDb(nameof(Login_WrongPassword_ReturnsUnauthorized));
            db.Userss.Add(new User { Name = "Bob", Email = "bob@test.com", Password = "secret", Role = "Passenger" });
            await db.SaveChangesAsync();

            var controller = CreateController(db);
            var req = new LoginRequest { Email = "bob@test.com", Password = "wrongpass" };

            var result = await controller.Login(req);

            Assert.That(result, Is.InstanceOf<UnauthorizedResult>());
        }

        [Test]
        public async Task Login_NonExistentUser_ReturnsUnauthorized()
        {
            using var db = DbHelper.CreateInMemoryDb(nameof(Login_NonExistentUser_ReturnsUnauthorized));
            var controller = CreateController(db);
            var req = new LoginRequest { Email = "nobody@test.com", Password = "pass" };

            var result = await controller.Login(req);

            Assert.That(result, Is.InstanceOf<UnauthorizedResult>());
        }

        // ── RegisterAdmin ────────────────────────────────────────────

        [Test]
        public async Task RegisterAdmin_NewEmail_ReturnsOkWithAdminRole()
        {
            using var db = DbHelper.CreateInMemoryDb(nameof(RegisterAdmin_NewEmail_ReturnsOkWithAdminRole));
            var controller = CreateController(db);
            var req = new RegisterRequest { Name = "Admin1", Email = "admin@test.com", Password = "Admin@123", ConfirmPassword = "Admin@123" };

            var result = await controller.RegisterAdmin(req);

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            var user = ok!.Value as User;
            Assert.That(user, Is.Not.Null);
            Assert.That(user!.Role, Is.EqualTo("Admin"));
        }

        [Test]
        public async Task RegisterAdmin_DuplicateEmail_ReturnsBadRequest()
        {
            using var db = DbHelper.CreateInMemoryDb(nameof(RegisterAdmin_DuplicateEmail_ReturnsBadRequest));
            db.Userss.Add(new User { Name = "Admin1", Email = "admin@test.com", Password = "Admin@123", Role = "Admin" });
            await db.SaveChangesAsync();

            var controller = CreateController(db);
            var req = new RegisterRequest { Name = "Admin2", Email = "admin@test.com", Password = "Admin@456", ConfirmPassword = "Admin@456" };

            var result = await controller.RegisterAdmin(req);

            var bad = result as BadRequestObjectResult;
            Assert.That(bad, Is.Not.Null);
            Assert.That(bad!.Value, Is.EqualTo("Email already exists."));
        }
    }
}
