using System;
using System.Collections.Generic;

public class Oyuncu
{
    private string ad;
    private int enerji;
    private List<string> envanter;
    private string bulunduguOda;
    private List<string> ziyaretEdilenOdalar;

    public string Ad
    {
        get { return ad; }
    }

    public int Enerji
    {
        get { return enerji; }
    }

    public string BulunduguOda
    {
        get { return bulunduguOda; }
    }

    public List<string> Envanter
    {
        get { return envanter; }
    }

    public int ToplananEsyaSayisi { get; private set; }
    public int ZiyaretEdilenOdaSayisi
    {
        get { return ziyaretEdilenOdalar.Count; }
    }
    public int HataliSifreDenemesi { get; private set; }

    public Oyuncu(string ad, int enerji, string bulunduguOda)
    {
        this.ad = ad;
        this.enerji = enerji;
        this.bulunduguOda = bulunduguOda;

        envanter = new List<string>();
        ziyaretEdilenOdalar = new List<string>();

        ziyaretEdilenOdalar.Add(bulunduguOda);
        ToplananEsyaSayisi = 0;
        HataliSifreDenemesi = 0;
    }

    public bool EsyaTopla(string esya)
    {
        if (!envanter.Contains(esya))
        {
            envanter.Add(esya);
            ToplananEsyaSayisi++;
            Console.WriteLine(esya + " envantere eklendi.");
            return true;
        }

        Console.WriteLine(esya + " zaten envanterde var.");
        return false;
    }

    public bool EnvanterdeVarMi(string esya)
    {
        return envanter.Contains(esya);
    }

    public void EnerjiAzalt(int miktar)
    {
        if (miktar <= 0)
        {
            return;
        }

        enerji -= miktar;

        if (enerji < 0)
        {
            enerji = 0;
        }

        Console.WriteLine("Enerji " + miktar + " azaldi. Kalan enerji: " + enerji);
    }

    public bool OdaDegistir(string yeniOda)
    {
        if (bulunduguOda == yeniOda)
        {
            Console.WriteLine("Zaten bu odadasin.");
            return false;
        }

        if (enerji < 5)
        {
            Console.WriteLine("Baska odaya gecmek icin en az 5 enerji gerekli.");
            return false;
        }

        enerji -= 5;
        bulunduguOda = yeniOda;

        if (!ziyaretEdilenOdalar.Contains(yeniOda))
        {
            ziyaretEdilenOdalar.Add(yeniOda);
        }

        Console.WriteLine("Oyuncu " + bulunduguOda + " odasina gecti.");
        Console.WriteLine("Oda degistirme maliyeti: 5 enerji. Kalan enerji: " + enerji);
        return true;
    }

    public bool OdaZiyaretEdildiMi(string odaAdi)
    {
        return ziyaretEdilenOdalar.Contains(odaAdi);
    }

    public void HataliSifreDenemesiEkle()
    {
        HataliSifreDenemesi++;
    }

    public void EnvanteriGoster()
    {
        Console.WriteLine("\n--- ENVANTER ---");

        if (envanter.Count == 0)
        {
            Console.WriteLine("Envanter bos.");
        }
        else
        {
            foreach (string esya in envanter)
            {
                Console.WriteLine("- " + esya);
            }
        }

        Console.WriteLine("Toplam esya: " + envanter.Count);
    }
}