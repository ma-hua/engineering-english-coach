using EngineeringEnglishCoach.Application.Features.AIExamples.Commands;
using EngineeringEnglishCoach.Application.Features.AIExamples.Queries;
using EngineeringEnglishCoach.Application.Features.Review.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EngineeringEnglishCoach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AIExamplesController : ControllerBase
{
    private readonly IMediator _mediator;

    public AIExamplesController(IMediator mediator) => _mediator = mediator;

    [HttpGet("words/{wordId:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<AIExampleDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetExamples(int wordId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetExamplesQuery(wordId), cancellationToken);
        return Ok(result);
    }

    [HttpPost("words/{wordId:int}/generate")]
    [ProducesResponseType(typeof(IReadOnlyList<AIExampleDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GenerateExamples(
        int wordId,
        [FromQuery] bool regenerate = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GenerateExamplesCommand(wordId, regenerate), cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{exampleId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteExample(int exampleId, CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(new DeleteExampleCommand(exampleId), cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
