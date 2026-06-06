namespace EngineeringEnglishCoach.Domain.Entities;

public class WrongWordEntry
{
    public int Id { get; private set; }
    public int WordId { get; private set; }
    public int FailureCount { get; private set; }
    public DateTime LastFailedAt { get; private set; }
    public bool IsResolved { get; private set; }

    public Word Word { get; private set; } = null!;

    // EF Core constructor
    private WrongWordEntry() { }

    public static WrongWordEntry Create(int wordId)
    {
        return new WrongWordEntry
        {
            WordId = wordId,
            FailureCount = 1,
            LastFailedAt = DateTime.UtcNow,
            IsResolved = false
        };
    }

    public void RecordFailure()
    {
        FailureCount++;
        LastFailedAt = DateTime.UtcNow;
        IsResolved = false;
    }

    public void MarkResolved() => IsResolved = true;
}
