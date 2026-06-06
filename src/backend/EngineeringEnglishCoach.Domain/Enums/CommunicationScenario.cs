namespace EngineeringEnglishCoach.Domain.Enums;

/// <summary>
/// Communication scenarios representing a learning difficulty curve.
/// Ordered from simplest to most advanced to enable predictable sorting and UI rendering.
/// </summary>
public enum CommunicationScenario
{
    CasualConversation = 1,
    SimpleTechnicalDiscussion = 2,
    MeetingReport = 3,
    RequirementCommunication = 4,
    FormalWritten = 5
}
