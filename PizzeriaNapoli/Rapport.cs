namespace PizzeriaNapoli;

public class Rapport
{
    public void DagsRapport(List<string> order)
    {
        // summan
        decimal s = 0;
        int a = 0;
        Console.WriteLine("=== DAGSRAPPORT ===");
        Console.WriteLine("Datum: " + DateTime.Now.ToShortDateString());
        // gå igenom alla ordrar
        foreach (var o in order)
        {
            var d = o.Split(';');
            Console.WriteLine(d[0] + " - " + d[1] + " " + d[2] + " " + d[3] + " - " + d[4] + " kr");
            s += decimal.Parse(d[4]);
            // plussa på a
            a++;
        }
        Console.WriteLine("-------------------");
        Console.WriteLine("Antal: " + a);
        Console.WriteLine("Summa: " + s + " kr");
        Console.WriteLine("Snitt: " + (a > 0 ? s / a : 0) + " kr");
    }

    public void VeckoRapport(List<string> order)
    {
        // summan
        decimal s = 0;
        int a = 0;
        Console.WriteLine("=== VECKORAPPORT ===");
        Console.WriteLine("Datum: " + DateTime.Now.ToShortDateString());
        // gå igenom alla ordrar
        foreach (var o in order)
        {
            var d = o.Split(';');
            Console.WriteLine(d[0] + " - " + d[1] + " " + d[2] + " " + d[3] + " - " + d[4] + " kr");
            s += decimal.Parse(d[4]);
            // plussa på a
            a++;
        }
        Console.WriteLine("-------------------");
        Console.WriteLine("Antal: " + a);
        Console.WriteLine("Summa: " + s + " kr");
        Console.WriteLine("Snitt: " + (a > 0 ? s / a : 0) + " kr");
        Console.WriteLine("Vecka: " + System.Globalization.CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(DateTime.Now, System.Globalization.CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday));
    }

    public void ManadsRapport(List<string> order)
    {
        // summan
        decimal s = 0;
        int a = 0;
        Console.WriteLine("=== MANADSRAPPORT ===");
        Console.WriteLine("Datum: " + DateTime.Now.ToShortDateString());
        // gå igenom alla ordrar
        foreach (var o in order)
        {
            var d = o.Split(';');
            Console.WriteLine(d[0] + " - " + d[1] + " " + d[2] + " " + d[3] + " - " + d[4] + " kr");
            s += decimal.Parse(d[4]);
            // plussa på a
            a++;
        }
        Console.WriteLine("-------------------");
        Console.WriteLine("Antal: " + a);
        Console.WriteLine("Summa: " + s + " kr");
        Console.WriteLine("Snitt: " + (a > 0 ? s / a : 0) + " kr");
        Console.WriteLine("Manad: " + DateTime.Now.Month);
    }
}
