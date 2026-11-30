Oyuncu oyuncu = new Oyuncu("Yaren", 100, "Oda1");

Console.WriteLine($"Oyuncu Adı: {oyuncu.Ad}");
Console.WriteLine($"Kalan Enerji: {oyuncu.Enerji}");
Console.WriteLine($"Bulunduğu Oda: {oyuncu.BulunduguOda}");

oyuncu.EsyaTopla("Anahtar");
oyuncu.EsyaTopla("Sigorta");

oyuncu.EnvanteriGoster();


oyuncu.OdaDegistir("Depo");