using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace roleBasedAccessGoogle.Models
{
    public partial class DashboardContext : DbContext
    {
        public DashboardContext() { }

        public DashboardContext(DbContextOptions<DashboardContext> options)
            : base(options) { }

        // Use existing table "Dashboards" instead of DashboardUrls
        public virtual DbSet<Dashboard> Dashboards { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning Move connection string to appsettings.json for security
            => optionsBuilder.UseSqlServer("Server=NIKIL\\SQLEXPRESS06;Database=RoleDashboardDB;Trusted_Connection=True;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Map Dashboard entity to existing table
            modelBuilder.Entity<Dashboard>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DashboardName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.DashboardUrl).IsRequired();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
