using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;

namespace EngineeringEnglishCoach.IntegrationTests.Support;

public sealed class TestAIService : IAIService
{
    public Task<IReadOnlyDictionary<AIExampleContext, string>> GenerateExamplesAsync(
        string word,
        string meaning,
        IEnumerable<AIExampleContext> contexts,
        CancellationToken cancellationToken = default)
    {
        var examples = contexts.ToDictionary(
            context => context,
            context => context switch
            {
                AIExampleContext.Scrum => $"During sprint planning, the team agreed to use '{word}' when clarifying the user story.",
                AIExampleContext.DevOps => $"In the deployment pipeline review, the DevOps engineer used '{word}' to explain the issue.",
                AIExampleContext.Architecture => $"During the architecture review, the tech lead used '{word}' to describe the proposed change.",
                AIExampleContext.MedicalSoftware => $"In the medical software audit, the QA lead used '{word}' while discussing compliance.",
                _ => $"The engineering team used '{word}' in a realistic workplace discussion."
            });

        return Task.FromResult<IReadOnlyDictionary<AIExampleContext, string>>(examples);
    }

    public Task<ConversationResponse> ContinueConversationAsync(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile,
        IEnumerable<ConversationMessageContext> history,
        string userMessage,
        CancellationToken cancellationToken = default)
    {
        var historyList = history.ToList();
        var isOpening = historyList.Count == 0 && string.IsNullOrWhiteSpace(userMessage);

        if (isOpening)
        {
            return Task.FromResult(new ConversationResponse(GetOpeningMessage(userRole, counterpartRole, meetingActivity), null, null, null));
        }

        var assistantReply = meetingActivity switch
        {
            MeetingActivityType.DailyStandup when counterpartRole == ParticipantRole.ScrumMaster
                => "Thanks for the update. Let's make sure we capture the blocker and the next action before we move on.",
            MeetingActivityType.SprintPlanning
                => "That helps. Let's confirm the scope, acceptance criteria, and delivery risk before we commit.",
            MeetingActivityType.BacklogGrooming
                => "Before we estimate it, I want to clarify the workflow, edge cases, and assumptions.",
            MeetingActivityType.SprintRetrospective
                => "That is a fair observation. Let's convert it into one concrete improvement for the next sprint.",
            MeetingActivityType.DependencyDiscussion
                => "Let's align on ownership, timeline, and the main risk so the dependency does not block delivery.",
            _ => "Thanks for the context. Could you expand on that point?"
        };

        return Task.FromResult(new ConversationResponse(
            assistantReply,
            "Grammar looks good!",
            "Good use of professional engineering vocabulary.",
            string.IsNullOrWhiteSpace(userMessage) ? null : "Your wording was natural and professional."));
    }

    public Task<IReadOnlyList<string>> GenerateSentenceHintsAsync(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity,
        CommunicationDifficultyProfile difficultyProfile,
        IEnumerable<ConversationMessageContext> history,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<string> hints = meetingActivity switch
        {
            MeetingActivityType.DailyStandup when userRole == ParticipantRole.ScrumMaster =>
            [
                "Thanks for the update. What's the next action and who owns it?",
                "Do we have anything blocked that needs escalation today?",
                "Let's capture the follow-up before we move on.",
                "Can you confirm the dependency and the expected completion date?"
            ],
            MeetingActivityType.SprintPlanning =>
            [
                "Could we confirm the acceptance criteria before we commit this item?",
                "I think we should split this work into smaller tasks to reduce delivery risk.",
                "Can we align on the scope for this sprint versus what can wait?"
            ],
            MeetingActivityType.DependencyDiscussion =>
            [
                "Could we confirm the owner, timeline, and next checkpoint for this dependency?",
                "The main risk from my side is that the integration starts too late.",
                "If needed, we can schedule a short follow-up to unblock this."
            ],
            _ =>
            [
                "Could you elaborate on that point?",
                "From my perspective, we should clarify the next step.",
                "I suggest we align on the risk before moving forward."
            ]
        };

        return Task.FromResult(hints);
    }

    private static string GetOpeningMessage(
        ParticipantRole userRole,
        ParticipantRole counterpartRole,
        MeetingActivityType meetingActivity) => meetingActivity switch
    {
        MeetingActivityType.DailyStandup =>
            $"Good morning. I'm your {GetRoleName(counterpartRole)} for today's standup. As the {GetRoleName(userRole)}, could you share yesterday's progress, today's plan, and any blockers?",
        MeetingActivityType.SprintPlanning =>
            $"Thanks for joining sprint planning. I'm taking the {GetRoleName(counterpartRole)} perspective today. Let's align on scope, approach, and dependencies.",
        MeetingActivityType.BacklogGrooming =>
            $"Let's start backlog grooming. From the {GetRoleName(counterpartRole)} side, I'd like to clarify story details and assumptions.",
        MeetingActivityType.SprintRetrospective =>
            $"Welcome to the retrospective. I'm acting as the {GetRoleName(counterpartRole)} for this discussion. Let's reflect on what went well and what should improve.",
        MeetingActivityType.DependencyDiscussion =>
            $"Let's focus on the dependency discussion. I'm speaking as the {GetRoleName(counterpartRole)}. Can you outline the dependency and the risk it creates?",
        _ => "Hello. Let's get started."
    };

    private static string GetRoleName(ParticipantRole role) => role switch
    {
        ParticipantRole.ScrumMaster => "Scrum Master",
        ParticipantRole.Developer => "Developer",
        ParticipantRole.QA => "QA",
        ParticipantRole.ProductOwner => "Product Owner",
        ParticipantRole.DevOpsEngineer => "DevOps Engineer",
        ParticipantRole.TechnicalLead => "Technical Lead",
        _ => "team member"
    };
}