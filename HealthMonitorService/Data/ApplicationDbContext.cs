using Microsoft.EntityFrameworkCore;
using HealthMonitorService.Models;

namespace HealthMonitorService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<UrlMonitorTarget> UrlMonitorTargets { get; set; }
        public DbSet<UrlMonitorResult> UrlMonitorResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UrlMonitorTarget>()
                .ToTable("UrlMonitorTarget");

            modelBuilder.Entity<UrlMonitorResult>()
                .ToTable("UrlMonitorResult");
        }
    }
}
