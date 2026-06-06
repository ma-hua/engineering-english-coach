using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Entities;

public class Phrase
{
    private readonly List<AIExample> _aiExamples = new();

    public int Id { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public string Meaning { get; private set; } = string.Empty;
    public string Explanation { get; private set; } = string.Empty;
    public string ExamplesJson { get; private set; } = "[]";
    public WordCategory Category { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public IReadOnlyCollection<AIExample> AIExamples => _aiExamples.AsReadOnly();

    // EF Core constructor
    private Phrase() { }

    public static Phrase Create(
        string text,
        string meaning,
        string explanation,
        IEnumerable<string> examples,
        WordCategory category)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentException.ThrowIfNullOrWhiteSpace(meaning);

        var phrase = new Phrase
        {
            Text = text.Trim(),
            Meaning = meaning.Trim(),
            Explanation = explanation.Trim(),
            Category = category,
            CreatedAt = DateTime.UtcNow
        };
        phrase.SetExamples(examples);
        return phrase;
    }

    public void SetExamples(IEnumerable<string> examples)
    {
        ExamplesJson = System.Text.Json.JsonSerializer.Serialize(
            examples.Select(e => e.Trim()).Where(e => !string.IsNullOrEmpty(e)).ToList());
    }

    public IReadOnlyList<string> GetExamples()
    {
        try
        {
            return System.Text.Json.JsonSerializer.Deserialize<List<string>>(ExamplesJson) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
}
