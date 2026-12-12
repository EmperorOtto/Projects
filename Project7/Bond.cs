class Bond : FinancialInstrument
{
    public decimal FaceValue { get; set; }
    public decimal CouponAmount { get; set; }
    public int CouponInterval { get; set; }
    public int DaysLeft { get; set; }
    public Bond(string ticker, string name, decimal price, decimal faceValue, decimal coupon, int interval, int daysLeft)
        : base(ticker, name, price, 3)
    {
        FaceValue = faceValue;
        CouponAmount = coupon;
        CouponInterval = interval;
        DaysLeft = daysLeft;
    }
    public decimal CalculateCoupon()
    {
        int day = PriceHistory.Count;
        if (day > 0 && day % CouponInterval == 0)
        {
            return CouponAmount;
        }
        return 0;
    }
    public void TickMaturity()
    {
        if (DaysLeft > 0)
        {
            DaysLeft--;
        }
    }
}