using MediatR;
using Microsoft.AspNetCore.Mvc;
using YahtzeeProject.Application.Game.Commands.PlayTurn;
using YahtzeeProject.Application.Game.Commands.ResetTurns;
using YahtzeeProject.Application.Matches.Queries.GetMatchHistory;
using YahtzeeProject.Application.Game.Queries.GetRolls;
using YahtzeeProject.Application.Matches.Queries.MatchResolution;

namespace YahtzeeProject.Controllers;

[ApiController]
[Route("[controller]")]
public class GameController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("get-rolls/{playerId:Guid}")]
    [ProducesResponseType(typeof(int[]), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRollResult([FromRoute] Guid playerId)
    {
        var response = await _mediator.Send(new GetRollsQuery(playerId));
        return Ok(response);
    }

    [HttpPost("play-turn")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    public async Task<IActionResult> PlayTurn(PlayTurnCommand command)
    {
        var response = await _mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("reset-turns/{playerId:Guid}")]
    public async Task<IActionResult> ResetTurns([FromRoute] Guid playerId)
    {
        await _mediator.Send(new ResetTurnsCommand(playerId));
        return Ok();
    }

    [HttpGet("match-resolution")]
    public async Task<IActionResult> MatchResolution([FromQuery] MatchResolutionQuery query)
    {
        var response = await _mediator.Send(query);
        return Ok(response);
    }

    [HttpGet("{playerId}/match-history")]
    public async Task<IActionResult> GetMatchHistory([FromRoute] Guid playerId, [FromQuery] int amount = 10)
    {
        var query = new GetMatchHistoryQuery(playerId, amount);
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
