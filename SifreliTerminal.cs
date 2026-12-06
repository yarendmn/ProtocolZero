using System;

public class SifreliTerminal
{
    private string sifreliMesaj = "TFSLFT";

    public void Etkiles()
    {
        Console.WriteLine("Sifreli terminale erisildi.");
        Console.WriteLine("Sifreli mesaj: " + sifreliMesaj);
        Console.WriteLine("Her harfi alfabede bir onceki harfe cevir.");
        Console.Write("Cozdugun mesaji gir: ");

        string? girilenCevap = Console.ReadLine();
        string cozulmusMesaj = SifreyiCoz();

        if (girilenCevap != null && girilenCevap.Trim().ToUpper() == cozulmusMesaj)
        {
            Console.WriteLine("Dogru! Terminalin sifresini cozdun.");
        }
        else
        {
            Console.WriteLine("Bu cevap dogru degil. Tekrar deneyebilirsin.");
            Console.WriteLine("Not: Harfleri bir onceki alfabeye kaydir.");
        }
    }

    private string SifreyiCoz()
    {
        string cozulmusMesaj = "";

        foreach (char harf in sifreliMesaj)
        {
            if (harf >= 'A' && harf <= 'Z')
            {
                if (harf == 'A')
                {
                    cozulmusMesaj += 'Z';
                }
                else
                {
                    cozulmusMesaj += (char)(harf - 1);
                }
            }
            else
            {
                cozulmusMesaj += harf;
            }
        }

        return cozulmusMesaj;
    }
}