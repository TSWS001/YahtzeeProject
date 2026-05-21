using YahtzeeProject.Application.Common.Interfaces;
using YahtzeeProject.Infrastructure.Persistence.Json;
using Match = YahtzeeProject.Domain.Match;

namespace YahtzeeProject.Infrastructure.Persistence.Repositories;

public class MatchRepository(IFileStore store) : IMatchRepository
{
    private const string FileName = "Matches.json";
    private readonly IFileStore _store = store;

    public async Task AddAsync(Match match)
    {
        var matches = await _store.ReadAsync<Match>(FileName);
        matches.Add(match);

        await _store.WriteAsync(FileName, matches);
    }

    public async Task<Match?> GetByIdAsync(Guid id)
    {
        var matches = await _store.ReadAsync<Match>(FileName);

        return matches.FirstOrDefault(x => x.Id == id);
    }

    public async Task<List<Match>> GetMatchListByIdAsync(Guid id, int pageSize)
    {
        var matches = await _store.ReadAsync<Match>(FileName);

        return matches
            .Where(x => x.PlayerOneId == id || x.PlayerTwoId == id) 
            .OrderByDescending(x => x.MatchFinishedAt)
            .Take(pageSize)
            .ToList();
    }

}
