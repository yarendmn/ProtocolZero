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
        if (oyuncu.Envanter.Contains("Sigorta"))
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