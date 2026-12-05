
using System;

public class GuvenlikPaneli : IEtkilesilebilir
{
    private string guvenlikKodu;

    public bool KapiAcik { get; private set; }

    public GuvenlikPaneli(string guvenlikKodu)
    {
        this.guvenlikKodu = guvenlikKodu;
        KapiAcik = false;
    }

    public void Etkiles(Oyuncu oyuncu)
    {
        Console.WriteLine("Guvenlik kodunu giriniz:");
        string? girilenKod = Console.ReadLine();

        if (girilenKod == guvenlikKodu)
        {
            KapiAcik = true;
            Console.WriteLine("Guvenlik kodu dogru! Kapi acildi.");
        }
        else
        {
            oyuncu.EnerjiAzalt(8);
            Console.WriteLine("Yanlis kod! Tekrar deneyin.");
        }
    }
}
