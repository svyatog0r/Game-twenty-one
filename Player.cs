public abstract class Player
{
    public int Score { get; protected set; }
    public int LastCard { get; protected set; }
    public bool IsBust => Score > BlackjackGame.MaxScore;
    
    protected static readonly Random random = new Random();
    
    public void DrawCard()
    {
        LastCard = random.Next(2, 11);
        Score += LastCard;
    }
    
    public abstract bool ShouldDrawCard();
}