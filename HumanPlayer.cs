using System;

public class HumanPlayer : Player
{
    public override bool ShouldDrawCard()
    {
        while (true)
        {
            Console.Write("Брать еще карту? (д/н): ");
            string input = Console.ReadLine()?.ToLower() ?? "";
            
            switch (input)
            {
                case "д": return true;
                case "н": return false;
                default: Console.WriteLine("Пожалуйста, введите 'д' или 'н'"); break;
            }
        }
    }
}