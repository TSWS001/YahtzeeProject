using MediatR;

namespace YahtzeeProject.Application.Game.Commands.ResetTurns;

public record ResetTurnsCommand(Guid PlayerId) : IRequest
{
}
