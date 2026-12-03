namespace PizzeriaNapoli;

public class Betalning
{
    public virtual bool Betala(decimal b, string i)
    {
        Console.WriteLine("Betalar " + b);
        return true;
    }

    public virtual void Aterbetala(decimal b)
    {
        Console.WriteLine("Aterbetalar " + b);
    }
}

public class KortBetalning : Betalning
{
    public override bool Betala(decimal b, string i)
    {
        if (i.Length != 16) return false;
        Console.WriteLine("Kortbetalning " + b + " kr, kort " + i.Substring(0, 4) + "********" + i.Substring(12));
        return true;
    }
}

public class Faktura : Betalning
{
    public override bool Betala(decimal b, string i)
    {
        // TODO: koppla mot ekonomisystemet
        return true;
    }

    public override void Aterbetala(decimal b)
    {
        throw new NotImplementedException("Fakturor kan inte aterbetalas");
    }
}

public class Swish : Betalning
{
    public override bool Betala(decimal b, string i)
    {
        if (i == null || i == "") return false;
        if (i.StartsWith("07") && i.Length == 10)
        {
            Console.WriteLine("Swish " + b + " kr till " + i);
            return true;
        }
        else
        {
            return false;
        }
    }
}
