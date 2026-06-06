namespace EngineeringEnglishCoach.Domain.Entities;

public class ConversationMessage
{
    public int Id { get; private set; }
    public int ConversationId { get; private set; }
    public string Role { get; private set; } = string.Empty;   // "user" or "assistant"
    public string Content { get; private set; } = string.Empty;
    public string? GrammarFeedback { get; private set; }
    public string? VocabularyFeedback { get; private set; }
    public string? BetterWording { get; private set; }
    public DateTime SentAt { get; private set; }

    public Conversation Conversation { get; private set; } = null!;

    // EF Core constructor
    private ConversationMessage() { }

    public static ConversationMessage CreateUserMessage(int conversationId, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        return new ConversationMessage
        {
            ConversationId = conversationId,
            Role = "user",
            Content = content.Trim(),
            SentAt = DateTime.UtcNow
        };
    }

    public static ConversationMessage CreateAssistantMessage(
        int conversationId,
        string content,
        string? grammarFeedback = null,
        string? vocabularyFeedback = null,
        string? betterWording = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        return new ConversationMessage
        {
            ConversationId = conversationId,
            Role = "assistant",
            Content = content.Trim(),
            GrammarFeedback = grammarFeedback?.Trim(),
            VocabularyFeedback = vocabularyFeedback?.Trim(),
            BetterWording = betterWording?.Trim(),
            SentAt = DateTime.UtcNow
        };
    }
}
