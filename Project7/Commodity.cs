class Commodity : FinancialInstrument
{
    public Commodity(string ticker, string name, decimal price)
        : base(ticker, name, price, 7)
    {
    }
}