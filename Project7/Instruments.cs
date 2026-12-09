abstract class FinancialInstrument
{
    public string Ticker { get; }
    public string Name { get; }
    public decimal CurrentPrice { get; private set; }
    public decimal PreviousPrice { get; private set; }
    public List<decimal> PriceHistory { get; } = new List<decimal>();
    private readonly int razmah;

    protected FinancialInstrument(string tik, string imya, decimal cena, int razmah)
    {
        Ticker = tik;
        Name = imya;
        CurrentPrice = cena;
        PreviousPrice = cena;
        this.razmah = razmah;
    }

    public void UpdatePrice()
    {
        int procent = Random.Shared.Next(1, razmah + 1);
        if (Random.Shared.Next(2) == 0)
            procent = -procent;
        PreviousPrice = CurrentPrice;
        CurrentPrice = Math.Round(CurrentPrice + CurrentPrice * procent / 100, 2);
        PriceHistory.Add(CurrentPrice);
    }
}

class Stock : FinancialInstrument
{
    public decimal DividendPerShare { get; }
    public int DividendInterval { get; }

    public Stock(string tik, string imya, decimal cena, decimal divid, int interval)
        : base(tik, imya, cena, 10)
    {
        DividendPerShare = divid;
        DividendInterval = interval;
    }

    public decimal CalculateDividend()
    {
        int den = PriceHistory.Count;
        if (den > 0 && den % DividendInterval == 0)
            return DividendPerShare;
        return 0;
    }
}

class Bond : FinancialInstrument
{
    public decimal FaceValue { get; }
    public decimal CouponAmount { get; }
    public int CouponInterval { get; }
    public int DaysLeft { get; private set; }

    public Bond(string tik, string imya, decimal cena, decimal nominal, decimal kupon, int interval, int dney)
        : base(tik, imya, cena, 3)
    {
        FaceValue = nominal;
        CouponAmount = kupon;
        CouponInterval = interval;
        DaysLeft = dney;
    }

    public decimal CalculateCoupon()
    {
        int den = PriceHistory.Count;
        if (den > 0 && den % CouponInterval == 0)
            return CouponAmount;
        return 0;
    }

    public void TickMaturity()
    {
        if (DaysLeft > 0)
            DaysLeft--;
    }
}

class Commodity : FinancialInstrument
{
    public Commodity(string tik, string imya, decimal cena)
        : base(tik, imya, cena, 7)
    {
    }
}
