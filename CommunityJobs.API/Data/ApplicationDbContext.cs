using CommunityJobs.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CommunityJobs.API.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        // Database tables
        public DbSet<Province> Provinces { get; set; }
        public DbSet<Town> Towns { get; set; }
        public DbSet<Surburb> Surbubs { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobImage> JobImages { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder) {

            // Prevent users from saving the same job twice
            base.OnModelCreating(builder);

            builder.Entity<SavedJob>().HasIndex(s => new { s.UserId, s.JobId }).IsUnique();

            // Configure decimal

            builder.Entity<Job>().Property(J => J.PaymentAmount).HasPrecision(10, 2);
        }
        
    }
}
