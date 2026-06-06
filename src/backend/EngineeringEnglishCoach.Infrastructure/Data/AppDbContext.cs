using EngineeringEnglishCoach.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EngineeringEnglishCoach.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Word> Words => Set<Word>();
    public DbSet<WordReview> WordReviews => Set<WordReview>();
    public DbSet<AIExample> AIExamples => Set<AIExample>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<ConversationMessage> ConversationMessages => Set<ConversationMessage>();
    public DbSet<Phrase> Phrases => Set<Phrase>();
    public DbSet<WrongWordEntry> WrongWordEntries => Set<WrongWordEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
