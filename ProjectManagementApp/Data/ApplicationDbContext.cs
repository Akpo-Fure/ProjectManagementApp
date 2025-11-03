using Microsoft.EntityFrameworkCore;
using ProjectManagementApp.Models.Entities;

namespace ProjectManagementApp.Data
{
    public class ApplicationDbContext: DbContext
        
    {
            
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        }


    }
}
