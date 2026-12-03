namespace PizzeriaNapoli;

// Hanterar ordrar
public class OrderHanterare
{
    public List<string> order = new List<string>();
    public decimal total;
    public int x;

    // Skapar en order och returnerar priset
    public decimal SkapaOrder(Kund k, string pizza1, string pizza2, string pizza3, int storlek, bool extraOst, bool extraSkinka, bool extraChampinjoner, bool bring, string kod, string betalsatt, string betalinfo, bool skickaMail, bool spara)
    {
        decimal pris = 0;
        decimal p1 = 0, p2 = 0, p3 = 0;

        if (k == null)
        {
            Console.WriteLine("Fel: ingen kund");
            return -1;
        }
        else
        {
            if (k.namn != null)
            {
                if (k.namn.Length > 0)
                {
                    if (pizza1 != null || pizza2 != null || pizza3 != null)
                    {
                        // pizza 1
                        if (pizza1 == "Margherita") p1 = 89;
                        else if (pizza1 == "Capricciosa") p1 = 99;
                        else if (pizza1 == "Hawaii") p1 = 99;
                        else if (pizza1 == "Quattro Stagioni") p1 = 109;
                        else if (pizza1 == "Vesuvio") p1 = 95;
                        else if (pizza1 == "Calzone") p1 = 105;
                        else p1 = 0;

                        // pizza 2
                        if (pizza2 == "Margherita") p2 = 89;
                        else if (pizza2 == "Capricciosa") p2 = 99;
                        else if (pizza2 == "Hawaii") p2 = 99;
                        else if (pizza2 == "Quattro Stagioni") p2 = 109;
                        else if (pizza2 == "Vesuvio") p2 = 95;
                        else if (pizza2 == "Calzone") p2 = 105;
                        else p2 = 0;

                        // pizza 3
                        if (pizza3 == "Margherita") p3 = 89;
                        else if (pizza3 == "Capricciosa") p3 = 99;
                        else if (pizza3 == "Hawaii") p3 = 99;
                        else if (pizza3 == "Quattro Stagioni") p3 = 109;
                        else if (pizza3 == "Vesuvio") p3 = 95;
                        else if (pizza3 == "Calzone") p3 = 105;
                        else p3 = 0;

                        if (storlek == 1) { p1 = p1 * 0.8m; p2 = p2 * 0.8m; p3 = p3 * 0.8m; }
                        if (storlek == 3) { p1 = p1 * 1.4m; p2 = p2 * 1.4m; p3 = p3 * 1.4m; }

                        pris = p1 + p2 + p3;

                        int antal = 0;
                        if (pizza1 != null) antal++;
                        if (pizza2 != null) antal++;
                        if (pizza3 != null) antal++;

                        if (extraOst) pris += 15 * antal;
                        if (extraSkinka) pris += 20 * antal;
                        if (extraChampinjoner) pris += 12 * antal;

                        if (kod == "NAPOLI10") pris = pris * 0.9m;
                        if (kod == "STUDENT" && k.typ == "S") pris = pris * 0.85m;
                        if (kod == "FRI" && k.stam) pris = pris - 50;
                        if (k.typ == "F") pris = pris * 0.95m;
                        if (k.stam) pris = pris * 0.97m;
                        if (k.poang > 100) pris = pris - 20;
                        if (k.poang > 500) pris = pris - 50;

                        if (bring)
                        {
                            if (k.postnr != null && k.postnr.StartsWith("41")) pris += 29;
                            else if (k.postnr != null && k.postnr.StartsWith("42")) pris += 49;
                            else pris += 79;
                        }

                        if (DateTime.Now.DayOfWeek == DayOfWeek.Friday && DateTime.Now.Hour >= 17) pris = pris * 1.1m; // fredagsmys

                        pris = Math.Round(pris, 0);

                        bool ok;
                        if (betalsatt == "kort")
                        {
                            Betalning b = new KortBetalning();
                            ok = b.Betala(pris, betalinfo);
                        }
                        else if (betalsatt == "swish")
                        {
                            Betalning b = new Swish();
                            ok = b.Betala(pris, betalinfo);
                        }
                        else if (betalsatt == "faktura")
                        {
                            Betalning b = new Faktura();
                            ok = b.Betala(pris, betalinfo);
                        }
                        else
                        {
                            ok = false;
                        }

                        if (ok)
                        {
                            k.poang = k.poang + (int)(pris / 10);
                            Utils.antalOrdrar++;
                            Utils.dagensOmsattning += pris;
                            order.Add(k.namn + ";" + pizza1 + ";" + pizza2 + ";" + pizza3 + ";" + pris);
                            total += pris;
                            x++;

                            Console.WriteLine("Order klar for " + k.namn + ": " + pris + " kr");
                            Utils.Log("Order " + Utils.antalOrdrar + " " + k.namn + " " + pris);

                            if (skickaMail)
                            {
                                try
                                {
                                    if (k.email != null && k.email.Contains("@"))
                                    {
                                        var smtp = new System.Net.Mail.SmtpClient("smtp.napoli.local");
                                        smtp.Send("order@napoli.se", k.email, "Din order", "Hej " + k.namn + "! Din pizza kostar " + pris + " kr. Tack!");
                                    }
                                }
                                catch (Exception)
                                {
                                }
                            }

                            if (spara)
                            {
                                File.AppendAllText("ordrar.txt", k.namn + ";" + pizza1 + ";" + pizza2 + ";" + pizza3 + ";" + pris + ";" + DateTime.Now.ToShortDateString() + "\n");
                            }

                            return pris;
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
    public void Aterbetala(Kund k, decimal pris, string betalsatt)
    {
        Betalning b;
        if (betalsatt == "kort") b = new KortBetalning();
        else if (betalsatt == "swish") b = new Swish();
        else b = new Faktura();
        b.Aterbetala(pris);
        k.poang = k.poang - (int)(pris / 10);
        Utils.dagensOmsattning -= pris;
    }
}
