using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data;

public class TutorDbContext : DbContext
{
    public TutorDbContext(DbContextOptions<TutorDbContext> options) : base(options)
    {
    }

    public DbSet<TestAttempt> TestAttempts { get; set; }
    public DbSet<UserAnswer> UserAnswers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships
        modelBuilder.Entity<TestAttempt>()
            .HasMany(t => t.UserAnswers)
            .WithOne(u => u.TestAttempt)
            .HasForeignKey(u => u.AttemptId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
