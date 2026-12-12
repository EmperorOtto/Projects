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