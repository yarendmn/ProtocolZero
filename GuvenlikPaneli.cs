
using System;

public class GuvenlikPaneli : IEtkilesilebilir
{
    private string guvenlikKodu;
    private Jenerator jenerator;

    public bool KapiAcik { get; private set; }

    public GuvenlikPaneli(string guvenlikKodu, Jenerator jenerator)
    {
        this.guvenlikKodu = guvenlikKodu;
        this.jenerator = jenerator;
        KapiAcik = false;
    }

    public void Etkiles(Oyuncu oyuncu)
    {

        if (KapiAcik)
        {
            Console.WriteLine("Guvenlik kapisi zaten acik.");
            return;
        }

        if (!oyuncu.OdaZiyaretEdildiMi("Laboratuvar"))
        {
            Console.WriteLine("Once laboratuvara gidip sensorleri incelemelisin.");
            return;
        }

        if (!jenerator.Calisiyor)
        {
            Console.WriteLine("Guvenlik paneli calismiyor. Once jeneratoru calistirmalisin.");
            return;
        }

        Console.WriteLine("Guvenlik kodunu giriniz:");
        string? girilenKod = Console.ReadLine();

        if (girilenKod != null && girilenKod.Trim() == guvenlikKodu)
        {
            KapiAcik = true;
            Console.WriteLine("Guvenlik kodu dogru! Kapi acildi.");
        }
        else
        {
            oyuncu.HataliSifreDenemesiEkle();
            oyuncu.EnerjiAzalt(10);
            Console.WriteLine("Yanlis kod! Tekrar deneyin.");
        }
    }
}
