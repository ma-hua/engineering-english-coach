using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;
using ConversationEntity = EngineeringEnglishCoach.Domain.Entities.Conversation;

namespace EngineeringEnglishCoach.Application.Features.Conversation.Commands;

public record GenerateHintsCommand(int ConversationId) : IRequest<IReadOnlyList<string>>;

public sealed class GenerateHintsCommandHandler : IRequestHandler<GenerateHintsCommand, IReadOnlyList<string>>
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IAIService _aiService;

    public GenerateHintsCommandHandler(IConversationRepository conversationRepository, IAIService aiService)
    {
        _conversationRepository = conversationRepository;
        _aiService = aiService;
    }

    public async Task<IReadOnlyList<string>> Handle(GenerateHintsCommand request, CancellationToken cancellationToken)
    {
        var conversation = await _conversationRepository.GetByIdAsync(request.ConversationId, cancellationToken)
            ?? throw new KeyNotFoundException($"Conversation {request.ConversationId} not found.");

        var history = conversation.Messages
            .Select(m => new ConversationMessageContext(m.Role, m.Content))
            .ToList();

        return await _aiService.GenerateSentenceHintsAsync(
            conversation.UserRole,
            conversation.CounterpartRole,
            conversation.MeetingActivity,
            conversation.DifficultyProfile,
            history,
            cancellationToken);
    }
}
