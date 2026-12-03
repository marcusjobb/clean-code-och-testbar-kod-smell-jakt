namespace PizzeriaNapoli;

public class Betalning
{
    public virtual bool Betala(decimal belopp, string info)
    {
        Console.WriteLine("Betalar " + belopp);
        return true;
    }

    public virtual void Aterbetala(decimal belopp)
    {
        Console.WriteLine("Aterbetalar " + belopp);
    }
}

public class KortBetalning : Betalning
{
    public override bool Betala(decimal belopp, string info)
    {
        if (info.Length != 16) return false;
        Console.WriteLine("Kortbetalning " + belopp + " kr, kort " + info.Substring(0, 4) + "********" + info.Substring(12));
        return true;
    }
}

public class Faktura : Betalning
{
    public override bool Betala(decimal belopp, string info)
    {
        // TODO: koppla mot ekonomisystemet
        return true;
    }

    public override void Aterbetala(decimal belopp)
    {
        throw new NotImplementedException("Fakturor kan inte aterbetalas");
    }
}

public class Swish : Betalning
{
    public override bool Betala(decimal belopp, string info)
    {
        if (info == null || info == "") return false;
        if (info.StartsWith("07") && info.Length == 10)
        {
            Console.WriteLine("Swish " + belopp + " kr till " + info);
            return true;
        }
        else
        {
            return false;
        }
    }
}
