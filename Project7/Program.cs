using System.Globalization;
using System.Text;
class GameEngine
{
    private GameState state = new GameState();
    private TradingService trading = new TradingService();
    private MarketService market = new MarketService();
    private AnalyticsService analytics = new AnalyticsService();
    private Func<GameEngine, bool> showMenu;
    public GameEngine(Func<GameEngine, bool> showMenu)
    {
        this.showMenu = showMenu;
    }
    public bool Run()
    {
        state.StartGame();
        while (!state.IsGameOver())
        {
            if (!showMenu(this))
            {
                return false;
            }
        }
        return true;
    }
    public void ProcessTurn()
    {
        market.NextDay(state);
        state.NextTurn();
    }
    public bool Buy(string ticker, decimal quantity)
    {
        return trading.Buy(state, ticker, quantity);
    }
    public bool Sell(string ticker, decimal quantity)
    {
        return trading.Sell(state, ticker, quantity);
    }
    public int GetDay()
    {
        return state.CurrentDay;
    }
    public int GetMaxDays()
    {
        return state.MaxDays;
    }
    public decimal GetCash()
    {
        return state.Portfolio.Cash;
    }
    public decimal GetCapital()
    {
        return analytics.TotalCapital(state.Portfolio);
    }
    public decimal GetProfit()
    {
        return analytics.PnL(state.Portfolio);
    }
    public decimal GetDividends()
    {
        return market.Dividends;
    }
    public decimal GetCoupons()
    {
        return market.Coupons;
    }
    public decimal GetRedemption()
    {
        return market.Redemption;
    }
    public List<FinancialInstrument> GetInstruments()
    {
        return state.Instruments;
    }
    public List<PortfolioPosition> GetPositions()
    {
        List<PortfolioPosition> list = new List<PortfolioPosition>();
        foreach (PortfolioPosition position in state.Portfolio.Positions.Values)
        {
            list.Add(position);
        }
        return list;
    }
    public decimal GetPositionProfit(PortfolioPosition position)
    {
        return analytics.PnL(position);
    }
}
class GameState
{
    public const decimal StartCash = 100000;
    public int CurrentDay { get; set; }
    public int MaxDays { get; set; } = 30;
    public List<FinancialInstrument> Instruments { get; set; } = new List<FinancialInstrument>();
    public Portfolio Portfolio { get; set; } = new Portfolio(StartCash);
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
class TradingService
{
    public bool Buy(GameState game, string ticker, decimal quantity)
    {
        FinancialInstrument? instrument = FindInstrument(game, ticker);
        if (instrument == null)
        {
            return false;
        }
        if (quantity <= 0)
        {
            return false;
        }
        Portfolio portfolio = game.Portfolio;
        if (!portfolio.CanAfford(instrument.CurrentPrice * quantity))
        {
            return false;
        }
        portfolio.Buy(instrument, quantity);
        return true;
    }
    public bool Sell(GameState game, string ticker, decimal quantity)
    {
        FinancialInstrument? instrument = FindInstrument(game, ticker);
        if (instrument == null)
        {
            return false;
        }
        if (quantity <= 0)
        {
            return false;
        }
        Portfolio portfolio = game.Portfolio;
        if (!portfolio.Positions.ContainsKey(instrument))
        {
            return false;
        }
        if (portfolio.Positions[instrument].Quantity < quantity)
        {
            return false;
        }
        portfolio.Sell(instrument, quantity);
        return true;
    }
    private FinancialInstrument? FindInstrument(GameState game, string ticker)
    {
        foreach (FinancialInstrument instrument in game.Instruments)
        {
            if (instrument.Ticker.ToUpper() == ticker.ToUpper())
            {
                return instrument;
            }
        }
        return null;
    }
}
class MarketService
{
    public decimal Dividends { get; set; }
    public decimal Coupons { get; set; }
    public decimal Redemption { get; set; }
    public void NextDay(GameState game)
    {
        Dividends = 0;
        Coupons = 0;
        Redemption = 0;
        Portfolio portfolio = game.Portfolio;
        foreach (FinancialInstrument instrument in game.Instruments)
        {
            instrument.UpdatePrice();
            decimal quantity = 0;
            if (portfolio.Positions.ContainsKey(instrument))
            {
                quantity = portfolio.Positions[instrument].Quantity;
            }
            if (instrument is Stock)
            {
                Stock stock = (Stock)instrument;
                Dividends += stock.CalculateDividend() * quantity;
            }
            if (instrument is Bond)
            {
                Bond bond = (Bond)instrument;
                bond.TickMaturity();
                Coupons += bond.CalculateCoupon() * quantity;
                if (bond.DaysLeft == 0 && quantity > 0)
                {
                    Redemption += bond.FaceValue * quantity;
                    portfolio.RemoveQuantity(bond, quantity);
                }
            }
        }
        portfolio.Cash += Dividends + Coupons + Redemption;
        for (int i = game.Instruments.Count - 1; i >= 0; i--)
        {
            if (game.Instruments[i] is Bond)
            {
                Bond bond = (Bond)game.Instruments[i];
                if (bond.DaysLeft == 0)
                {
                    game.Instruments.RemoveAt(i);
                }
            }
        }
    }
}
class AnalyticsService
{
    public decimal TotalCapital(Portfolio portfolio)
    {
        decimal capital = portfolio.Cash;
        foreach (PortfolioPosition position in portfolio.Positions.Values)
        {
            capital += position.MarketValue();
        }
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
class Portfolio
{
    public decimal Cash { get; set; }
    public Dictionary<FinancialInstrument, PortfolioPosition> Positions { get; set; } = new Dictionary<FinancialInstrument, PortfolioPosition>();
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
        if (!Positions.ContainsKey(instrument))
        {
            Positions.Add(instrument, new PortfolioPosition(instrument, quantity));
            return;
        }
        PortfolioPosition position = Positions[instrument];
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
        {
            Positions.Remove(instrument);
        }
    }
}
class PortfolioPosition
{
    public FinancialInstrument Instrument { get; set; }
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
abstract class FinancialInstrument
{
    public string Ticker { get; set; }
    public string Name { get; set; }
    public decimal CurrentPrice { get; set; }
    public List<decimal> PriceHistory { get; set; } = new List<decimal>();
    private int maxChange;
    static Random rnd = new Random();
    protected FinancialInstrument(string ticker, string name, decimal price, int maxChange)
    {
        Ticker = ticker;
        Name = name;
        CurrentPrice = price;
        this.maxChange = maxChange;
    }
    public void UpdatePrice()
    {
        int percent = rnd.Next(1, maxChange + 1);
        if (rnd.Next(2) == 0)
        {
            percent = -percent;
        }
        CurrentPrice = Math.Round(CurrentPrice + CurrentPrice * percent / 100, 2);
        PriceHistory.Add(CurrentPrice);
    }
}
class Stock : FinancialInstrument
{
    public decimal DividendPerShare { get; set; }
    public int DividendInterval { get; set; }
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
        {
            return DividendPerShare;
        }
        return 0;
    }
}
class Bond : FinancialInstrument
{
    public decimal FaceValue { get; set; }
    public decimal CouponAmount { get; set; }
    public int CouponInterval { get; set; }
    public int DaysLeft { get; set; }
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
        {
            return CouponAmount;
        }
        return 0;
    }
    public void TickMaturity()
    {
        if (DaysLeft > 0)
        {
            DaysLeft--;
        }
    }
}
class Commodity : FinancialInstrument
{
    public Commodity(string ticker, string name, decimal price)
        : base(ticker, name, price, 7)
    {
    }
}
class ConsoleUi
{
    static bool ShowMenu(GameEngine game)
    {
        Console.WriteLine();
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
            return false;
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
            return false;
        }
        else
        {
            Console.WriteLine("Выбери пункт от 0 до 5.");
        }
        return true;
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
        input = input.Trim().Replace(',', '.');
        NumberStyles numberStyle = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (!decimal.TryParse(input, numberStyle, CultureInfo.InvariantCulture, out decimal quantity))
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
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Симулятор рынка акций");
        Console.WriteLine("Цель — собрать как можно больше капитала к концу игры.");
        GameEngine game = new GameEngine(ShowMenu);
        if (game.Run())
        {
            Console.WriteLine("Игра окончена.");
            ShowPortfolio(game, "Итоговый капитал");
        }
    }
}
