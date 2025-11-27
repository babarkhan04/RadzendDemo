using Microsoft.EntityFrameworkCore;
using RadzendDemo.Models;

namespace RadzendDemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Students> Students { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Students>().ToTable("Students"); // Ensure table name is correct
        }

    }
}
