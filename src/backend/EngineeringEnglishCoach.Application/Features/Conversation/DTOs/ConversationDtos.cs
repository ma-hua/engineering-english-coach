using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Application.Features.Conversation.DTOs;

public record ConversationDto(
    int Id,
    ParticipantRole UserRole,
    string UserRoleName,
    ParticipantRole CounterpartRole,
    string CounterpartRoleName,
    MeetingActivityType MeetingActivity,
    string MeetingActivityName,
    CommunicationDifficultyProfile DifficultyProfile,
    string DifficultyProfileName,
    string CefrLevel,
    DateTime StartedAt,
    DateTime? EndedAt,
    DateTime? PausedAt,
    bool IsActive,
    bool IsPaused,
    IReadOnlyList<ConversationMessageDto> Messages);

public record ConversationMessageDto(
    int Id,
    string Role,
    string Content,
    string? GrammarFeedback,
    string? VocabularyFeedback,
    string? BetterWording,
    DateTime SentAt);

public record StartConversationRequest(
    ParticipantRole UserRole,
    ParticipantRole CounterpartRole,
    MeetingActivityType MeetingActivity,
    CommunicationDifficultyProfile DifficultyProfile);

public record SendMessageRequest(string Content);

public record ConversationSummaryDto(
    int Id,
    string UserRoleName,
    string CounterpartRoleName,
    string MeetingActivityName,
    string DifficultyProfileName,
    DateTime StartedAt,
    DateTime? EndedAt,
    DateTime? PausedAt,
    bool IsPaused,
    int MessageCount);
