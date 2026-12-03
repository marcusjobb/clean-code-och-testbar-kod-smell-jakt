namespace PizzeriaNapoli;

public class Rapport
{
    public void DagsRapport(List<string> order)
    {
        decimal summa = 0;
        int antal = 0;
        Console.WriteLine("=== DAGSRAPPORT ===");
        Console.WriteLine("Datum: " + DateTime.Now.ToShortDateString());
        foreach (var o in order)
        {
            var d = o.Split(';');
            Console.WriteLine(d[0] + " - " + d[1] + " " + d[2] + " " + d[3] + " - " + d[4] + " kr");
            summa += decimal.Parse(d[4]);
            antal++;
        }
        Console.WriteLine("-------------------");
        Console.WriteLine("Antal: " + antal);
        Console.WriteLine("Summa: " + summa + " kr");
        Console.WriteLine("Snitt: " + (antal > 0 ? summa / antal : 0) + " kr");
    }

    public void VeckoRapport(List<string> order)
    {
        decimal summa = 0;
        int antal = 0;
        Console.WriteLine("=== VECKORAPPORT ===");
        Console.WriteLine("Datum: " + DateTime.Now.ToShortDateString());
        foreach (var o in order)
        {
            var d = o.Split(';');
            Console.WriteLine(d[0] + " - " + d[1] + " " + d[2] + " " + d[3] + " - " + d[4] + " kr");
            summa += decimal.Parse(d[4]);
            antal++;
        }
        Console.WriteLine("-------------------");
        Console.WriteLine("Antal: " + antal);
        Console.WriteLine("Summa: " + summa + " kr");
        Console.WriteLine("Snitt: " + (antal > 0 ? summa / antal : 0) + " kr");
        Console.WriteLine("Vecka: " + System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(DateTime.Now, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday));
    }

    public void ManadsRapport(List<string> order)
    {
        decimal summa = 0;
        int antal = 0;
        Console.WriteLine("=== MANADSRAPPORT ===");
        Console.WriteLine("Datum: " + DateTime.Now.ToShortDateString());
        foreach (var o in order)
        {
            var d = o.Split(';');
            Console.WriteLine(d[0] + " - " + d[1] + " " + d[2] + " " + d[3] + " - " + d[4] + " kr");
            summa += decimal.Parse(d[4]);
            antal++;
        }
        Console.WriteLine("-------------------");
        Console.WriteLine("Antal: " + antal);
        Console.WriteLine("Summa: " + summa + " kr");
        Console.WriteLine("Snitt: " + (antal > 0 ? summa / antal : 0) + " kr");
        Console.WriteLine("Manad: " + DateTime.Now.Month);
    }
}
