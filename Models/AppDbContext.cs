using Microsoft.EntityFrameworkCore;

namespace HikeD.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Trail> Trails { get; set; }
        public DbSet<TrailImage> TrailImages { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<TripChecklist> TripChecklists { get; set; }
        public DbSet<Emergency> Emergencies { get; set; }
        public DbSet<HazardReport> HazardReports { get; set; }
        public DbSet<RescueTeam> RescueTeams { get; set; }
        public DbSet<CommunityPost> CommunityPosts { get; set; }
        public DbSet<CommunityComment> CommunityComments { get; set; }
        public DbSet<PostLike> PostLikes { get; set; }
        public DbSet<MarketplaceListing> MarketplaceListings { get; set; }
        public DbSet<TripTracking> TripTrackings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Trail -> TrailImages relationship
            modelBuilder.Entity<TrailImage>()
                .HasOne(i => i.Trail)
                .WithMany(t => t.Images)
                .HasForeignKey(i => i.TrailId)
                .OnDelete(DeleteBehavior.Cascade);

            // Fix decimal precision warning
            modelBuilder.Entity<MarketplaceListing>()
                .Property(m => m.Price)
                .HasColumnType("decimal(18,2)");

            // Fix cascade cycle: TripTracking -> Trips NO CASCADE
            modelBuilder.Entity<TripTracking>()
                .HasOne<Trip>()
                .WithMany()
                .HasForeignKey(t => t.TripId)
                .OnDelete(DeleteBehavior.NoAction);

            // Fix cascade cycle: TripTracking -> Users NO CASCADE
            modelBuilder.Entity<TripTracking>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}