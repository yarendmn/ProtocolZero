Oyuncu oyuncu = new Oyuncu("Yaren", 100, "Giris");


// Oyuncuya sigorta veriyoruz.
oyuncu.EsyaTopla("Sigorta");

// Nesneleri oluşturuyoruz.
Jenerator jenerator = new Jenerator();
Laboratuvar laboratuvar = new Laboratuvar();

string kod = laboratuvar.GuvenlikKoduHesapla();

Console.WriteLine("Hesaplanan guvenlik kodu: " + kod);

GuvenlikPaneli panel = new GuvenlikPaneli(kod);

// Interface üzerinden iki nesneyi de tutuyoruz.
IEtkilesilebilir[] nesneler =
{
    jenerator,
    panel
};

// Her nesneyle etkileşime geçiyoruz.
foreach (IEtkilesilebilir nesne in nesneler)
{
    nesne.Etkiles(oyuncu);
}