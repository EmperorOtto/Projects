using System.Text;
class ConsoleUi
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Симулятор рынка акций");
        Console.WriteLine("Цель — собрать как можно больше капитала к концу игры.");
        GameEngine game = new GameEngine();
        game.Run();
        while (!game.IsGameOver())
        {
            Console.WriteLine("");
            Console.WriteLine("День " + game.GetDay() + " из " + game.GetMaxDays() + ". Свободные деньги: " + Math.Round(game.GetCash(), 2) + " ₽");
            Console.WriteLine("1. Рынок");
            Console.WriteLine("2. Купить");
            Console.WriteLine("3. Продать");
            Console.WriteLine("4. Портфель");
            Console.WriteLine("5. Завершить день");
            Console.WriteLine("0. Выйти");
            Console.Write("Выбери действие: ");
            string? choice = Console.ReadLine();
            if (choice == null)
            {
                break;
            }
            choice = choice.Trim();
            if (choice == "1")
            {
                ShowMarket(game);
            }
            else if (choice == "2")
            {
                Trade(game, true);
            }
            else if (choice == "3")
            {
                Trade(game, false);
            }
            else if (choice == "4")
            {
                ShowPortfolio(game, "Капитал");
            }
            else if (choice == "5")
            {
                game.ProcessTurn();
                Console.WriteLine("Дивиденды: " + Math.Round(game.GetDividends(), 2) + " ₽. Купоны: " + Math.Round(game.GetCoupons(), 2) + " ₽. Погашение: " + Math.Round(game.GetRedemption(), 2) + " ₽.");
            }
            else if (choice == "0")
            {
                break;
            }
            else
            {
                Console.WriteLine("Выбери пункт от 0 до 5.");
            }
        }
        if (game.IsGameOver())
        {
            Console.WriteLine("Игра окончена.");
            ShowPortfolio(game, "Итоговый капитал");
        }
    }
    static void ShowMarket(GameEngine game)
    {
        Console.WriteLine("");
        Console.WriteLine("Тикер | Название | Цена");
        foreach (FinancialInstrument instrument in game.GetInstruments())
        {
            Console.Write(instrument.Ticker + " | " + instrument.Name + " | " + Math.Round(instrument.CurrentPrice, 2) + " ₽");
            if (instrument is Bond)
            {
                Bond bond = (Bond)instrument;
                Console.Write(" | Дней до погашения: " + bond.DaysLeft);
            }
            Console.WriteLine("");
        }
    }
    static void Trade(GameEngine game, bool buying)
    {
        ShowMarket(game);
        Console.Write("Тикер: ");
        string? ticker = Console.ReadLine();
        if (ticker == null)
        {
            return;
        }
        ticker = ticker.Trim();
        Console.Write("Количество: ");
        string? input = Console.ReadLine();
        if (input == null)
        {
            return;
        }
        input = input.Trim().Replace(".", ",");
        decimal quantity;
        if (!decimal.TryParse(input, out quantity))
        {
            Console.WriteLine("Введи число, например 2 или 2,5.");
            return;
        }
        if (buying)
        {
            if (game.Buy(ticker, quantity))
            {
                Console.WriteLine("Куплено: " + ticker.ToUpper() + ", " + quantity + " шт.");
            }
            else
            {
                Console.WriteLine("Покупка не выполнена. Проверь тикер, количество и баланс.");
            }
        }
        else
        {
            if (game.Sell(ticker, quantity))
            {
                Console.WriteLine("Продано: " + ticker.ToUpper() + ", " + quantity + " шт.");
            }
            else
            {
                Console.WriteLine("Продажа не выполнена. Проверь тикер и количество в портфеле.");
            }
        }
    }
    static void ShowPortfolio(GameEngine game, string label)
    {
        Console.WriteLine("");
        Console.WriteLine("Портфель");
        bool empty = true;
        foreach (PortfolioPosition position in game.GetPositions())
        {
            empty = false;
            Console.WriteLine("Позиция " + position.Instrument.Ticker + ": " + position.Quantity + " шт. | средняя покупка " + Math.Round(position.AvgBuyPrice, 2) + " ₽ | стоимость " + Math.Round(position.MarketValue(), 2) + " ₽ | прибыль/убыток " + Math.Round(game.GetPositionProfit(position), 2) + " ₽");
        }
        if (empty)
        {
            Console.WriteLine("Портфель пуст.");
        }
        decimal capital = game.GetCapital();
        decimal cash = game.GetCash();
        Console.WriteLine("Свободные деньги: " + Math.Round(cash, 2) + " ₽");
        Console.WriteLine("Стоимость активов: " + Math.Round(capital - cash, 2) + " ₽");
        Console.WriteLine(label + ": " + Math.Round(capital, 2) + " ₽");
        Console.WriteLine("Прибыль/убыток: " + Math.Round(game.GetProfit(), 2) + " ₽");
    }
}