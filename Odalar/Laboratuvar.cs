using System;

public class Laboratuvar : Oda
{
    private int[] sensorler = {18, 25, 14, 33};

    public Laboratuvar()
        : base("Laboratuvar", "Tesisin arastirma laboratuvari")
    {
        ErisimeAcik = false;
    }

        public bool KapiyiAc(Oyuncu oyuncu)
        {
            if (ErisimeAcik)
            {
            return true;
            }

        if (oyuncu.EnvanterdeVarMi("Erisim Karti"))
        {
            ErisimeAcik = true;
            Console.WriteLine("Laboratuvar kapisi acildi!");
            return true;
        }
        else
        {
            Console.WriteLine("Erisim kartin yok! Kapi acilamiyor.");
            return true;
        }
    }

    public override void OdayiIncele()
    {
        Console.WriteLine("Laboratuvardasin. ");
        Console.WriteLine("Sensor verileri: ");

        foreach (int sensor in sensorler)
        {
            Console.WriteLine(sensor);
        }
    }

        public string GuvenlikKoduHesapla()
    {
        int enBuyuk = sensorler[0];
        int yirmidenBuyukSayisi = 0;

        for (int i = 0; i < sensorler.Length; i++)
        {
            if (sensorler[i] > enBuyuk)
            {
                enBuyuk = sensorler[i];
            }

            if (sensorler[i] > 20)
            {
                yirmidenBuyukSayisi++;
            }
        }

        return enBuyuk.ToString() + yirmidenBuyukSayisi.ToString();
    }
}