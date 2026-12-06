using System;

public class Jenerator : IEtkilesilebilir
{
    public bool Calisiyor {get; private set;}

    public Jenerator()
    {
        Calisiyor = false;
    }

    public void Etkiles(Oyuncu oyuncu)
    {
        if (Calisiyor)
        {
            Console.WriteLine("Jenerator zaten calisiyor.");
            return;
        }

        if (oyuncu.EnvanterdeVarMi("Sigorta"))
        {
            Calisiyor = true;
            Console.WriteLine("Jenerator calistirildi!");
        }
        else
        {
            Console.WriteLine("Jeneratoru calistirmak icin sigorta gerekli!");
        }
    }
}