using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("          PROTOCOL ZERO             ");
        Console.WriteLine("====================================");
        Console.WriteLine("Guvenlik sistemi kontrolden cikti.");
        Console.WriteLine("Tesisten cikmak icin jeneratoru calistir ve guvenlik kodunu bul.");
        Console.WriteLine();

        Console.Write("Oyuncu adini gir: ");
        string ad = Console.ReadLine() ?? "Oyuncu";

        if (string.IsNullOrWhiteSpace(ad))
        {
            ad = "Oyuncu";
        }

        Oyuncu oyuncu = KarakterSec(ad);

        OdaYonetimi odaYonetimi = new OdaYonetimi();
        Jenerator jenerator = new Jenerator();
        string guvenlikKodu = odaYonetimi.LaboratuvarOdasi.GuvenlikKoduHesapla();
        GuvenlikPaneli guvenlikPaneli = new GuvenlikPaneli(guvenlikKodu, jenerator);
        SifreliTerminal terminal = new SifreliTerminal();

        bool oyunDevam = true;

        while (oyunDevam && oyuncu.Enerji > 0 && !guvenlikPaneli.KapiAcik)
        {
            MenuGoster(oyuncu, jenerator);
            Console.Write("Secimin: ");

            string? secimMetni = Console.ReadLine();

            if (!int.TryParse(secimMetni, out int secim))
            {
                Console.WriteLine("Lutfen gecerli bir sayi gir.\n");
                continue;
            }

            switch (secim)
            {
                case 1:
                    OdayiIncele(oyuncu, odaYonetimi);
                    break;

                case 2:
                    OdaDegistirmeMenusu(oyuncu, odaYonetimi);
                    break;

                case 3:
                    oyuncu.EnvanteriGoster();
                    break;

                case 4:
                    BulunduguOdaylaEtkiles(oyuncu, odaYonetimi, jenerator, guvenlikPaneli);
                    break;

                case 5:
                    DurumGoster(oyuncu, jenerator);
                    break;

                case 6:
                    if (oyuncu.BulunduguOda == "Kontrol Odasi")
                    {
                        terminal.Etkiles();
                    }
                    else
                    {
                        Console.WriteLine("Sifreli terminali kullanmak icin Kontrol Odasinda olmalisin.");
                    }
                    break;

                case 0:
                    oyunDevam = false;
                    break;

                default:
                    Console.WriteLine("Gecersiz secim. Tekrar dene.");
                    break;
            }

            Console.WriteLine();
        }

        if (guvenlikPaneli.KapiAcik)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("TEBRIKLER! TESISTEN BASARIYLA KACTIN.");
            Console.WriteLine("====================================");
        }
        else if (oyuncu.Enerji <= 0)
        {
            Console.WriteLine("Enerjin tukenmis durumda. Gorev basarisiz oldu.");
        }
        else
        {
            Console.WriteLine("Oyundan cikildi.");
        }

        OyunSonuRaporuGoster(oyuncu, jenerator, guvenlikPaneli);
    }

    private static Oyuncu KarakterSec(string ad)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Karakterini sec:");
            Console.WriteLine("1. Muhendis (110 enerji)");
            Console.WriteLine("2. Guvenlik Gorevlisi (baslangicta erisim karti)");
            Console.Write("Secimin: ");

            string? secim = Console.ReadLine();

            if (secim == "1")
            {
                Console.WriteLine("Muhendis karakterini sectin. Baslangic enerjin 110.");
                return new Muhendis(ad);
            }

            if (secim == "2")
            {
                Console.WriteLine("Guvenlik gorevlisini sectin. Erisim kartin envanterine eklendi.");
                return new GuvenlikGorevlisi(ad);
            }

            Console.WriteLine("Lutfen 1 veya 2 gir.");
        }
    }

    private static void MenuGoster(Oyuncu oyuncu, Jenerator jenerator)
    {
        Console.WriteLine("---------- PROTOCOL ZERO ----------");
        Console.WriteLine("Oyuncu: " + oyuncu.Ad);
        Console.WriteLine("Konum: " + oyuncu.BulunduguOda);
        Console.WriteLine("Enerji: " + oyuncu.Enerji);
        Console.WriteLine("Jenerator: " + (jenerator.Calisiyor ? "Calisiyor" : "Kapali"));
        Console.WriteLine();
        Console.WriteLine("1. Bulundugum odayi incele");
        Console.WriteLine("2. Baska odaya git");
        Console.WriteLine("3. Envanteri goruntule");
        Console.WriteLine("4. Bulundugum odada etkilesime gec");
        Console.WriteLine("5. Durum bilgilerimi gor");
        Console.WriteLine("6. Sifreli terminali kullan (ekstra)");
        Console.WriteLine("0. Oyundan cik");
    }

    private static void OdayiIncele(Oyuncu oyuncu, OdaYonetimi odaYonetimi)
    {
        Oda? oda = odaYonetimi.OdaBul(oyuncu.BulunduguOda);

        if (oda != null)
        {
            oda.OdayiIncele();
        }
    }

    private static void OdaDegistirmeMenusu(Oyuncu oyuncu, OdaYonetimi odaYonetimi)
    {
        List<string> odaAdlari = odaYonetimi.OdaAdlariniGetir();

        Console.WriteLine("\nGitmek istedigin odayi sec:");

        for (int i = 0; i < odaAdlari.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + odaAdlari[i]);
        }

        Console.Write("Oda numarasi: ");
        string? secimMetni = Console.ReadLine();

        if (!int.TryParse(secimMetni, out int secim))
        {
            Console.WriteLine("Gecersiz oda numarasi.");
            return;
        }

        if (secim < 1 || secim > odaAdlari.Count)
        {
            Console.WriteLine("Bu numarada bir oda yok.");
            return;
        }

        odaYonetimi.OdayaGec(oyuncu, odaAdlari[secim - 1]);
    }

    private static void BulunduguOdaylaEtkiles(
        Oyuncu oyuncu,
        OdaYonetimi odaYonetimi,
        Jenerator jenerator,
        GuvenlikPaneli guvenlikPaneli)
    {
        if (oyuncu.BulunduguOda == "Depo")
        {
            odaYonetimi.DepoOdasi.EsyalariTopla(oyuncu);
        }
        else if (oyuncu.BulunduguOda == "Kontrol Odasi")
        {
            IEtkilesilebilir etkilesim = jenerator;
            etkilesim.Etkiles(oyuncu);
        }
        else if (oyuncu.BulunduguOda == "Laboratuvar")
        {
            odaYonetimi.LaboratuvarOdasi.OdayiIncele();
        }
        else if (oyuncu.BulunduguOda == "Guvenlik Cikisi")
        {
            IEtkilesilebilir etkilesim = guvenlikPaneli;
            etkilesim.Etkiles(oyuncu);
        }
        else
        {
            Console.WriteLine("Bu odada etkilesime girilecek bir nesne yok.");
        }
    }

    private static void DurumGoster(Oyuncu oyuncu, Jenerator jenerator)
    {
        Console.WriteLine("\n--- OYUNCU DURUMU ---");
        Console.WriteLine("Ad: " + oyuncu.Ad);
        Console.WriteLine("Bulundugu oda: " + oyuncu.BulunduguOda);
        Console.WriteLine("Enerji: " + oyuncu.Enerji);
        Console.WriteLine("Ziyaret edilen farkli oda: " + oyuncu.ZiyaretEdilenOdaSayisi);
        Console.WriteLine("Toplanan esya: " + oyuncu.ToplananEsyaSayisi);
        Console.WriteLine("Hatali sifre denemesi: " + oyuncu.HataliSifreDenemesi);
        Console.WriteLine("Jenerator: " + (jenerator.Calisiyor ? "Calisiyor" : "Kapali"));
    }

    private static void OyunSonuRaporuGoster(
        Oyuncu oyuncu,
        Jenerator jenerator,
        GuvenlikPaneli guvenlikPaneli)
    {
        Console.WriteLine();
        Console.WriteLine("========== OYUN SONU RAPORU ==========");
        Console.WriteLine("Oyuncu: " + oyuncu.Ad);
        Console.WriteLine("Son konum: " + oyuncu.BulunduguOda);
        Console.WriteLine("Kalan enerji: " + oyuncu.Enerji);
        Console.WriteLine("Ziyaret edilen farkli oda: " + oyuncu.ZiyaretEdilenOdaSayisi);
        Console.WriteLine("Toplanan esya: " + oyuncu.ToplananEsyaSayisi);
        Console.WriteLine("Hatali sifre denemesi: " + oyuncu.HataliSifreDenemesi);
        Console.WriteLine("Jenerator calisiyor mu: " + (jenerator.Calisiyor ? "Evet" : "Hayir"));
        Console.WriteLine("Cikis kapisi acik mi: " + (guvenlikPaneli.KapiAcik ? "Evet" : "Hayir"));
        oyuncu.EnvanteriGoster();
        Console.WriteLine("======================================");
    }
}