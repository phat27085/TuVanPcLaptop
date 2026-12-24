using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TuVanPcLaptop.Models;

namespace TuVanPcLaptop.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Major> Majors => Set<Major>();
        public DbSet<Software> Softwares => Set<Software>();
        public DbSet<MajorSoftware> MajorSoftwares => Set<MajorSoftware>();
        public DbSet<Laptop> Laptops => Set<Laptop>();
        public DbSet<PcComponent> PcComponents => Set<PcComponent>();
        public DbSet<SavedBuild> SavedBuilds => Set<SavedBuild>();
        public DbSet<SavedBuildItem> SavedBuildItems => Set<SavedBuildItem>();
        public DbSet<FavoriteLaptop> FavoriteLaptops => Set<FavoriteLaptop>();
        public DbSet<ConsultationLog> ConsultationLogs => Set<ConsultationLog>();
        public DbSet<SavedBuildLike> SavedBuildLikes => Set<SavedBuildLike>();
        public DbSet<RecommendationFeedback> RecommendationFeedbacks => Set<RecommendationFeedback>();
        public DbSet<Guide> Guides => Set<Guide>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Major>(entity =>
            {
                entity.ToTable("Majors");
                entity.HasIndex(e => e.Code).IsUnique();
            });

            builder.Entity<Software>(entity =>
            {
                entity.ToTable("Softwares");
                entity.HasIndex(e => e.Name).IsUnique();
            });

            builder.Entity<MajorSoftware>(entity =>
            {
                entity.ToTable("MajorSoftwares");
                entity.HasKey(e => new { e.MajorId, e.SoftwareId });

                entity.HasOne(e => e.Major)
                    .WithMany(m => m.MajorSoftwares)
                    .HasForeignKey(e => e.MajorId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Software)
                    .WithMany(s => s.MajorSoftwares)
                    .HasForeignKey(e => e.SoftwareId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Laptop>(entity =>
            {
                entity.ToTable("Laptops");
                entity.Property(e => e.PriceVnd).HasColumnType("decimal(18,0)");
                entity.Property(e => e.ScreenSizeInch).HasColumnType("decimal(4,1)");
                entity.Property(e => e.WeightKg).HasColumnType("decimal(4,2)");
                entity.Property(e => e.BatteryHours).HasColumnType("decimal(4,1)");
                entity.HasIndex(e => e.PriceVnd);
            });

            builder.Entity<PcComponent>(entity =>
            {
                entity.ToTable("PcComponents");
                entity.Property(e => e.PriceVnd).HasColumnType("decimal(18,0)");
                entity.HasIndex(e => new { e.Category, e.Socket, e.RamType });
            });

            builder.Entity<SavedBuild>(entity =>
            {
                entity.ToTable("SavedBuilds");
                entity.HasIndex(e => e.ShareCode).IsUnique();
                entity.Property(e => e.TotalPrice).HasColumnType("decimal(18,0)");

                entity.HasOne(e => e.User)
                    .WithMany(u => u.SavedBuilds)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Major)
                    .WithMany(m => m.SavedBuilds)
                    .HasForeignKey(e => e.MajorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<SavedBuildItem>(entity =>
            {
                entity.ToTable("SavedBuildItems");
                entity.Property(e => e.UnitPriceVnd).HasColumnType("decimal(18,0)");

                entity.HasOne(e => e.SavedBuild)
                    .WithMany(b => b.Items)
                    .HasForeignKey(e => e.SavedBuildId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.PcComponent)
                    .WithMany(c => c.SavedBuildItems)
                    .HasForeignKey(e => e.PcComponentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<FavoriteLaptop>(entity =>
            {
                entity.ToTable("FavoriteLaptops");
                entity.HasIndex(e => new { e.UserId, e.LaptopId }).IsUnique();

                entity.HasOne(e => e.User)
                    .WithMany(u => u.FavoriteLaptops)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Laptop)
                    .WithMany(l => l.FavoriteLaptops)
                    .HasForeignKey(e => e.LaptopId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<ConsultationLog>(entity =>
            {
                entity.ToTable("ConsultationLogs");
                entity.Property(e => e.BudgetVnd).HasColumnType("decimal(18,0)");
                entity.HasIndex(e => new { e.MajorId, e.CreatedAt });

                entity.HasOne(e => e.User)
                    .WithMany(u => u.ConsultationLogs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Major)
                    .WithMany(m => m.ConsultationLogs)
                    .HasForeignKey(e => e.MajorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<SavedBuildLike>(entity =>
            {
                entity.ToTable("SavedBuildLikes");
                entity.HasKey(e => new { e.UserId, e.SavedBuildId });

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.SavedBuild)
                    .WithMany(b => b.Likes)
                    .HasForeignKey(e => e.SavedBuildId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<RecommendationFeedback>(entity =>
            {
                entity.ToTable("RecommendationFeedbacks");

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Major)
                    .WithMany()
                    .HasForeignKey(e => e.MajorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<Guide>(entity =>
            {
                entity.ToTable("Guides");
                entity.HasIndex(e => e.Slug).IsUnique();
                entity.HasIndex(e => new { e.Category, e.IsPublished });
            });
        }
    }
}
