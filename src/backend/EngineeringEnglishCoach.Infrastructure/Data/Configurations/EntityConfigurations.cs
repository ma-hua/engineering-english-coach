using EngineeringEnglishCoach.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EngineeringEnglishCoach.Infrastructure.Data.Configurations;

public class WordConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Term).IsRequired().HasMaxLength(200);
        builder.Property(w => w.Meaning).IsRequired().HasMaxLength(1000);
        builder.Property(w => w.ChineseMeaning).HasMaxLength(1000);
        builder.Property(w => w.Category).IsRequired();
        builder.Property(w => w.Difficulty).IsRequired();
        builder.Property(w => w.Source).HasMaxLength(500);
        builder.Property(w => w.Notes).HasMaxLength(2000);
        builder.Property(w => w.TagsJson).HasDefaultValue("[]");
        builder.Property(w => w.CreatedAt).IsRequired();
        builder.Property(w => w.UpdatedAt).IsRequired();

        builder.HasIndex(w => w.Term);
        builder.HasIndex(w => w.Category);

        var reviewsNav = builder.HasMany(w => w.Reviews)
            .WithOne(r => r.Word)
            .HasForeignKey(r => r.WordId)
            .OnDelete(DeleteBehavior.Cascade)
            .Metadata;
        reviewsNav.PrincipalToDependent!.SetField("_reviews");
        reviewsNav.PrincipalToDependent!.SetPropertyAccessMode(PropertyAccessMode.Field);

        var examplesNav = builder.HasMany(w => w.AIExamples)
            .WithOne(e => e.Word)
            .HasForeignKey(e => e.WordId)
            .OnDelete(DeleteBehavior.Cascade)
            .Metadata;
        examplesNav.PrincipalToDependent!.SetField("_aiExamples");
        examplesNav.PrincipalToDependent!.SetPropertyAccessMode(PropertyAccessMode.Field);

        var wrongWordsNav = builder.HasMany(w => w.WrongWordEntries)
            .WithOne(w => w.Word)
            .HasForeignKey(w => w.WordId)
            .OnDelete(DeleteBehavior.Cascade)
            .Metadata;
        wrongWordsNav.PrincipalToDependent!.SetField("_wrongWordEntries");
        wrongWordsNav.PrincipalToDependent!.SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class WordReviewConfiguration : IEntityTypeConfiguration<WordReview>
{
    public void Configure(EntityTypeBuilder<WordReview> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Result).IsRequired();
        builder.Property(r => r.ReviewedAt).IsRequired();
        builder.Property(r => r.EasinessFactor).IsRequired();
        builder.Property(r => r.Interval).IsRequired();
        builder.Property(r => r.Repetitions).IsRequired();
        builder.Property(r => r.NextReviewDate).IsRequired();

        builder.HasIndex(r => r.WordId);
        builder.HasIndex(r => r.NextReviewDate);
    }
}

public class AIExampleConfiguration : IEntityTypeConfiguration<AIExample>
{
    public void Configure(EntityTypeBuilder<AIExample> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Sentence).IsRequired().HasMaxLength(2000);
        builder.Property(e => e.Context).IsRequired();
        builder.Property(e => e.GeneratedAt).IsRequired();
        builder.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasIndex(e => new { e.WordId, e.Context, e.IsActive });
    }
}

public class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.UserRole).IsRequired();
        builder.Property(c => c.Scenario).IsRequired();
        builder.Property(c => c.CounterpartRole).IsRequired();
        builder.Property(c => c.MeetingActivity).IsRequired();
        builder.Property(c => c.DifficultyProfile).IsRequired();
        builder.Property(c => c.StartedAt).IsRequired();

        builder.HasMany(c => c.Messages)
            .WithOne(m => m.Conversation)
            .HasForeignKey(m => m.ConversationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class ConversationMessageConfiguration : IEntityTypeConfiguration<ConversationMessage>
{
    public void Configure(EntityTypeBuilder<ConversationMessage> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Role).IsRequired().HasMaxLength(20);
        builder.Property(m => m.Content).IsRequired().HasMaxLength(5000);
        builder.Property(m => m.GrammarFeedback).HasMaxLength(1000);
        builder.Property(m => m.VocabularyFeedback).HasMaxLength(1000);
        builder.Property(m => m.BetterWording).HasMaxLength(1000);
        builder.Property(m => m.SentAt).IsRequired();

        builder.HasIndex(m => m.ConversationId);
    }
}

public class PhraseConfiguration : IEntityTypeConfiguration<Phrase>
{
    public void Configure(EntityTypeBuilder<Phrase> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Text).IsRequired().HasMaxLength(500);
        builder.Property(p => p.Meaning).IsRequired().HasMaxLength(1000);
        builder.Property(p => p.Explanation).IsRequired().HasMaxLength(2000);
        builder.Property(p => p.ExamplesJson).HasDefaultValue("[]");
        builder.Property(p => p.Category).IsRequired();
        builder.Property(p => p.CreatedAt).IsRequired();

        builder.HasIndex(p => p.Text);
        builder.HasIndex(p => p.Category);

        builder.Ignore(p => p.AIExamples);
    }
}

public class WrongWordEntryConfiguration : IEntityTypeConfiguration<WrongWordEntry>
{
    public void Configure(EntityTypeBuilder<WrongWordEntry> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.FailureCount).IsRequired();
        builder.Property(w => w.LastFailedAt).IsRequired();
        builder.Property(w => w.IsResolved).IsRequired().HasDefaultValue(false);

        builder.HasIndex(w => w.WordId).IsUnique();
        builder.HasIndex(w => w.IsResolved);
    }
}
