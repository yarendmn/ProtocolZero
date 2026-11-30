using System;
using System.Collections.Generic;

public class Oyuncu
{
    private string ad ;
    private int enerji;
    private List<string> envanter;
    private string bulunduguOda;


    public Oyuncu(string ad, int enerji, string bulunduguOda)
    {
        this.ad = ad;
        this.enerji = enerji;
        this.envanter = new List<string>();
        this.bulunduguOda = bulunduguOda;
    }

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

    public void EsyaTopla(string esya)
    {
        if(!envanter.Contains(esya))
        {
            envanter.Add(esya);
            Console.WriteLine($"{esya} envantere eklendi.");
        }
        else
        {
            Console.WriteLine($"{esya} zaten envanterde var.");
        }
    }

    public void EnerjiAzalt(int miktar)
    {
        enerji -= miktar;
        if (enerji < 0)
        {
            enerji = 0;
        }

        Console.WriteLine($"Enerji {miktar} kadar azaldı. Kalan enerji: {enerji}");
    }

    public void OdaDegistir(string yeniOda)
    {
        bulunduguOda = yeniOda;

        EnerjiAzalt(5); // Oda değiştirirken enerji azalır
        Console.WriteLine($"Oyuncu {bulunduguOda} odasına geçti.");
    }

    public void EnvanteriGoster()
    {
        Console.WriteLine("Envanter:");
        if (envanter.Count == 0)
        {
            Console.WriteLine("Envanter boş.");
        }
        else
        {
            foreach (var esya in envanter)
            {
                Console.WriteLine($"- {esya}");
            }
        }

        Console.WriteLine($"Envanterdeki eşya sayısı: {envanter.Count}");
    }


}