namespace YahtzeeProject.Domain;

public class Turn
{
    public Turn(List<int> dice, string? category, int score)
    {
        Dice = dice;
        Category = category;
        Score = score;
    }

    public List<int> Dice { get; set; } = [];
    public string? Category { get; set; }
    public int Score { get; set; }
}
