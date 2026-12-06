using System;

public class GuvenlikCikisi : Oda
{
    public GuvenlikCikisi()
        :base("Guvenlik Cikisi", "Tesisin ana cikisi kapisi")
    {
        ErisimeAcik = false;
    }

    public override void OdayiIncele()
    {
        Console.WriteLine("Guvenlik cikisindasin.");
        Console.WriteLine("Ana kapi kilitli.");
        Console.WriteLine("Kapinin acilmasi icin jenerator calismali ve dogru kod girilmeli.");
    }
}