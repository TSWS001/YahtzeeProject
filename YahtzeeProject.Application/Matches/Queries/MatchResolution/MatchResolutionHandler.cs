using MediatR;
using YahtzeeProject.Application.Common.Interfaces;
using YahtzeeProject.Domain;

namespace YahtzeeProject.Application.Matches.Queries.MatchResolution;

public class MatchResolutionHandler(IPlayerRepository playerRepository, IMatchRepository matchRepository) : IRequestHandler<MatchResolutionQuery, GetMatchHistoryResponse>
{
    private readonly IPlayerRepository _playerRepository = playerRepository;
    private readonly IMatchRepository _matchRepository = matchRepository;


    public async Task<GetMatchHistoryResponse> Handle(MatchResolutionQuery request, CancellationToken cancellationToken)
    {
        var playerOne = await _playerRepository.GetByIdAsync(request.PlayerOneId) ?? throw new KeyNotFoundException();
        var playerTwo= await _playerRepository.GetByIdAsync(request.PlayerTwoId) ?? throw new KeyNotFoundException();

        if(!(playerOne.IsMatchResolutionEnabled && playerTwo.IsMatchResolutionEnabled))
        {
            throw new InvalidOperationException("Match can be finished due to turns count");
        }
        int scorePlayerOne = playerOne.LastTurns.Sum(turn => turn.Score);
        int scorePlayerTwo = playerTwo.LastTurns.Sum(turn => turn.Score);
        Guid winnerId = Guid.Empty;
        string winnerUserName = "";
        string message = "";

        if(scorePlayerOne > scorePlayerTwo)
        {
            winnerId = playerOne.Id;
            winnerUserName = playerOne.Username;
            message = $"Player {playerOne.Username} wins !";
        }
        else if(scorePlayerOne < scorePlayerTwo)
        {
            winnerId = playerTwo.Id;
            winnerUserName = playerTwo.Username;
            message = $"Player {playerTwo.Username} wins !";
        }
        else
        {
            message = $"Draw !";
        }
        
        var match = new Match(playerOne.Id, playerTwo.Id,winnerId, winnerUserName, scorePlayerOne, scorePlayerTwo);
        await _matchRepository.AddAsync(match);
        
        return new GetMatchHistoryResponse(winnerId, message, scorePlayerOne, scorePlayerTwo);
    }
}
