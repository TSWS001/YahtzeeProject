using MediatR;
using YahtzeeProject.Application.Common.Constants;
using YahtzeeProject.Application.Common.Interfaces;
using YahtzeeProject.Domain;

namespace YahtzeeProject.Application.Game.Commands.PlayTurn;

public class PlayTurnHandler(IPlayerRepository playerRepository) : IRequestHandler<PlayTurnCommand, int>
{
    private readonly IPlayerRepository _playerRepository = playerRepository;

    public async Task<int> Handle(PlayTurnCommand request, CancellationToken cancellationToken)
    {
        var player = await _playerRepository.GetByIdAsync(request.PlayerId) ?? throw new KeyNotFoundException();
        var isValid = ValidateDices(player.LastRolledDice, new List<int>(request.Dices));
        if (!isValid)
        {
            throw new InvalidOperationException("The dices are not equal than the last rolled dices.");
        }
        var (score, category) = GetDiceScore(player.LastRolledDice);
        player.AddTurn(new Turn(player.LastRolledDice, category, score));
        player.CleanLastRolledDice();
        await _playerRepository.UpdateAsync(player);

        return score;
    }

    private bool ValidateDices(List<int> serverDices, List<int> incomingDices)
    {
        if (serverDices.Count != incomingDices.Count) return false;

        var serverOrdered = serverDices.OrderDescending();

        return serverOrdered.SequenceEqual(incomingDices.OrderDescending());
    }

    private (int, string) GetDiceScore(List<int> dices)
    {
        var repeatNumbers = dices
            .GroupBy(d => d)
            .Select(g => g.Count())
            .OrderByDescending(c => c)
            .ToList();

        var orderedDicess = dices
            .Distinct()
            .OrderBy(d => d)
            .ToList();

        var isConsecutive = GetConsecutiveNumbersCount(orderedDicess);

        if (repeatNumbers[0] == 5)
        {
            return (50 , GameCategories.Yahtzee);
        }
        else if (repeatNumbers.Count == 2 && repeatNumbers[0] == 3 && repeatNumbers[1] == 2)
        {
            return (25, GameCategories.FullHouse);
        }
        else if(isConsecutive==5)
        {
            return (40, GameCategories.LargeStraight);
        }
        else if (isConsecutive==4)
        {
            return (30, GameCategories.SmallStraight);
        }
        else
        {
            return (dices.Sum(), GameCategories.Other);
        }

    }

    private int GetConsecutiveNumbersCount(List<int> numbers)
    {

        if (numbers.Count < 4) return -1;

        var consecutiveCount = 1;
        var maxConsecutive = 1;
        for (int i = 0; i < numbers.Count - 1; i++)
        {
            if (numbers[i + 1] == numbers[i] + 1)
            {
                consecutiveCount++;
            }
            else
            {
                consecutiveCount = 1;
            }

            if (consecutiveCount > maxConsecutive)
            {
                maxConsecutive = consecutiveCount;
            }
        }

        return maxConsecutive;
    }
}
