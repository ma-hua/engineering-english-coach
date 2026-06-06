using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Interfaces;

public interface IAIService
{
    Task<IReadOnlyDictionary<AIExampleContext, string>> GenerateExamplesAsync(
        string word,
        string meaning,
        IEnumerable<AIExampleContext> contexts,
        CancellationToken cancellationToken = default);

    Task<ConversationResponse> ContinueConversationAsync(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile,
        IEnumerable<ConversationMessageContext> history,
        string userMessage,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> GenerateSentenceHintsAsync(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile,
        IEnumerable<ConversationMessageContext> history,
        CancellationToken cancellationToken = default);
}

public record ConversationResponse(
    string AssistantReply,
    string? GrammarFeedback,
    string? VocabularyFeedback,
    string? BetterWording);

public record ConversationMessageContext(string Role, string Content);
