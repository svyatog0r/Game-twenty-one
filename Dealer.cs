public class Dealer : Player
{
    public override bool ShouldDrawCard() => Score < BlackjackGame.DealerStandLimit;
}