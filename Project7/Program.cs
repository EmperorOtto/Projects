using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class ConsoleUi
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Симулятор рынка акций");
        Console.WriteLine("Цель — собрать как можно больше капитала к концу игры.");
        GameEngine game = new GameEngine(ShowMenu, ShowPayments);
        game.Run();
        if (game.IsOver)
        {
            Console.WriteLine("\nИгра окончена.");
            ShowPortfolio(game, "Итоговый капитал");
        }
    }

    static GameEngine.MenuChoice ShowMenu(GameEngine game)
    {
        Console.WriteLine($"\nДень {game.Day} из {game.TotalDays}. Свободные деньги: {game.Cash:0.00} ₽");
        Console.WriteLine("1. Рынок\n2. Купить\n3. Продать\n4. Портфель\n5. Завершить день\n0. Выйти");
        Console.Write("Выбери действие: ");
        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                ShowMarket(game);
                break;
            case "2":
                Trade(game, buying: true);
                break;
            case "3":
                Trade(game, buying: false);
                break;
            case "4":
                ShowPortfolio(game, "Капитал");
                break;
            case "5":
                return GameEngine.MenuChoice.NextDay;
            case "0":
            case null:
                return GameEngine.MenuChoice.Exit;
            default:
                Console.WriteLine("Выбери пункт от 0 до 5.");
                break;
        }
        return GameEngine.MenuChoice.Stay;
    }

    static void ShowPayments(decimal dividends, decimal coupons, decimal redemption)
    {
        Console.WriteLine($"Дивиденды: {dividends:0.00} ₽. Купоны: {coupons:0.00} ₽. " +
            $"Погашение: {redemption:0.00} ₽.");
    }

    static void ShowMarket(GameEngine game)
    {
        Console.WriteLine("\nТикер | Название | Цена | Изменение за день");
        foreach (var instrument in game.GetMarket())
        {
            Console.Write($"{instrument.Ticker} | {instrument.Name} | {instrument.Price:0.00} ₽ | " +
                $"{instrument.Change:+0.00;-0.00;0.00} ₽");
            if (instrument.DaysLeft.HasValue)
                Console.Write($" | Дней до погашения: {instrument.DaysLeft}");
            Console.WriteLine();
        }
    }

    static void Trade(GameEngine game, bool buying)
    {
        ShowMarket(game);
        Console.Write("Тикер: ");
        string? ticker = Console.ReadLine()?.Trim();
        if (ticker == null)
            return;
        Console.Write("Количество: ");
        string? input = Console.ReadLine()?.Trim().Replace(',', '.');
        NumberStyles style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (!decimal.TryParse(input, style, CultureInfo.InvariantCulture, out decimal quantity))
        {
            Console.WriteLine("Введи число, например 2 или 2,5.");
            return;
        }

        if (buying)
        {
            if (game.Buy(ticker, quantity))
                Console.WriteLine($"Куплено: {ticker.ToUpperInvariant()}, {quantity} шт.");
            else
                Console.WriteLine("Покупка не выполнена. Проверь тикер, количество и баланс.");
        }
        else if (game.Sell(ticker, quantity))
            Console.WriteLine($"Продано: {ticker.ToUpperInvariant()}, {quantity} шт.");
        else
            Console.WriteLine("Продажа не выполнена. Проверь тикер и количество в портфеле.");
    }

    static void ShowPortfolio(GameEngine game, string label)
    {
        Console.WriteLine("\nПортфель");
        bool empty = true;
        foreach (var position in game.GetPositions())
        {
            empty = false;
            Console.WriteLine($"Позиция {position.Ticker}: {position.Quantity} шт. | " +
                $"средняя покупка {position.AvgPrice:0.00} ₽ | стоимость {position.Value:0.00} ₽ | " +
                $"прибыль/убыток {position.Profit:+0.00;-0.00;0.00} ₽");
        }
        if (empty)
            Console.WriteLine("Портфель пуст.");
        decimal capital = game.Capital;
        Console.WriteLine($"Свободные деньги: {game.Cash:0.00} ₽");
        Console.WriteLine($"Стоимость активов: {capital - game.Cash:0.00} ₽");
        Console.WriteLine($"{label}: {capital:0.00} ₽");
        Console.WriteLine($"Прибыль/убыток: {game.Profit:+0.00;-0.00;0.00} ₽");
    }
}

class GameEngine
{
    public enum MenuChoice
    {
        Stay,
        NextDay,
        Exit
    }

    private readonly GameState state = new GameState();
    private readonly TradingService trading = new TradingService();
    private readonly MarketService market = new MarketService();
    private readonly AnalyticsService analytics = new AnalyticsService();
    private readonly Func<GameEngine, MenuChoice> showMenu;
    private readonly Action<decimal, decimal, decimal> showPayments;
    private bool quit;

    public int Day => state.CurrentDay;
    public int TotalDays => state.MaxDays;
    public decimal Cash => state.Portfolio.Cash;
    public bool IsOver => state.IsGameOver();
    public decimal Capital => analytics.TotalCapital(state.Portfolio);
    public decimal Profit => analytics.PnL(state.Portfolio);

    public GameEngine(Func<GameEngine, MenuChoice> showMenu, Action<decimal, decimal, decimal> showPayments)
    {
        this.showMenu = showMenu;
        this.showPayments = showPayments;
    }

    public void Run()
    {
        state.StartGame();
        quit = false;
        while (!IsOver && !quit)
            ProcessTurn();
    }

    public void ProcessTurn()
    {
        MenuChoice choice = showMenu(this);
        if (choice == MenuChoice.Exit)
            quit = true;
        if (choice != MenuChoice.NextDay)
            return;
        market.NextDay(state);
        state.NextTurn();
        showPayments(market.Dividends, market.Coupons, market.Redemption);
    }

    public bool Buy(string ticker, decimal quantity)
    {
        return trading.Buy(state, ticker, quantity);
    }

    public bool Sell(string ticker, decimal quantity)
    {
        return trading.Sell(state, ticker, quantity);
    }

    public IEnumerable<(string Ticker, string Name, decimal Price, decimal Change, int? DaysLeft)> GetMarket()
    {
        foreach (FinancialInstrument instrument in state.Instruments)
        {
            int? daysLeft = null;
            if (instrument is Bond bond)
                daysLeft = bond.DaysLeft;
            decimal change = instrument.CurrentPrice - instrument.PreviousPrice;
            yield return (instrument.Ticker, instrument.Name, instrument.CurrentPrice, change, daysLeft);
        }
    }

    public IEnumerable<(string Ticker, decimal Quantity, decimal AvgPrice, decimal Value, decimal Profit)> GetPositions()
    {
        foreach (PortfolioPosition position in state.Portfolio.Positions.Values)
        {
            yield return (position.Instrument.Ticker, position.Quantity, position.AvgBuyPrice,
                position.MarketValue(), analytics.PnL(position));
        }
    }
}

class GameState
{
    public const decimal StartCash = 100000;
    public int CurrentDay { get; private set; }
    public int MaxDays { get; } = 30;
    public List<FinancialInstrument> Instruments { get; } = new List<FinancialInstrument>();
    public Portfolio Portfolio { get; private set; } = new Portfolio(StartCash);

    public void StartGame()
    {
        CurrentDay = 1;
        Portfolio = new Portfolio(StartCash);
        Instruments.Clear();
        Instruments.Add(new Stock("TECH", "Акция Техно", 1000, 25, 5));
        Instruments.Add(new Stock("FOOD", "Акция Продукты", 750, 12, 7));
        Instruments.Add(new Stock("BANK", "Акция Банка", 1300, 30, 6));
        Instruments.Add(new Stock("ENERGY", "Акция Энергии", 1800, 45, 10));
        Instruments.Add(new Stock("RETAIL", "Акция Торговой сети", 650, 9, 3));
        Instruments.Add(new Bond("BOND", "Облигация", 1000, 1000, 15, 4, 20));
        Instruments.Add(new Bond("SHORT", "Короткая облигация", 980, 1000, 8, 3, 12));
        Instruments.Add(new Bond("LONG", "Длинная облигация", 1480, 1500, 30, 7, 28));
        Instruments.Add(new Commodity("GOLD", "Золото", 2000));
    }

    public void NextTurn()
    {
        CurrentDay++;
    }

    public bool IsGameOver()
    {
        return CurrentDay > MaxDays;
    }
}

abstract class FinancialInstrument
{
    public string Ticker { get; }
    public string Name { get; }
    public decimal CurrentPrice { get; private set; }
    public decimal PreviousPrice { get; private set; }
    public List<decimal> PriceHistory { get; } = new List<decimal>();
    private readonly int maxChange;

    protected FinancialInstrument(string ticker, string name, decimal price, int maxChange)
    {
        Ticker = ticker;
        Name = name;
        CurrentPrice = price;
        PreviousPrice = price;
        this.maxChange = maxChange;
    }

    public void UpdatePrice()
    {
        int percent = Random.Shared.Next(1, maxChange + 1);
        if (Random.Shared.Next(2) == 0)
            percent = -percent;
        PreviousPrice = CurrentPrice;
        CurrentPrice = Math.Round(CurrentPrice + CurrentPrice * percent / 100, 2);
        PriceHistory.Add(CurrentPrice);
    }
}

class Stock : FinancialInstrument
{
    public decimal DividendPerShare { get; }
    public int DividendInterval { get; }

    public Stock(string ticker, string name, decimal price, decimal dividend, int interval)
        : base(ticker, name, price, 10)
    {
        DividendPerShare = dividend;
        DividendInterval = interval;
    }

    public decimal CalculateDividend()
    {
        int day = PriceHistory.Count;
        if (day > 0 && day % DividendInterval == 0)
            return DividendPerShare;
        return 0;
    }
}

class Bond : FinancialInstrument
{
    public decimal FaceValue { get; }
    public decimal CouponAmount { get; }
    public int CouponInterval { get; }
    public int DaysLeft { get; private set; }

    public Bond(string ticker, string name, decimal price, decimal faceValue, decimal coupon, int interval, int daysLeft)
        : base(ticker, name, price, 3)
    {
        FaceValue = faceValue;
        CouponAmount = coupon;
        CouponInterval = interval;
        DaysLeft = daysLeft;
    }

    public decimal CalculateCoupon()
    {
        int day = PriceHistory.Count;
        if (day > 0 && day % CouponInterval == 0)
            return CouponAmount;
        return 0;
    }

    public void TickMaturity()
    {
        if (DaysLeft > 0)
            DaysLeft--;
    }
}

class Commodity : FinancialInstrument
{
    public Commodity(string ticker, string name, decimal price)
        : base(ticker, name, price, 7)
    {
    }
}

class PortfolioPosition
{
    public FinancialInstrument Instrument { get; }
    public decimal Quantity { get; set; }
    public decimal AvgBuyPrice { get; set; }

    public PortfolioPosition(FinancialInstrument instrument, decimal quantity)
    {
        Instrument = instrument;
        Quantity = quantity;
        AvgBuyPrice = instrument.CurrentPrice;
    }

    public decimal MarketValue()
    {
        return Quantity * Instrument.CurrentPrice;
    }

    public decimal UnrealizedPnL()
    {
        return (Instrument.CurrentPrice - AvgBuyPrice) * Quantity;
    }
}

class Portfolio
{
    public decimal Cash { get; private set; }
    public Dictionary<FinancialInstrument, PortfolioPosition> Positions { get; } =
        new Dictionary<FinancialInstrument, PortfolioPosition>();

    public Portfolio(decimal cash)
    {
        Cash = cash;
    }

    public bool CanAfford(decimal amount)
    {
        return amount <= Cash;
    }

    public void Buy(FinancialInstrument instrument, decimal quantity)
    {
        AddQuantity(instrument, quantity);
        Cash -= instrument.CurrentPrice * quantity;
    }

    public void Sell(FinancialInstrument instrument, decimal quantity)
    {
        RemoveQuantity(instrument, quantity);
        Cash += instrument.CurrentPrice * quantity;
    }

    public void AddQuantity(FinancialInstrument instrument, decimal quantity)
    {
        if (!Positions.TryGetValue(instrument, out var position))
        {
            Positions.Add(instrument, new PortfolioPosition(instrument, quantity));
            return;
        }
        decimal oldCost = position.AvgBuyPrice * position.Quantity;
        decimal newCost = instrument.CurrentPrice * quantity;
        position.Quantity += quantity;
        position.AvgBuyPrice = (oldCost + newCost) / position.Quantity;
    }

    public void RemoveQuantity(FinancialInstrument instrument, decimal quantity)
    {
        PortfolioPosition position = Positions[instrument];
        position.Quantity -= quantity;
        if (position.Quantity == 0)
            Positions.Remove(instrument);
    }

    public void AddCash(decimal amount)
    {
        Cash += amount;
    }
}

class TradingService
{
    public bool Buy(GameState game, string ticker, decimal quantity)
    {
        FinancialInstrument? instrument = FindInstrument(game, ticker);
        Portfolio portfolio = game.Portfolio;
        if (instrument == null || quantity <= 0 || quantity > portfolio.Cash / instrument.CurrentPrice)
            return false;
        if (!portfolio.CanAfford(instrument.CurrentPrice * quantity))
            return false;
        portfolio.Buy(instrument, quantity);
        return true;
    }

    public bool Sell(GameState game, string ticker, decimal quantity)
    {
        FinancialInstrument? instrument = FindInstrument(game, ticker);
        Portfolio portfolio = game.Portfolio;
        if (instrument == null || quantity <= 0)
            return false;
        if (!portfolio.Positions.TryGetValue(instrument, out var position) || position.Quantity < quantity)
            return false;
        portfolio.Sell(instrument, quantity);
        return true;
    }

    private FinancialInstrument? FindInstrument(GameState game, string ticker)
    {
        return game.Instruments.Find(instrument => instrument.Ticker.Equals(ticker, StringComparison.OrdinalIgnoreCase));
    }
}

class MarketService
{
    public decimal Dividends { get; private set; }
    public decimal Coupons { get; private set; }
    public decimal Redemption { get; private set; }

    public void NextDay(GameState game)
    {
        Dividends = 0;
        Coupons = 0;
        Redemption = 0;
        Portfolio portfolio = game.Portfolio;

        foreach (FinancialInstrument instrument in game.Instruments)
        {
            instrument.UpdatePrice();
            portfolio.Positions.TryGetValue(instrument, out var position);
            decimal quantity = position?.Quantity ?? 0;
            if (instrument is Stock stock)
                Dividends += stock.CalculateDividend() * quantity;
            if (instrument is Bond bond)
            {
                bond.TickMaturity();
                Coupons += bond.CalculateCoupon() * quantity;
                if (bond.DaysLeft == 0 && quantity > 0)
                {
                    Redemption += bond.FaceValue * quantity;
                    portfolio.RemoveQuantity(bond, quantity);
                }
            }
        }

        portfolio.AddCash(Dividends + Coupons + Redemption);
        game.Instruments.RemoveAll(instrument => instrument is Bond bond && bond.DaysLeft == 0);
    }
}

class AnalyticsService
{
    public decimal TotalCapital(Portfolio portfolio)
    {
        decimal capital = portfolio.Cash;
        foreach (PortfolioPosition position in portfolio.Positions.Values)
            capital += position.MarketValue();
        return capital;
    }

    public decimal PnL(Portfolio portfolio)
    {
        return TotalCapital(portfolio) - GameState.StartCash;
    }

    public decimal PnL(PortfolioPosition position)
    {
        return position.UnrealizedPnL();
    }
}
