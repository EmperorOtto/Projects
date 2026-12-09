class GameEngine
{
    public enum Deystvie
    {
        Menyu,
        SleduyushiyDen,
        Vyhod
    }

    private readonly GameState sostoyanie = new GameState();
    private readonly TradingService sdelki = new TradingService();
    private readonly MarketService rynok = new MarketService();
    private readonly AnalyticsService analitika = new AnalyticsService();
    private readonly Func<GameEngine, Deystvie> menyu;
    private readonly Action<decimal, decimal, decimal> vyplaty;
    private bool vyhod;

    public int Den => sostoyanie.CurrentDay;
    public int VsegoDney => sostoyanie.MaxDays;
    public decimal Dengi => sostoyanie.Portfolio.Cash;
    public bool Konets => sostoyanie.IsGameOver();
    public decimal Kapital => analitika.TotalCapital(sostoyanie.Portfolio);
    public decimal Pribyl => analitika.PnL(sostoyanie.Portfolio);

    public GameEngine(Func<GameEngine, Deystvie> menyu, Action<decimal, decimal, decimal> vyplaty)
    {
        this.menyu = menyu;
        this.vyplaty = vyplaty;
    }

    public void Run()
    {
        sostoyanie.StartGame();
        vyhod = false;
        while (!Konets && !vyhod)
            ProcessTurn();
    }

    public void ProcessTurn()
    {
        Deystvie deystvie = menyu(this);
        if (deystvie == Deystvie.Vyhod)
            vyhod = true;
        if (deystvie != Deystvie.SleduyushiyDen)
            return;

        rynok.NextDay(sostoyanie);
        sostoyanie.NextTurn();
        vyplaty(rynok.Dividendy, rynok.Kupony, rynok.Pogashenie);
    }

    public bool Buy(string tik, decimal shtuk)
    {
        return sdelki.Buy(sostoyanie, tik, shtuk);
    }

    public bool Sell(string tik, decimal shtuk)
    {
        return sdelki.Sell(sostoyanie, tik, shtuk);
    }

    public IEnumerable<(string Tik, string Imya, decimal Cena, decimal Izmenenie, int? Dney)> PokazatRynok()
    {
        foreach (FinancialInstrument bumaga in sostoyanie.Instruments)
        {
            int? dney = null;
            if (bumaga is Bond obligaciya)
                dney = obligaciya.DaysLeft;
            yield return (bumaga.Ticker, bumaga.Name, bumaga.CurrentPrice, bumaga.CurrentPrice - bumaga.PreviousPrice, dney);
        }
    }

    public IEnumerable<(string Tik, decimal Shtuk, decimal Srednyaya, decimal Stoimost, decimal Pribyl)> PokazatPortfel()
    {
        foreach (PortfolioPosition poziciya in sostoyanie.Portfolio.Positions.Values)
        {
            yield return (poziciya.Instrument.Ticker, poziciya.Quantity, poziciya.AvgBuyPrice,
                poziciya.MarketValue(), analitika.PnL(poziciya));
        }
    }
}
