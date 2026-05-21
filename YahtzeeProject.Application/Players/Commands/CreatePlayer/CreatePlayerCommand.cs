using MediatR;

namespace YahtzeeProject.Application.Players.Commands.CreatePlayer;

public record CreatePlayerCommand : IRequest
{
    public string Username { get; set; } = string.Empty;
}
