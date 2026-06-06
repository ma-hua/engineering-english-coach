using EngineeringEnglishCoach.Application.Features.Conversation.Commands;
using EngineeringEnglishCoach.Application.Features.Conversation.DTOs;
using EngineeringEnglishCoach.Application.Features.Conversation.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EngineeringEnglishCoach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversationController : ControllerBase
{
    private readonly IMediator _mediator;

    public ConversationController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ConversationSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetConversations(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetConversationsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ConversationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConversation(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetConversationQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost("start")]
    [ProducesResponseType(typeof(ConversationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> StartConversation(
        [FromBody] StartConversationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new StartConversationCommand(
                request.UserRole,
                request.CounterpartRole,
                request.MeetingActivity,
                request.DifficultyProfile),
            cancellationToken);
        return CreatedAtAction(nameof(GetConversation), new { id = result.Id }, result);
    }

    [HttpPost("{id:int}/message")]
    [ProducesResponseType(typeof(ConversationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> SendMessage(
        int id,
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new SendMessageCommand(id, request.Content), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:int}/end")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EndConversation(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new EndConversationCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:int}/pause")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PauseConversation(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new PauseConversationCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:int}/resume")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResumeConversation(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new ResumeConversationCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteConversation(int id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteConversationCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:int}/hints")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GenerateHints(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GenerateHintsCommand(id), cancellationToken);
        return Ok(result);
    }
}
