
using Microsoft.EntityFrameworkCore;
using Modulo.Models;

namespace Modulo.Data
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<SenhaResetToken> senhaResetTokens { get; set; }
    }
}