class TradingService
{
    public bool Buy(GameState igra, string tik, decimal shtuk)
    {
        FinancialInstrument? bumaga = Nayti(igra, tik);
        Portfolio portfel = igra.Portfolio;
        if (bumaga == null || shtuk <= 0 || shtuk > portfel.Cash / bumaga.CurrentPrice)
            return false;
        if (!portfel.CanAfford(bumaga.CurrentPrice * shtuk))
            return false;

        portfel.Buy(bumaga, shtuk);
        return true;
    }

    public bool Sell(GameState igra, string tik, decimal shtuk)
    {
        FinancialInstrument? bumaga = Nayti(igra, tik);
        Portfolio portfel = igra.Portfolio;
        if (bumaga == null || shtuk <= 0)
            return false;
        if (!portfel.Positions.TryGetValue(bumaga, out var poziciya) || poziciya.Quantity < shtuk)
            return false;

        portfel.Sell(bumaga, shtuk);
        return true;
    }

    private FinancialInstrument? Nayti(GameState igra, string tik)
    {
        return igra.Instruments.Find(bumaga => bumaga.Ticker.Equals(tik, StringComparison.OrdinalIgnoreCase));
    }
}

class MarketService
{
    public decimal Dividendy { get; private set; }
    public decimal Kupony { get; private set; }
    public decimal Pogashenie { get; private set; }

    public void NextDay(GameState igra)
    {
        Dividendy = 0;
        Kupony = 0;
        Pogashenie = 0;
        Portfolio portfel = igra.Portfolio;

        foreach (FinancialInstrument bumaga in igra.Instruments)
        {
            bumaga.UpdatePrice();
            portfel.Positions.TryGetValue(bumaga, out var poziciya);
            decimal shtuk = poziciya?.Quantity ?? 0;
            if (bumaga is Stock akciya)
                Dividendy += akciya.CalculateDividend() * shtuk;
            if (bumaga is Bond obligaciya)
            {
                obligaciya.TickMaturity();
                Kupony += obligaciya.CalculateCoupon() * shtuk;
                if (obligaciya.DaysLeft == 0 && shtuk > 0)
                {
                    Pogashenie += obligaciya.FaceValue * shtuk;
                    portfel.RemoveQuantity(obligaciya, shtuk);
                }
            }
        }

        portfel.AddCash(Dividendy + Kupony + Pogashenie);
        igra.Instruments.RemoveAll(bumaga => bumaga is Bond obligaciya && obligaciya.DaysLeft == 0);
    }
}

class AnalyticsService
{
    public decimal TotalCapital(Portfolio portfel)
    {
        decimal kapital = portfel.Cash;
        foreach (PortfolioPosition poziciya in portfel.Positions.Values)
            kapital += poziciya.MarketValue();
        return kapital;
    }

    public decimal PnL(Portfolio portfel)
    {
        return TotalCapital(portfel) - GameState.StartCash;
    }

    public decimal PnL(PortfolioPosition poziciya)
    {
        return poziciya.UnrealizedPnL();
    }
}
