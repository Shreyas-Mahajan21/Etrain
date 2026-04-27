using Microsoft.EntityFrameworkCore;

namespace UserService.Tests.Helpers
{
    public static class DbHelper
    {
        public static UserDbContext CreateInMemoryDb(string dbName)
        {
            var options = new DbContextOptionsBuilder<UserDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new UserDbContext(options);
        }
    }
}
