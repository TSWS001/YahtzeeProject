using MediatR;
using Microsoft.AspNetCore.Mvc;
using YahtzeeProject.Application.Players.Commands.CreatePlayer;

namespace YahtzeeProject.Controllers;

[ApiController]
[Route("[controller]")]
public class PlayersController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    /// <summary>
    /// Creates a new Player
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<IActionResult> CreatePlayer ([FromBody] CreatePlayerCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }



}
