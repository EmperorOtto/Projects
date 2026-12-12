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