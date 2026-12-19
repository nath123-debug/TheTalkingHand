using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TheTalkingHand.Models;

namespace TheTalkingHand.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<GestureClass> GestureClasses => Set<GestureClass>();
        public DbSet<TranslationHistory> TranslationHistories => Set<TranslationHistory>();
        public DbSet<SystemFeedback> SystemFeedbacks => Set<SystemFeedback>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            
            builder.Entity<ApplicationUser>().ToTable("Users");

            
            builder.Entity<GestureClass>()
                .HasIndex(g => g.GestureName)
                .IsUnique();

            builder.Entity<TranslationHistory>()
                .HasIndex(t => t.CreatedAt);

            builder.Entity<TranslationHistory>()
                .HasOne(t => t.User)
                .WithMany(u => u.TranslationHistories)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<TranslationHistory>()
                .HasOne(t => t.GestureClass)
                .WithMany(g => g.TranslationHistories)
                .HasForeignKey(t => t.GestureClassId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<SystemFeedback>()
                .HasOne(f => f.User)
                .WithMany(u => u.SystemFeedbacks)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}