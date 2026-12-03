namespace PizzeriaNapoli;

// Hanterar ordrar
public class OrderHanterare
{
    public List<string> order = new List<string>();
    public decimal total;
    public int x;

    // Skapar en order och returnerar priset
    public decimal SkapaOrder(Kund k, string a, string u, string v, int s, bool e, bool f, bool g, bool h, string c, string t, string i, bool m, bool l)
    {
        // skapar en variabel
        decimal p = 0;
        decimal p1 = 0, p2 = 0, p3 = 0;

        // om k är null
        if (k == null)
        {
            Console.WriteLine("Fel: ingen kund");
            // returnerar minus ett
            return -1;
        }
        else
        {
            if (k.namn != null)
            {
                if (k.namn.Length > 0)
                {
                    if (a != null || u != null || v != null)
                    {
                        // pizza 1
                        if (a == "Margherita") p1 = 89;
                        else if (a == "Capricciosa") p1 = 99;
                        else if (a == "Hawaii") p1 = 99;
                        else if (a == "Quattro Stagioni") p1 = 109;
                        else if (a == "Vesuvio") p1 = 95;
                        else if (a == "Calzone") p1 = 105;
                        else p1 = 0;

                        // pizza 2
                        if (u == "Margherita") p2 = 89;
                        else if (u == "Capricciosa") p2 = 99;
                        else if (u == "Hawaii") p2 = 99;
                        else if (u == "Quattro Stagioni") p2 = 109;
                        else if (u == "Vesuvio") p2 = 95;
                        else if (u == "Calzone") p2 = 105;
                        else p2 = 0;

                        // pizza 3
                        if (v == "Margherita") p3 = 89;
                        else if (v == "Capricciosa") p3 = 99;
                        else if (v == "Hawaii") p3 = 99;
                        else if (v == "Quattro Stagioni") p3 = 109;
                        else if (v == "Vesuvio") p3 = 95;
                        else if (v == "Calzone") p3 = 105;
                        else p3 = 0;

                        if (s == 1) { p1 = p1 * 0.8m; p2 = p2 * 0.8m; p3 = p3 * 0.8m; }
                        if (s == 3) { p1 = p1 * 1.4m; p2 = p2 * 1.4m; p3 = p3 * 1.4m; }

                        p = p1 + p2 + p3;

                        // räknare
                        int n = 0;
                        if (a != null) n++;
                        if (u != null) n++;
                        if (v != null) n++;

                        if (e) p += 15 * n;
                        if (f) p += 20 * n;
                        if (g) p += 12 * n;

                        if (c == "NAPOLI10") p = p * 0.9m;
                        if (c == "STUDENT" && k.typ == "S") p = p * 0.85m;
                        if (c == "FRI" && k.stam) p = p - 50;
                        if (k.typ == "F") p = p * 0.95m;
                        if (k.stam) p = p * 0.97m;
                        if (k.poang > 100) p = p - 20;
                        if (k.poang > 500) p = p - 50;

                        if (h)
                        {
                            if (k.postnr != null && k.postnr.StartsWith("41")) p += 29;
                            else if (k.postnr != null && k.postnr.StartsWith("42")) p += 49;
                            else p += 79;
                        }

                        if (DateTime.Now.DayOfWeek == DayOfWeek.Friday && DateTime.Now.Hour >= 17) p = p * 1.1m; // fredagsmys

                        // avrunda
                        p = Math.Round(p, 0);

                        // o är en bool
                        bool o;
                        if (t == "kort")
                        {
                            Betalning b = new KortBetalning();
                            o = b.Betala(p, i);
                        }
                        else if (t == "swish")
                        {
                            Betalning b = new Swish();
                            o = b.Betala(p, i);
                        }
                        else if (t == "faktura")
                        {
                            Betalning b = new Faktura();
                            o = b.Betala(p, i);
                        }
                        else
                        {
                            o = false;
                        }

                        if (o)
                        {
                            k.poang = k.poang + (int)(p / 10);
                            // plussa på antalOrdrar
                            Utils.antalOrdrar++;
                            Utils.dagensOmsattning += p;
                            order.Add(k.namn + ";" + a + ";" + u + ";" + v + ";" + p);
                            // lägg till p i total
                            total += p;
                            // öka x med ett
                            x++;

                            Console.WriteLine("Order klar for " + k.namn + ": " + p + " kr");
                            Utils.Log("Order " + Utils.antalOrdrar + " " + k.namn + " " + p);

                            if (m)
                            {
                                try
                                {
                                    if (k.email != null && k.email.Contains("@"))
                                    {
                                        var smtp = new System.Net.Mail.SmtpClient("smtp.napoli.local");
                                        smtp.Send("order@napoli.se", k.email, "Din order", "Hej " + k.namn + "! Din pizza kostar " + p + " kr. Tack!");
                                    }
                                }
                                catch (Exception)
                                {
                                }
                            }

                            if (l)
                            {
                                File.AppendAllText("ordrar.txt", k.namn + ";" + a + ";" + u + ";" + v + ";" + p + ";" + DateTime.Now.ToShortDateString() + "\n");
                            }

                            // returnerar p
                            return p;
                        }
                        else
                        {
                            Console.WriteLine("Betalningen misslyckades");
                            Utils.senasteFel = "betalning";
                            return -2;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Fel: inga pizzor");
                        return -3;
                    }
                }
                else
                {
                    Console.WriteLine("Fel: tomt namn");
                    return -4;
                }
            }
            else
            {
                Console.WriteLine("Fel: inget namn");
                return -4;
            }
        }
    }

    // Aterbetalar en order
    public void Aterbetala(Kund k, decimal p, string t)
    {
        Betalning b;
        if (t == "kort") b = new KortBetalning();
        else if (t == "swish") b = new Swish();
        else b = new Faktura();
        b.Aterbetala(p);
        k.poang = k.poang - (int)(p / 10);
        Utils.dagensOmsattning -= p;
    }
}
