using System;

public class GameRenderer
{
    public void DisplayState(HumanPlayer player, Dealer dealer)
    {
        Console.WriteLine($"\nТекущее состояние:");
        Console.WriteLine($"Ваши очки: {player.Score}");
        Console.WriteLine($"Очки дилера: {dealer.Score}");
        Console.WriteLine(new string('-', 30));
    }
    
    public void DisplayDraw(Player player, string name)
    {
        Console.WriteLine($"\n{name} вытянул: {player.LastCard}");
        Console.WriteLine($"Теперь очки {name}: {player.Score}");
    }
    
    public void DisplayFinalResult(HumanPlayer player, Dealer dealer)
    {
        Console.WriteLine($"\n=== ФИНАЛЬНЫЙ РЕЗУЛЬТАТ ===");
        Console.WriteLine($"Ваши очки: {player.Score}");
        Console.WriteLine($"Очки дилера: {dealer.Score}");
        Console.WriteLine(GetResultText(player, dealer));
    }
    
    private string GetResultText(HumanPlayer player, Dealer dealer)
    {
        if (dealer.IsBust || player.Score > dealer.Score)
            return "🎉 Вы выиграли!";
        else if (player.Score < dealer.Score)
            return "💔 Вы проиграли!";
        else
            return "🤝 Ничья!";
    }
}