using MediatR;
using YahtzeeProject.Application.Common.Interfaces;

namespace YahtzeeProject.Application.Game.Commands.ResetTurns;

public class ResetTurnsHandler(IPlayerRepository playerRepository) : IRequestHandler<ResetTurnsCommand>
{
    private readonly IPlayerRepository _playerRepository = playerRepository;

    public async Task Handle(ResetTurnsCommand request, CancellationToken cancellationToken)
    {
        var player = await _playerRepository.GetByIdAsync(request.PlayerId) ?? throw new KeyNotFoundException();
        player.CleanTurns();

        await _playerRepository.UpdateAsync(player);
    }
}
