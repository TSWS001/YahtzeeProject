using MediatR;
using YahtzeeProject.Application.Common.Interfaces;

namespace YahtzeeProject.Application.Game.Queries.GetRolls;

public class GetRollsHandler(IPlayerRepository playerRepository) : IRequestHandler<GetRollsQuery, int[]>
{
    private readonly IPlayerRepository _playerRepository = playerRepository;
    public async Task<int[]> Handle(GetRollsQuery request, CancellationToken cancellationToken)
    {
        var rollResult = new int[5];
        var random = new Random();

        for (var i = 0; i < rollResult.Length; i++)
        {
            rollResult[i] = random.Next(1, 7);
        }

        var player = await _playerRepository.GetByIdAsync(request.PlayerId) ?? throw new KeyNotFoundException();
        player.LastRolledDice = new List<int>(rollResult);
        await _playerRepository.UpdateAsync(player);

        return rollResult;
    }

}
