using YahtzeeProject.Domain;

namespace YahtzeeProject.Application.Common.Interfaces;

public interface IMatchRepository
{
    Task AddAsync(Match match);
    Task<Match?> GetByIdAsync(Guid id);
    Task<List<Match>> GetMatchListByIdAsync(Guid id, int pageSize);
}
