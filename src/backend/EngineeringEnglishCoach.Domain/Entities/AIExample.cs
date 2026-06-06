using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Entities;

public class AIExample
{
    public int Id { get; private set; }
    public int WordId { get; private set; }
    public AIExampleContext Context { get; private set; }
    public string Sentence { get; private set; } = string.Empty;
    public DateTime GeneratedAt { get; private set; }
    public bool IsActive { get; private set; }

    public Word Word { get; private set; } = null!;

    // EF Core constructor
    private AIExample() { }

    public static AIExample Create(int wordId, AIExampleContext context, string sentence)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sentence);

        return new AIExample
        {
            WordId = wordId,
            Context = context,
            Sentence = sentence.Trim(),
            GeneratedAt = DateTime.UtcNow,
            IsActive = true
        };
    }

    public void Deactivate() => IsActive = false;
}
