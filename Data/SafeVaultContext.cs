using Microsoft.EntityFrameworkCore;

namespace SafeVault.Data
{
    public class SafeVaultContext : DbContext
    {
        public SafeVaultContext(DbContextOptions<SafeVaultContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
