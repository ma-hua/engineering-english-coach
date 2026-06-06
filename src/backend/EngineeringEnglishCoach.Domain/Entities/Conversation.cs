using EngineeringEnglishCoach.Domain.Enums;

namespace EngineeringEnglishCoach.Domain.Entities;

public class Conversation
{
    private readonly List<ConversationMessage> _messages = new();

    public int Id { get; private set; }
    public ParticipantRole UserRole { get; private set; }
    public CommunicationScenario Scenario { get; private set; }
    public ParticipantRole CounterpartRole { get; private set; }
    public MeetingActivityType MeetingActivity { get; private set; }
    public CommunicationDifficultyProfile DifficultyProfile { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public DateTime? PausedAt { get; private set; }

    public IReadOnlyCollection<ConversationMessage> Messages => _messages.AsReadOnly();

    // EF Core constructor
    private Conversation() { }

    public static Conversation Create(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile)
    {
        return new Conversation
        {
            UserRole = userRole,
            Scenario = GetLegacyScenario(meetingActivity, difficultyProfile),
            CounterpartRole = counterpartRole,
            MeetingActivity = meetingActivity,
            DifficultyProfile = difficultyProfile,
            StartedAt = DateTime.UtcNow
        };
    }

    public void End() => EndedAt = DateTime.UtcNow;

    public void Pause()
    {
        if (EndedAt is not null || PausedAt is not null)
            throw new InvalidOperationException("Cannot pause this conversation.");
        PausedAt = DateTime.UtcNow;
    }

    public void Resume()
    {
        if (PausedAt is null || EndedAt is not null)
            throw new InvalidOperationException("Cannot resume this conversation.");
        PausedAt = null;
    }

    public bool IsActive => EndedAt is null && PausedAt is null;
    public bool IsPaused => PausedAt is not null && EndedAt is null;

    private static CommunicationScenario GetLegacyScenario(
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile)
    {
        if (meetingActivity == MeetingActivityType.SprintPlanning ||
            meetingActivity == MeetingActivityType.BacklogGrooming)
        {
            return CommunicationScenario.RequirementCommunication;
        }

        return difficultyProfile switch
        {
            CommunicationDifficultyProfile.BasicSpokenEnglish => CommunicationScenario.MeetingReport,
            CommunicationDifficultyProfile.TechnicalDiscussion => CommunicationScenario.SimpleTechnicalDiscussion,
            CommunicationDifficultyProfile.RequirementDiscussion => CommunicationScenario.RequirementCommunication,
            CommunicationDifficultyProfile.FormalMeeting => CommunicationScenario.FormalWritten,
            _ => CommunicationScenario.MeetingReport
        };
    }
}
