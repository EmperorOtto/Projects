using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using Microsoft.VisualBasic;
public abstract class FinancialInstrument
{
    public string Ticker { get; set; }
    public string Name { get; set; }
    public decimal CurrentPrice { get; private set; }
    private decimal[] PriceHistory = new decimal[30];
    private int count = 0;
    public void SetPrice(decimal price)
    {
        CurrentPrice = price;
    }
    public void UpdatePrice()
    {
        Random r = new Random();
        CurrentPrice += CurrentPrice * r.Next(-5, 6) / 100;
        CurrentPrice = Math.Round(CurrentPrice, 2);
        if (count < 30)
        {
            PriceHistory[count] = CurrentPrice;
            count++;
        }
    }
    public decimal GetPrice(int i)
    {
        return PriceHistory[i];
    }
}
public class Stock : FinancialInstrument
{
    public decimal DividendPerShare { get; set; }
    public int DividendInterval { get; set; }
    public decimal CalculateDividend()
    {
        return DividendPerShare;
    }
}
public class Bond : FinancialInstrument
{
    public decimal FaceValue { get; set; }
    public decimal CouponAmount { get; set; }
    public int CouponInterval { get; set; }
    public int DaysLeft { get; set; }
    public decimal CalculateCoupon()
    {
        return CouponAmount;
    }
    public void TickMaturity()
    {
        if (DaysLeft > 0)
        {
            DaysLeft--;
        }
    }
}
class PortfolioPosition
{
    decimal quantity;
    decimal avgBuyPrice;
    decimal marketValue;
    decimal unrealizedPnL;
    public FinancialInstrument Instrument {get; private set;}
    public decimal Quantity {get{return quantity;} set{if(value >= 0) {quantity=value;}}}
    public decimal AvgBuyPrice {get{return avgBuyPrice;} set{if(value>=0){avgBuyPrice=value;}}}
    public decimal MarketValue {get{return marketValue=Instrument.CurrentPrice*quantity;} private set;}
    public decimal UnrealizedPnL {get{return unrealizedPnL = (Instrument.CurrentPrice-AvgBuyPrice)*quantity;} private set;}
}
class Portfolio
{
    decimal cash;
    Dictionary Positions;
    void Buy() {}
}