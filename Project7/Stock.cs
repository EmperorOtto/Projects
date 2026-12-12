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