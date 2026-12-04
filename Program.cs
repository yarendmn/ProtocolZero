Oyuncu oyuncu = new Oyuncu("Yaren", 100, "Giris");

Console.WriteLine($"Oyuncu Adı: {oyuncu.Ad}");
Console.WriteLine($"Kalan Enerji: {oyuncu.Enerji}");
Console.WriteLine($"Bulunduğu Oda: {oyuncu.BulunduguOda}");

oyuncu.EsyaTopla("Anahtar");
oyuncu.EsyaTopla("Sigorta");

oyuncu.EnvanteriGoster();


oyuncu.OdaDegistir("Depo");

Console.WriteLine("");

KontrolOdasi kontrol = new KontrolOdasi();
Depo depo = new Depo();
Laboratuvar laboratuvar = new Laboratuvar();
GuvenlikCikisi cikis = new GuvenlikCikisi();

kontrol.OdayiIncele();
depo.OdayiIncele();
laboratuvar.OdayiIncele();
cikis.OdayiIncele();

Console.WriteLine("");


Laboratuvar laboratuvar1 = new Laboratuvar();

// Önce kapıyı kontrol et
laboratuvar.OdayaGir();

// Erişim kartı al
oyuncu.EsyaTopla("Erisim Karti");

// Kapıyı aç
laboratuvar.KapiyiAc(oyuncu);

// Tekrar girmeyi dene
laboratuvar.OdayaGir();


Oda[] odalar =
{
    new KontrolOdasi(),
    new Depo(),
    new Laboratuvar(),
    new GuvenlikCikisi()
};

foreach (Oda oda in odalar)
{
    oda.OdayiIncele();
}
