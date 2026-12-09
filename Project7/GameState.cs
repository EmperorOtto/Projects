class GameState
{
    public const decimal StartCash = 100000;
    public int CurrentDay { get; private set; }
    public int MaxDays { get; } = 30;
    public List<FinancialInstrument> Instruments { get; } = new List<FinancialInstrument>();
    public Portfolio Portfolio { get; private set; } = new Portfolio(StartCash);

    public void StartGame()
    {
        CurrentDay = 1;
        Portfolio = new Portfolio(StartCash);
        Instruments.Clear();
        Instruments.Add(new Stock("TECH", "Акция Техно", 1000, 25, 5));
        Instruments.Add(new Stock("FOOD", "Акция Продукты", 750, 12, 7));
        Instruments.Add(new Stock("BANK", "Акция Банка", 1300, 30, 6));
        Instruments.Add(new Stock("ENERGY", "Акция Энергии", 1800, 45, 10));
        Instruments.Add(new Stock("RETAIL", "Акция Торговой сети", 650, 9, 3));
        Instruments.Add(new Bond("BOND", "Облигация", 1000, 1000, 15, 4, 20));
        Instruments.Add(new Bond("SHORT", "Короткая облигация", 980, 1000, 8, 3, 12));
        Instruments.Add(new Bond("LONG", "Длинная облигация", 1480, 1500, 30, 7, 28));
        Instruments.Add(new Commodity("GOLD", "Золото", 2000));
    }

    public void NextTurn()
    {
        CurrentDay++;
    }

    public bool IsGameOver()
    {
        return CurrentDay > MaxDays;
    }
}
