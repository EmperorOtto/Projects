using System.Globalization;
using System.Text;

class ConsoleUi
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Симулятор рынка акций");
        Console.WriteLine("Цель — собрать как можно больше капитала к концу игры.");
        GameEngine igra = new GameEngine(Menyu, Vyplaty);
        igra.Run();

        if (igra.Konets)
        {
            Console.WriteLine("\nИгра окончена.");
            Portfel(igra, "Итоговый капитал");
        }
    }

    static GameEngine.Deystvie Menyu(GameEngine igra)
    {
        Console.WriteLine($"\nДень {igra.Den} из {igra.VsegoDney}. Свободные деньги: {igra.Dengi:0.00} ₽");
        Console.WriteLine("1. Рынок\n2. Купить\n3. Продать\n4. Портфель\n5. Завершить день\n0. Выйти");
        Console.Write("Выбери действие: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                Rynok(igra);
                break;
            case "2":
                Sdelka(igra, true);
                break;
            case "3":
                Sdelka(igra, false);
                break;
            case "4":
                Portfel(igra, "Капитал");
                break;
            case "5":
                return GameEngine.Deystvie.SleduyushiyDen;
            case "0":
            case null:
                return GameEngine.Deystvie.Vyhod;
            default:
                Console.WriteLine("Выбери пункт от 0 до 5.");
                break;
        }
        return GameEngine.Deystvie.Menyu;
    }

    static void Vyplaty(decimal dividendy, decimal kupony, decimal pogashenie)
    {
        Console.WriteLine($"Дивиденды: {dividendy:0.00} ₽. Купоны: {kupony:0.00} ₽. Погашение: {pogashenie:0.00} ₽.");
    }

    static void Rynok(GameEngine igra)
    {
        Console.WriteLine("\nТикер | Название | Цена | Изменение за день");
        foreach (var bumaga in igra.PokazatRynok())
        {
            Console.Write($"{bumaga.Tik} | {bumaga.Imya} | {bumaga.Cena:0.00} ₽ | {bumaga.Izmenenie:+0.00;-0.00;0.00} ₽");
            if (bumaga.Dney.HasValue)
                Console.Write($" | Дней до погашения: {bumaga.Dney}");
            Console.WriteLine();
        }
    }

    static void Sdelka(GameEngine igra, bool pokupka)
    {
        Rynok(igra);
        Console.Write("Тикер: ");
        string? tik = Console.ReadLine()?.Trim();
        if (tik == null)
            return;
        Console.Write("Количество: ");
        string? vvod = Console.ReadLine()?.Trim().Replace(',', '.');
        NumberStyles stil = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (!decimal.TryParse(vvod, stil, CultureInfo.InvariantCulture, out decimal shtuk))
        {
            Console.WriteLine("Введи число, например 2 или 2,5.");
            return;
        }

        if (pokupka)
        {
            if (igra.Buy(tik, shtuk))
                Console.WriteLine($"Куплено: {tik.ToUpperInvariant()}, {shtuk} шт.");
            else
                Console.WriteLine("Покупка не выполнена. Проверь тикер, количество и баланс.");
        }
        else
        {
            if (igra.Sell(tik, shtuk))
                Console.WriteLine($"Продано: {tik.ToUpperInvariant()}, {shtuk} шт.");
            else
                Console.WriteLine("Продажа не выполнена. Проверь тикер и количество в портфеле.");
        }
    }

    static void Portfel(GameEngine igra, string nadpis)
    {
        Console.WriteLine("\nПортфель");
        bool pust = true;
        foreach (var poziciya in igra.PokazatPortfel())
        {
            pust = false;
            Console.WriteLine($"Позиция {poziciya.Tik}: {poziciya.Shtuk} шт. | средняя покупка {poziciya.Srednyaya:0.00} ₽ | стоимость {poziciya.Stoimost:0.00} ₽ | прибыль/убыток {poziciya.Pribyl:+0.00;-0.00;0.00} ₽");
        }
        if (pust)
            Console.WriteLine("Портфель пуст.");
        decimal kapital = igra.Kapital;
        Console.WriteLine($"Свободные деньги: {igra.Dengi:0.00} ₽");
        Console.WriteLine($"Стоимость активов: {kapital - igra.Dengi:0.00} ₽");
        Console.WriteLine($"{nadpis}: {kapital:0.00} ₽");
        Console.WriteLine($"Прибыль/убыток: {igra.Pribyl:+0.00;-0.00;0.00} ₽");
    }
}
