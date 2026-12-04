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
        Console.WriteLine("Guvenlik kodu ve elektrik sistemi gerekiyor.");
    }
}