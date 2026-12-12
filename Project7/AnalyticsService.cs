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