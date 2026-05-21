namespace YahtzeeProject.Application.Matches.Queries.MatchResolution;

public record GetMatchHistoryResponse(Guid WinnerPlayerId, string message, int PlayerOneScore, int PlayerTwoScore)
{
}
