using EngineeringEnglishCoach.Application.Features.Conversation.DTOs;
using EngineeringEnglishCoach.Domain.Entities;
using System.Text.RegularExpressions;

namespace EngineeringEnglishCoach.Application.Features.Conversation.Commands;

internal static class ConversationMapper
{
    public static ConversationDto ToDto(Domain.Entities.Conversation c) => new(
        Id: c.Id,
        UserRole: c.UserRole,
        UserRoleName: FormatEnumName(c.UserRole.ToString()),
        CounterpartRole: c.CounterpartRole,
        CounterpartRoleName: FormatEnumName(c.CounterpartRole.ToString()),
        MeetingActivity: c.MeetingActivity,
        MeetingActivityName: FormatEnumName(c.MeetingActivity.ToString()),
        DifficultyProfile: c.DifficultyProfile,
        DifficultyProfileName: FormatEnumName(c.DifficultyProfile.ToString()),
        CefrLevel: GetCefrLevel(c.DifficultyProfile),
        StartedAt: c.StartedAt,
        EndedAt: c.EndedAt,
        PausedAt: c.PausedAt,
        IsActive: c.IsActive,
        IsPaused: c.IsPaused,
        Messages: c.Messages
            .OrderBy(m => m.SentAt)
            .Select(m => new ConversationMessageDto(
                m.Id, m.Role, m.Content,
                m.GrammarFeedback, m.VocabularyFeedback, m.BetterWording,
                m.SentAt))
            .ToList()
            .AsReadOnly());

    public static ConversationSummaryDto ToSummary(Domain.Entities.Conversation c) => new(
        Id: c.Id,
        UserRoleName: FormatEnumName(c.UserRole.ToString()),
        CounterpartRoleName: FormatEnumName(c.CounterpartRole.ToString()),
        MeetingActivityName: FormatEnumName(c.MeetingActivity.ToString()),
        DifficultyProfileName: FormatEnumName(c.DifficultyProfile.ToString()),
        StartedAt: c.StartedAt,
        EndedAt: c.EndedAt,
        PausedAt: c.PausedAt,
        IsPaused: c.IsPaused,
        MessageCount: c.Messages.Count);

    private static string FormatEnumName(string value) => Regex.Replace(value, "([a-z])([A-Z])", "$1 $2");

    private static string GetCefrLevel(Domain.Enums.CommunicationDifficultyProfile difficultyProfile) => difficultyProfile switch
    {
        Domain.Enums.CommunicationDifficultyProfile.BasicSpokenEnglish => "A2-B1",
        Domain.Enums.CommunicationDifficultyProfile.TechnicalDiscussion => "B1-B2",
        Domain.Enums.CommunicationDifficultyProfile.RequirementDiscussion => "B2-C1",
        Domain.Enums.CommunicationDifficultyProfile.FormalMeeting => "C1-C2",
        _ => "B1"
    };
}
