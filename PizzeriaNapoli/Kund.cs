namespace PizzeriaNapoli;

public class Kund
{
    public string namn;
    public string Tel;
    public string email;
    public string adress;
    public string postnr;
    public string ort;
    public int poang;
    public bool stam;
    public string typ; // "P" = privat, "F" = foretag, "S" = student
    public DateTime Skapad = DateTime.Now;
}
