using System;
using System.Data;

public class Depo : Oda
{
    public Depo()
        :base("Depo", "Tesisin malzeme deposu")
    {
    }

    public override void OdayiIncele()
    {
                Console.WriteLine("Depodasın.");
        Console.WriteLine("Burada bir sigorta ve erisim karti bulunuyor.");
    }
}