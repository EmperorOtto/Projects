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