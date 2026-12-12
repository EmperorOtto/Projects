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