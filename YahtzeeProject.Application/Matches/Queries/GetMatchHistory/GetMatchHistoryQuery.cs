using MediatR;
using YahtzeeProject.Domain;

namespace YahtzeeProject.Application.Matches.Queries.GetMatchHistory;

public record GetMatchHistoryQuery(Guid PlayerId, int PageSize) : IRequest<List<Match>>
{
}
