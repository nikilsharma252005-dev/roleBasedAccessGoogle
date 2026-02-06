using Microsoft.EntityFrameworkCore;

namespace roleBasedAccessGoogle.Models
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<User> Users { get; set; } = null!;
        public virtual DbSet<UserDashboardPermission> UserDashboardPermissions { get; set; } = null!;
        public virtual DbSet<Dashboard> Dashboards { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).HasMaxLength(100).IsRequired();
                entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();

                entity.HasMany(u => u.UserDashboardPermissions)
                      .WithOne(p => p.User)
                      .HasForeignKey(p => p.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // UserDashboardPermission
            modelBuilder.Entity<UserDashboardPermission>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.DashboardId });
                entity.HasOne(p => p.Dashboard)
                      .WithMany()
                      .HasForeignKey(p => p.DashboardId);
            });

            // Dashboard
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
