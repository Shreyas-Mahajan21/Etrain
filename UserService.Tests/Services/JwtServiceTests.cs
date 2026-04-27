using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace UserService.Tests.Services
{
    [TestFixture]
    public class JwtServiceTests
    {
        private JwtService CreateService()
        {
            var config = new Mock<IConfiguration>();
            config.Setup(c => c["Jwt:Key"]).Returns("THIS_IS_SECRET_KEY_MORE_ADDITION_TO_THIS_12345");
            config.Setup(c => c["Jwt:Issuer"]).Returns("RailRes");
            return new JwtService(config.Object);
        }

        [Test]
        public void GenerateToken_ValidUser_ReturnsNonEmptyToken()
        {
            var service = CreateService();
            var user = new User { Id = 1, Email = "test@test.com", Role = "Passenger" };

            var token = service.GenerateToken(user);

            Assert.That(token, Is.Not.Null.And.Not.Empty);
        }

        [Test]
        public void GenerateToken_ContainsCorrectClaims()
        {
            var service = CreateService();
            var user = new User { Id = 42, Email = "test@test.com", Role = "Admin" };

            var token = service.GenerateToken(user);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.That(jwt.Claims.First(c => c.Type == "id").Value, Is.EqualTo("42"));
            Assert.That(jwt.Claims.First(c => c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").Value, Is.EqualTo("test@test.com"));
            Assert.That(jwt.Claims.First(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role").Value, Is.EqualTo("Admin"));
        }

        [Test]
        public void GenerateToken_HasCorrectIssuer()
        {
            var service = CreateService();
            var user = new User { Id = 1, Email = "test@test.com", Role = "Passenger" };

            var token = service.GenerateToken(user);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.That(jwt.Issuer, Is.EqualTo("RailRes"));
        }

        [Test]
        public void GenerateToken_ExpiresInTwoHours()
        {
            var service = CreateService();
            var user = new User { Id = 1, Email = "test@test.com", Role = "Passenger" };

            var before = DateTime.UtcNow.AddHours(2).AddMinutes(-1);
            var token = service.GenerateToken(user);
            var after = DateTime.UtcNow.AddHours(2).AddMinutes(1);

            var handler = new JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(token);

            Assert.That(jwt.ValidTo, Is.InRange(before, after));
        }
    }
}
