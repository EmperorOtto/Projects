class GameEngine
{
    private GameState state = new GameState();
    private TradingService trading = new TradingService();
    private MarketService market = new MarketService();
    private AnalyticsService analytics = new AnalyticsService();
    public void Run()
    {
        state.StartGame();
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
    public bool IsGameOver()
    {
        return state.IsGameOver();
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