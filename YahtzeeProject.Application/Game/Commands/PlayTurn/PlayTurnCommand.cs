using MediatR;

namespace YahtzeeProject.Application.Game.Commands.PlayTurn;

public record PlayTurnCommand : IRequest<int>
{
    public Guid PlayerId { get; init; }
    public int[] Dices { get; init; } = [];
}
