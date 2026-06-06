using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Entities;

public class Word
{
    private readonly List<WordReview> _reviews = new();
    private readonly List<AIExample> _aiExamples = new();
    private readonly List<WrongWordEntry> _wrongWordEntries = new();
    private readonly List<string> _tags = new();

    public int Id { get; private set; }
    public string Term { get; private set; } = string.Empty;
    public string Meaning { get; private set; } = string.Empty;
    public string? ChineseMeaning { get; private set; }
    public WordCategory Category { get; private set; }
    public WordDifficulty Difficulty { get; private set; }
    public string? Source { get; private set; }
    public string? Notes { get; private set; }
    public string TagsJson { get; private set; } = "[]";
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public IReadOnlyCollection<WordReview> Reviews => _reviews.AsReadOnly();
    public IReadOnlyCollection<AIExample> AIExamples => _aiExamples.AsReadOnly();
    public IReadOnlyCollection<WrongWordEntry> WrongWordEntries => _wrongWordEntries.AsReadOnly();

    // EF Core constructor
    private Word() { }

    public static Word Create(
        string term,
        string meaning,
        WordCategory category,
        WordDifficulty difficulty,
        string? source = null,
        string? notes = null,
        string? chineseMeaning = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        ArgumentException.ThrowIfNullOrWhiteSpace(meaning);

        return new Word
        {
            Term = term.Trim(),
            Meaning = meaning.Trim(),
            ChineseMeaning = chineseMeaning?.Trim(),
            Category = category,
            Difficulty = difficulty,
            Source = source?.Trim(),
            Notes = notes?.Trim(),
            TagsJson = "[]",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string term,
        string meaning,
        WordCategory category,
        WordDifficulty difficulty,
        string? source,
        string? notes,
        string? chineseMeaning = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(term);
        ArgumentException.ThrowIfNullOrWhiteSpace(meaning);

        Term = term.Trim();
        Meaning = meaning.Trim();
        ChineseMeaning = chineseMeaning?.Trim();
        Category = category;
        Difficulty = difficulty;
        Source = source?.Trim();
        Notes = notes?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetTags(IEnumerable<string> tags)
    {
        _tags.Clear();
        _tags.AddRange(tags.Select(t => t.Trim()).Where(t => !string.IsNullOrEmpty(t)).Distinct());
        TagsJson = System.Text.Json.JsonSerializer.Serialize(_tags);
        UpdatedAt = DateTime.UtcNow;
    }

    public IReadOnlyList<string> GetTags()
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<List<string>>(TagsJson) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
}
