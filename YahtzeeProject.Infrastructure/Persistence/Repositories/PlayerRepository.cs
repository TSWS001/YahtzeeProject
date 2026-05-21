using YahtzeeProject.Application.Common.Interfaces;
using YahtzeeProject.Domain;
using YahtzeeProject.Infrastructure.Persistence.Json;

namespace YahtzeeProject.Infrastructure.Persistence.Repositories;

public class PlayerRepository(IFileStore store) : IPlayerRepository
{
    private const string FileName = "Players.json";

    private readonly IFileStore _store = store;

    public async Task AddAsync(Player player)
    {
        var players = await _store.ReadAsync<Player>(FileName);
        players.Add(player);

        await _store.WriteAsync(FileName, players);
    }

    public async Task<Player?> GetByIdAsync(Guid id)
    {
        var players = await _store.ReadAsync<Player>(FileName);

        return players.FirstOrDefault(x => x.Id == id);
    }

    public async Task UpdateAsync(Player player)
    {
        var players = await _store.ReadAsync<Player>(FileName);

        var index = players.FindIndex(x => x.Id == player.Id);

        if (index == -1)
            return;

        players[index] = player;

        await _store.WriteAsync(FileName, players);
    }


}
