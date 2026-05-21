namespace YahtzeeProject.Domain;

public class Player
{
    public Player(string username, List<int>? lastRolledDice = null)
    {
        Id = Guid.NewGuid();
        Username = username;
        CreatedAt = DateTime.UtcNow;
        LastRolledDice = lastRolledDice ?? [];
    }

    public Guid Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<int> LastRolledDice { get; set; } = [];

    public List<Turn> LastTurns { get; set; } = [];

    public bool IsMatchResolutionEnabled => LastTurns?.Count == 5;

    public void AddTurn(Turn newTurn)
    {
        LastTurns.Add(newTurn);

        if (LastTurns.Count > 5)
        {
            LastTurns.RemoveAt(0);
        }
    }

    public void CleanTurns()
    {
        LastRolledDice = [];
        LastTurns.Clear();
    }

    public void CleanLastRolledDice() => LastRolledDice = [];

}
