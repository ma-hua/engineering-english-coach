using EngineeringEnglishCoach.Application.Features.Review.Commands;
using EngineeringEnglishCoach.Application.Features.Review.DTOs;
using EngineeringEnglishCoach.Application.Features.Review.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EngineeringEnglishCoach.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ReviewController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReviewController(IMediator mediator) => _mediator = mediator;

    [HttpGet("today")]
    [ProducesResponseType(typeof(IReadOnlyList<ReviewWordDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTodaysWords(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetTodaysWordsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpPost("submit")]
    [ProducesResponseType(typeof(SubmitReviewResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubmitReview([FromBody] SubmitReviewRequest request, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new SubmitReviewCommand(request.WordId, request.Result), cancellationToken);
        return Ok(result);
    }
}
