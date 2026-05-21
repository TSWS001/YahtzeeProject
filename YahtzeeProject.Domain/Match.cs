namespace YahtzeeProject.Domain;

public class Match
{
    public Match(Guid playerOneId, Guid playerTwoId, Guid? winnerId, string winnerUserName, int playerOneScore, int playerTwoScore)
    {
        PlayerOneId = playerOneId;
        PlayerTwoId = playerTwoId;
        WinnerId = winnerId;
        WinnerUserName = winnerUserName;
        PlayerOneScore = playerOneScore;
        PlayerTwoScore = playerTwoScore;
    }

    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlayerOneId { get; set; }
    public Guid PlayerTwoId { get; set; }
    
    /// <summary>
    /// Shows the winner ID and null when its a draw
    /// </summary>
    public Guid? WinnerId { get; set; }
    public string WinnerUserName { get; set; }
    public int PlayerOneScore { get; set; }
    public int PlayerTwoScore { get; set; }
    public DateTime MatchFinishedAt { get; set; } = DateTime.UtcNow;
}
