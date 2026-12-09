class PortfolioPosition
{
    public FinancialInstrument Instrument { get; }
    public decimal Quantity { get; set; }
    public decimal AvgBuyPrice { get; set; }

    public PortfolioPosition(FinancialInstrument bumaga, decimal shtuk)
    {
        Instrument = bumaga;
        Quantity = shtuk;
        AvgBuyPrice = bumaga.CurrentPrice;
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

    public Portfolio(decimal dengi)
    {
        Cash = dengi;
    }

    public bool CanAfford(decimal summa)
    {
        return summa <= Cash;
    }

    public void Buy(FinancialInstrument bumaga, decimal shtuk)
    {
        AddQuantity(bumaga, shtuk);
        Cash -= bumaga.CurrentPrice * shtuk;
    }

    public void Sell(FinancialInstrument bumaga, decimal shtuk)
    {
        RemoveQuantity(bumaga, shtuk);
        Cash += bumaga.CurrentPrice * shtuk;
    }

    public void AddQuantity(FinancialInstrument bumaga, decimal shtuk)
    {
        if (!Positions.TryGetValue(bumaga, out var poziciya))
        {
            Positions.Add(bumaga, new PortfolioPosition(bumaga, shtuk));
            return;
        }

        decimal starayaSumma = poziciya.AvgBuyPrice * poziciya.Quantity;
        decimal novayaSumma = bumaga.CurrentPrice * shtuk;
        poziciya.Quantity += shtuk;
        poziciya.AvgBuyPrice = (starayaSumma + novayaSumma) / poziciya.Quantity;
    }

    public void RemoveQuantity(FinancialInstrument bumaga, decimal shtuk)
    {
        PortfolioPosition poziciya = Positions[bumaga];
        poziciya.Quantity -= shtuk;
        if (poziciya.Quantity == 0)
            Positions.Remove(bumaga);
    }

    public void AddCash(decimal summa)
    {
        Cash += summa;
    }
}
