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

    public void EsyalariTopla(Oyuncu oyuncu)
    {
        oyuncu.EsyaTopla("Sigorta");
        oyuncu.EsyaTopla("Erisim Karti");
    }
}