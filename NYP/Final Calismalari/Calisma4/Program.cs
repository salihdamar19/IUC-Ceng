var ogrenciler = new List<Ogrenci>
{
    new Ogrenci { Ad = "Elif",   Bolum = "Bilgisayar", Ort = 3.5 },
    new Ogrenci { Ad = "Ali",    Bolum = "Bilgisayar", Ort = 2.5 },
    new Ogrenci { Ad = "Ayse",   Bolum = "Elektrik",   Ort = 3.75 },
    new Ogrenci { Ad = "Can",    Bolum = "Elektrik",   Ort = 3.25 },
    new Ogrenci { Ad = "Zeynep", Bolum = "Makine",     Ort = 2.0 }
};

var sonuc = ogrenciler
    .GroupBy(o => o.Bolum)
    .Select(g => new {Bolum = g.Key, Ortalama = g.Average(o => o.Ort) })
    .OrderByDescending(x => x.Ortalama)
    .ToList();

var bolumBirincileri = ogrenciler

foreach (var x in sonuc)
    Console.WriteLine($"{x.Bolum}: {x.Ortalama}");

class Ogrenci
{
    public string Ad { get; set; } = "";
    public string Bolum { get; set; } = "";
    public double Ort { get; set; }
}
  


