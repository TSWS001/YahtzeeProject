using YahtzeeProject.Domain;

namespace YahtzeeProject.Application.Common.Interfaces;

public interface IPlayerRepository
{
    Task<Player?> GetByIdAsync(Guid id);
    Task AddAsync(Player player);
    Task UpdateAsync(Player player);
}
