using MediatR;
using YahtzeeProject.Application.Common.Interfaces;
using YahtzeeProject.Application.Players.Commands.CreatePlayer;
using YahtzeeProject.Domain;

namespace YahtzeeProject.Application.Game.Commands.CreatePlayer;

public class CreatePlayerHandler(IPlayerRepository playerRepository) : IRequestHandler<CreatePlayerCommand>
{
    private readonly IPlayerRepository _playerRepository = playerRepository;
    public async Task Handle(CreatePlayerCommand request, CancellationToken cancellationToken)
    {
        var newPlayer = new Player(request.Username);
        await _playerRepository.AddAsync(newPlayer);

    }

}
