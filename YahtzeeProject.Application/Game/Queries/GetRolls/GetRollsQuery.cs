using MediatR;

namespace YahtzeeProject.Application.Game.Queries.GetRolls;

public record GetRollsQuery(Guid PlayerId) : IRequest<int[]>
{
}
