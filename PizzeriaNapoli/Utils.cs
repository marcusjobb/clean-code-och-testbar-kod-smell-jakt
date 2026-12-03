namespace PizzeriaNapoli;

public static class Utils
{
    public static int antalOrdrar = 0;
    public static decimal dagensOmsattning = 0;
    public static string senasteFel = "";
    public static List<string> logg = new List<string>();

    public static string Fix(string s)
    {
        if (s == null) return "";
        return s.Trim().ToLower();
    }

    public static string Fix2(string s)
    {
        if (s == null) return "";
        return s.Trim().ToUpper();
    }

    public static bool Check(string s)
    {
        return s != null && s.Contains("@") && s.Contains(".");
    }

    public static decimal R(decimal d)
    {
        return Math.Round(d, 0);
    }

    public static void Log(string s)
    {
        logg.Add(DateTime.Now + ": " + s);
        File.AppendAllText("napoli.log", DateTime.Now + ": " + s + "\n");
    }

    // public static string FormatPris(decimal d) { return d.ToString("0.00") + " kr"; }
    // public static string FormatPris2(decimal d) { return string.Format("{0:N2} SEK", d); }
}
