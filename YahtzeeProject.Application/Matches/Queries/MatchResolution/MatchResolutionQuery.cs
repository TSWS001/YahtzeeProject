using MediatR;

namespace YahtzeeProject.Application.Matches.Queries.MatchResolution;

public record MatchResolutionQuery(Guid PlayerOneId, Guid PlayerTwoId) : IRequest<GetMatchHistoryResponse>
{
}
