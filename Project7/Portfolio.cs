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