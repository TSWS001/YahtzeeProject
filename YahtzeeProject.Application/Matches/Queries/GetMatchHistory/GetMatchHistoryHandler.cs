using MediatR;
using YahtzeeProject.Application.Common.Interfaces;
using YahtzeeProject.Domain;

namespace YahtzeeProject.Application.Matches.Queries.GetMatchHistory;

public class GetMatchHistoryHandler(IMatchRepository matchRepository) : IRequestHandler<GetMatchHistoryQuery, List<Match>>
{
    private readonly IMatchRepository _matchRepository = matchRepository;

    public async Task<List<Match>> Handle(GetMatchHistoryQuery request, CancellationToken cancellationToken)
    {
        var matches = await _matchRepository.GetMatchListByIdAsync(request.PlayerId, request.PageSize) ?? throw new KeyNotFoundException("Empty match history");
        return matches;
    }
}
