using System; 

public class BlackjackGame  // Главный класс, управляющий всей игрой
{
    public const int DealerStandLimit = 17;  // Константа: дилер останавливается на 17 очках
    public const int MaxScore = 21;  // Константа: максимальное количество очков
    
    private readonly HumanPlayer player = new HumanPlayer();  // Создаем игрока-человека 
    private readonly Dealer dealer = new Dealer();  // Создаем дилера 
    private readonly GameRenderer renderer = new GameRenderer();  // Создаем отрисовщик игры 
    
    public void Start()  // Главный метод запуска игры
    {
        Console.WriteLine("=== Игра 21 Очко ==="); 
        
        InitializeGame();  // Инициализируем игру (раздаем начальные карты)
        PlayPlayerTurn();  // Запускаем ход игрока
        
        if (!IsGameOver)  // Если игра не закончилась (игрок не проиграл)
        {
            PlayDealerTurn();  // Запускаем ход дилера
            renderer.DisplayFinalResult(player, dealer);  // Показываем финальный результат
        }
    }
    
    private void InitializeGame()  // Начальная инициализация игры
    {
        player.DrawCard();  // Игрок берет первую карту
        dealer.DrawCard();  // Дилер берет первую карту
        Console.WriteLine($"Начальная карта дилера: {dealer.Score} очков");
    }
    
    private void PlayPlayerTurn()  // Метод для хода игрока
    {
        while (!IsGameOver)  // Пока игра не закончена
        {
            renderer.DisplayState(player, dealer);  // Показываем текущее состояние
            
            if (!player.ShouldDrawCard())  // Спрашиваем, хочет ли игрок карту
                break;  // Если нет - выходим из цикла
                
            player.DrawCard();  // Игрок берет карту
            renderer.DisplayDraw(player, "Вы");  // Показываем карту игрока
            
            if (player.IsBust)  // Проверяем, не перебрал ли игрок
            {
                Console.WriteLine("Перебор! Вы проиграли.");  
                return;  // Завершаем метод
            }
            
            PlayDealerAction();  // Дилер делает свой ход (если нужно)
        }
    }
    
    private void PlayDealerTurn()  // Метод для завершающего хода дилера
    {
        Console.WriteLine("\nДилер добирает карты...");  // Сообщение о начале хода дилера
        
        while (dealer.ShouldDrawCard() && !dealer.IsBust)  // Пока дилер должен брать карты и не перебрал
        {
            dealer.DrawCard();  // Дилер берет карту
            renderer.DisplayDraw(dealer, "Дилер");  // Показываем карту дилера
        }
        
        if (dealer.IsBust)  // Если дилер перебрал
            Console.WriteLine("Дилер перебрал! Вы выиграли!");  // Сообщение о победе
    }
    
    private void PlayDealerAction()  // Метод для хода дилера во время хода игрока
    {
        if (dealer.ShouldDrawCard())  // Если дилер должен брать карту
        {
            dealer.DrawCard();  // Дилер берет карту
            renderer.DisplayDraw(dealer, "Дилер");  // Показываем карту дилера
        }
        else
        {
            Console.WriteLine("Дилер пропускает ход (уже 17+ очков)");  // Сообщение о пропуске хода
        }
    }
    
    private bool IsGameOver => player.IsBust || dealer.IsBust;  // Свойство: true если кто-то перебрал
}