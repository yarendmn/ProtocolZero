public abstract class Oda
{
    public string Ad {get; set; }
    public string Aciklama {get; set; }
    public bool ErisimeAcik {get; protected set; }

    public Oda(string ad, string aciklama)
    {
        Ad = ad;
        Aciklama = aciklama;
        ErisimeAcik = true;
    }

    public bool OdayaGir()
{
    if (ErisimeAcik)
    {
        Console.WriteLine(Ad + " odasina girildi.");
        return true;
    }
    else
    {
        Console.WriteLine(Ad + " odasi kilitli!");
        return false;
    }
}

    public abstract void OdayiIncele();

}