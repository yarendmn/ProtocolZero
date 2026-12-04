using System;

public class KontrolOdasi : Oda
{
    public KontrolOdasi()
        : base("Kontrol Odası", "Tesisin ana kontrol merkezi")
    {
    } 

    public override void OdayiIncele()
    {
        Console.WriteLine("Kontrol odasindasin.");
        Console.WriteLine("Ana kontrol panelini goruyorsun.");
        Console.WriteLine("Jenerator sistemi burada kontrol ediliyor.");
    }


}