
using System;
using System.Collections.Generic;

public class OdaYonetimi
{
    private Dictionary<string, Oda> odalar;

    public Depo DepoOdasi { get; private set; }
    public Laboratuvar LaboratuvarOdasi { get; private set; }


    public OdaYonetimi()
    {
        odalar = new Dictionary<string, Oda>();

        KontrolOdasi kontrolOdasi = new KontrolOdasi();
        DepoOdasi = new Depo();
        LaboratuvarOdasi = new Laboratuvar();
        GuvenlikCikisi guvenlikCikisi = new GuvenlikCikisi();

        odalar.Add("Kontrol Odasi", new KontrolOdasi());
        odalar.Add("Depo", new Depo());
        odalar.Add("Laboratuvar", new Laboratuvar());
        odalar.Add("Guvenlik Cikisi", new GuvenlikCikisi());
    }

    public Oda? OdaBul(string odaAdi)
    {
        if (odalar.ContainsKey(odaAdi))
        {
            return odalar[odaAdi];
        }

        return null;
    }

    public List<string> OdaAdlariniGetir()
    {
        return new List<string>(odalar.Keys);
    }

    public void OdalariGoster()
    {
        Console.WriteLine("Mevcut odalar:");

        foreach (KeyValuePair<string, Oda> oda in odalar)
        {
            Console.WriteLine("- " + oda.Key);
        }
    }


    public void OdayaGec(Oyuncu oyuncu, string odaAdi)
    {
        Oda? hedefOda = OdaBul(odaAdi);

       if (hedefOda == null)
        {
            Console.WriteLine("Boyle bir oda bulunamadi!");
            return;
        }

        if (hedefOda.Ad == oyuncu.BulunduguOda)
        {
            Console.WriteLine("Zaten bu odadasin.");
            return;
        }

        if (oyuncu.Enerji < 5)
        {
            Console.WriteLine("Baska odaya gecmek icin en az 5 enerji gerekli.");
            return;
        }

        if (hedefOda is Laboratuvar laboratuvar)
        {
            if (!laboratuvar.KapiyiAc(oyuncu))
            {
                return;
            }
        }

        if (!hedefOda.OdayaGir())
        {
            return;
        }

        oyuncu.OdaDegistir(hedefOda.Ad);
    }

}
