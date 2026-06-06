using EngineeringEnglishCoach.Application.Features.Conversation.DTOs;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Domain.Interfaces;
using MediatR;
using ConversationEntity = EngineeringEnglishCoach.Domain.Entities.Conversation;
using ConversationMessageEntity = EngineeringEnglishCoach.Domain.Entities.ConversationMessage;

namespace EngineeringEnglishCoach.Application.Features.Conversation.Commands;

public record StartConversationCommand(
    ParticipantRole UserRole,
    ParticipantRole CounterpartRole,
    MeetingActivityType MeetingActivity,
    CommunicationDifficultyProfile DifficultyProfile) : IRequest<ConversationDto>;

public sealed class StartConversationCommandHandler : IRequestHandler<StartConversationCommand, ConversationDto>
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IAIService _aiService;

    public StartConversationCommandHandler(IConversationRepository conversationRepository, IAIService aiService)
    {
        _conversationRepository = conversationRepository;
        _aiService = aiService;
    }

    public async Task<ConversationDto> Handle(StartConversationCommand request, CancellationToken cancellationToken)
    {
        var conversation = ConversationEntity.Create(
            request.UserRole,
            request.CounterpartRole,
            request.MeetingActivity,
            request.DifficultyProfile);
        conversation = await _conversationRepository.AddAsync(conversation, cancellationToken);

        // AI opens the meeting
        var openingResponse = await _aiService.ContinueConversationAsync(
            request.UserRole,
            request.CounterpartRole,
            request.MeetingActivity,
            request.DifficultyProfile,
            Array.Empty<ConversationMessageContext>(),
            string.Empty,
            cancellationToken);

        var aiMessage = ConversationMessageEntity.CreateAssistantMessage(
            conversation.Id,
            openingResponse.AssistantReply);

        await _conversationRepository.AddMessageAsync(aiMessage, cancellationToken);

        // Reload to get messages populated
        var reloaded = await _conversationRepository.GetByIdAsync(conversation.Id, cancellationToken)
            ?? throw new InvalidOperationException("Failed to reload conversation.");

        return ConversationMapper.ToDto(reloaded);
    }
}

public record SendMessageCommand(int ConversationId, string Content) : IRequest<ConversationDto>;

public sealed class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, ConversationDto>
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IAIService _aiService;

    public SendMessageCommandHandler(IConversationRepository conversationRepository, IAIService aiService)
    {
        _conversationRepository = conversationRepository;
        _aiService = aiService;
    }

    public async Task<ConversationDto> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var conversation = await _conversationRepository.GetByIdAsync(request.ConversationId, cancellationToken)
            ?? throw new KeyNotFoundException($"Conversation {request.ConversationId} not found.");

        if (!conversation.IsActive)
            throw new InvalidOperationException("Conversation is not active (ended or paused).");

        // Save user message
        var userMessage = ConversationMessageEntity.CreateUserMessage(conversation.Id, request.Content);
        await _conversationRepository.AddMessageAsync(userMessage, cancellationToken);

        // Build history for AI
        var history = conversation.Messages
            .Select(m => new ConversationMessageContext(m.Role, m.Content))
            .Append(new ConversationMessageContext("user", request.Content))
            .ToList();

        // Get AI response
        var aiResponse = await _aiService.ContinueConversationAsync(
            conversation.UserRole,
            conversation.CounterpartRole,
            conversation.MeetingActivity,
            conversation.DifficultyProfile,
            history,
            request.Content,
            cancellationToken);

        var assistantMessage = ConversationMessageEntity.CreateAssistantMessage(
            conversation.Id,
            aiResponse.AssistantReply,
            aiResponse.GrammarFeedback,
            aiResponse.VocabularyFeedback,
            aiResponse.BetterWording);

        await _conversationRepository.AddMessageAsync(assistantMessage, cancellationToken);

        var reloaded = await _conversationRepository.GetByIdAsync(conversation.Id, cancellationToken)
            ?? throw new InvalidOperationException("Failed to reload conversation.");

        return ConversationMapper.ToDto(reloaded);
    }
}

public record EndConversationCommand(int ConversationId) : IRequest;

public sealed class EndConversationCommandHandler : IRequestHandler<EndConversationCommand>
{
    private readonly IConversationRepository _conversationRepository;

    public EndConversationCommandHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task Handle(EndConversationCommand request, CancellationToken cancellationToken)
    {
        var conversation = await _conversationRepository.GetByIdAsync(request.ConversationId, cancellationToken)
            ?? throw new KeyNotFoundException($"Conversation {request.ConversationId} not found.");

        conversation.End();
        await _conversationRepository.UpdateAsync(conversation, cancellationToken);
    }
}

public record PauseConversationCommand(int ConversationId) : IRequest;

public sealed class PauseConversationCommandHandler : IRequestHandler<PauseConversationCommand>
{
    private readonly IConversationRepository _conversationRepository;

    public PauseConversationCommandHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task Handle(PauseConversationCommand request, CancellationToken cancellationToken)
    {
        var conversation = await _conversationRepository.GetByIdAsync(request.ConversationId, cancellationToken)
            ?? throw new KeyNotFoundException($"Conversation {request.ConversationId} not found.");

        conversation.Pause();
        await _conversationRepository.UpdateAsync(conversation, cancellationToken);
    }
}

public record ResumeConversationCommand(int ConversationId) : IRequest;

public sealed class ResumeConversationCommandHandler : IRequestHandler<ResumeConversationCommand>
{
    private readonly IConversationRepository _conversationRepository;

    public ResumeConversationCommandHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task Handle(ResumeConversationCommand request, CancellationToken cancellationToken)
    {
        var conversation = await _conversationRepository.GetByIdAsync(request.ConversationId, cancellationToken)
            ?? throw new KeyNotFoundException($"Conversation {request.ConversationId} not found.");

        conversation.Resume();
        await _conversationRepository.UpdateAsync(conversation, cancellationToken);
    }
}

public record DeleteConversationCommand(int ConversationId) : IRequest;

public sealed class DeleteConversationCommandHandler : IRequestHandler<DeleteConversationCommand>
{
    private readonly IConversationRepository _conversationRepository;

    public DeleteConversationCommandHandler(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task Handle(DeleteConversationCommand request, CancellationToken cancellationToken)
    {
        await _conversationRepository.DeleteAsync(request.ConversationId, cancellationToken);
    }
}
