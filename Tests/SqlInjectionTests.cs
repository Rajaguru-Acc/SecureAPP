using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using System.Threading.Tasks;
using Xunit;

namespace SafeVault.Tests
{
    public class SqlInjectionTests
    {
        private SafeVaultContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<SafeVaultContext>()
                .UseInMemoryDatabase(databaseName: "TestDb")
                .Options;
            var context = new SafeVaultContext(options);
            context.Users.Add(new User { Username = "admin", Email = "admin@safevault.com" });
            context.SaveChanges();
            return context;
        }

        [Theory]
        [InlineData("admin")] // normal
        [InlineData("' OR 1=1 --")] // classic SQL injection
        [InlineData("admin'; DROP TABLE Users; --")] // attempt to break query
        public async Task SearchUser_ShouldNotBeVulnerableToSqlInjection(string input)
        {
            using var context = GetInMemoryContext();
            var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == input);
            if (input == "admin")
                Assert.NotNull(user);
            else
                Assert.Null(user); // Should not find a user for injection attempts
        }
    }
}
