using EngineeringEnglishCoach.Application.Features.Conversation.Commands;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace EngineeringEnglishCoach.UnitTests.Application;

public class GenerateHintsCommandHandlerTests
{
    private readonly Mock<IConversationRepository> _conversationRepositoryMock = new();
    private readonly Mock<IAIService> _aiServiceMock = new();

    [Fact]
    public async Task Handle_ExistingConversation_ForwardsUserRoleToAiService()
    {
        var conversation = Conversation.Create(
            ParticipantRole.ScrumMaster,
            ParticipantRole.Developer,
            MeetingActivityType.DailyStandup,
            CommunicationDifficultyProfile.BasicSpokenEnglish);
        const int conversationId = 42;

        _conversationRepositoryMock
            .Setup(repository => repository.GetByIdAsync(conversationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(conversation);

        _aiServiceMock
            .Setup(service => service.GenerateSentenceHintsAsync(
                ParticipantRole.ScrumMaster,
                ParticipantRole.Developer,
                MeetingActivityType.DailyStandup,
                CommunicationDifficultyProfile.BasicSpokenEnglish,
                It.IsAny<IEnumerable<ConversationMessageContext>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(["Let's capture the next step and owner."]);

        var handler = new GenerateHintsCommandHandler(_conversationRepositoryMock.Object, _aiServiceMock.Object);

        var result = await handler.Handle(new GenerateHintsCommand(conversationId), CancellationToken.None);

        result.Should().ContainSingle().Which.Should().Be("Let's capture the next step and owner.");
        _aiServiceMock.Verify(service => service.GenerateSentenceHintsAsync(
            ParticipantRole.ScrumMaster,
            ParticipantRole.Developer,
            MeetingActivityType.DailyStandup,
            CommunicationDifficultyProfile.BasicSpokenEnglish,
            It.Is<IEnumerable<ConversationMessageContext>>(history => !history.Any()),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}