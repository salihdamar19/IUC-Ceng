//Soru
using System.Data.Common;
using System.Security.Cryptography.X509Certificates;

public double h(List<Ogrenci> x)
{
    double t = 0;
    int s = 0;
    for (int i = 0; i < x.Count; i++)
    {
        if (x[i].Bolum == "Bilgisayar")
        {
            t = t + x[i].Ort;
            s++;
        }
    }
    return t / s;
}
//Cevap
public double bilgisayarOrtGetir(List<Ogrenci> ogrenciler)
{
    double toplamAGNO = 0;
    int ogrenciSayisi = 0;
    for(int  i = 0; i < ogrenciler.Count(); i++)
    {
        if(ogrenciler[i].Bolum == "Bilgisayar")
        {
            toplamAGNO += ogrenciler[i].Ort;
            ogrenciSayisi++;            
        }
    }
    return toplamAGNO / ogrenciSayisi;
}

//Soru 
public void Kayit(Uye u)
{
    if (u != null)
    {
        if (u.Yas >= 18)
        {
            decimal ucret = 500;
            if (u.OgrenciMi == true) ucret = ucret * 0.5m;
            File.AppendAllText("uyeler.txt", u.Ad + "," + ucret);
            Console.WriteLine("Mail gonderildi: " + u.Mail);
        }
    }
}
//Cevap

const decimal ogrenciIndirimi = 0.5m;

public void Kayit(Uye uye)
{
    if(uye == null) return;
    if(uye.yas < 18) return;
    decimal ucret = 500;
    if (uye.OgernciMi) ucret = ucret * ogrenciIndirimi;
    File.AppendAllText("uyeler.txt", uye.Ad + "," + ucret);
    Console.WriteLine("Mail gonderildi: " + uye.Mail);
}
// Cevaptan emin degilim

// Soru
public void Yazdir()
{
    var bolumler = db.Bolumler.ToList();
    foreach (var b in bolumler)
    {
        var ogrenciler = db.Ogrenciler.Where(o => o.BolumId == b.Id).ToList();
        Console.WriteLine(b.Ad + ": " + ogrenciler.Count);
    }
}
//Cevap: 101

public void Yazdir()
{
    var ozet = db.Bolumler
        .Select(b => new {b.Ad, Sayi = b.Ogrenciler.Count()})
        .ToListAsync();
    foreach(var ogrenci in ozet) Console.Wril
}

//Soru ve Cevap
public string Rapor()
{
    string kur = http.GetStringAsync("https://ornek.com/kur").Result; // I-O bound
    string hava = http.GetStringAsync("https://ornek.com/hava").Result; // I-O bound
    int asal = AsalSay(10_000_000); // CPU bound
    return kur + hava + asal;
}

// Soru 5
class Cihaz
{
    public string Tur;
    public double Watt;

    public double GunlukTuketim()
    {
        if (Tur == "Lamba") return Watt * 5;
        else if (Tur == "Klima") return Watt * 8;
        else return 0;
    }
}
// Yarin buzdolabi eklenirse burasi patlar GunlukTuketim 0 verir veya class'in degistirilmesi gerekir sikinti baba 
// Onun yerine strategy kullan kafa rahat olsun moruk

//Cevap
const decimal LambaTuketimKatsayisi = 0.5m;
const decimal KlimaTuketimKatsayisi = 0.8m;

abstract class Cihaz
{
    public string Tur;
    public double Watt;

    public virtual double GunlukTuketim()
    {
        return 0;
    }
}

class Lamba : Cihaz
{
    public override double GunlukTuketim()
    {
        return Watt * LambaTuketimKatsayisi;
    }
}

class Klima : Cihaz
{
    public override double GunlukTuketim()
    {
        return Watt * KlimaTuketimKatsayisi;
    }
}

// Sorun
public List<string> g(List<Ogrenci> y)
{
    var r = new List<string>();
    foreach (var o in y)
        if (o.Sehir == "Ankara" && o.Ort >= 2.5) r.Add(o.Ad);
    return r;
}

// Cozum
    public List<string> yuksekAnkaralilar(List<Ogrenci> ogr)
    {
        return ogr.Where(o => o.Sehir == "Ankara" && o.Ort >= 2.5).Select(o => o.Ad);
    }

// Soru
public string SiparisOzeti(int id)
{
    var musteri = http.GetStringAsync("https://ornek.com/musteri/" + id).Result;
    var kargo = http.GetStringAsync("https://ornek.com/kargo/" + id).Result;

    File.WriteAllText("ozet.txt", musteri + kargo);
    return musteri + kargo;
}

//Cevap
async public Task<string> siparisOzetiAsync(int id)
{
    Task<string> musteriTask = http.GetStringAsync("https://ornek.com/musteri/" + id);
    Task<string> kargoTask = http.GetStringAsync("https://ornek.com/kargo/" + id);

    await Task.WhenAll(musteriTask, kargoTask);
    string ozet = await musteriTask + await kargoTask;

    await File.WriteAllTextAsync("ozet.txt", ozet);
    return ozet;

}

// eski hali
public string NotOku()
{
    return File.ReadAllTextAsync("not.txt").Result;
}

// yeni hali
public async Task<string> NotOkuAsync()
{
    return await File.ReadAllTextAsync("not.txt");
}

// eski hali
public List<Ogrenci> OgrencileriGetir()
{
    return db.Ogrenciler.Where(o => o.Ort >= 2.5).ToList();
}
// yeni hali
public async Task<Ogrenci> OgrencileriGetirAsync()
{
    return await db.Ogrenciler.Where(o => o.Ort >= 2.5).ToList();
}

//eski hali
public string HavaRaporu()
{
    string istanbul = http.GetStringAsync("https://ornek.com/istanbul").Result;
    string ankara = http.GetStringAsync("https://ornek.com/ankara").Result;
    return istanbul + ankara;
}
//yeni hali
public async Task<string> HavaRaporuAsync()
{
    Task<string> istanbul = http.GetStringAsync("https://ornek.com/istanbul");
    Task<string> ankara = http.GetStringAsync("https://ornek.com/ankara");

    return await Task.WhenAll(istanbul, ankara);
}

// eski hali
public string Rapor()
{
    string metin = http.GetStringAsync("https://ornek.com/metin").Result;
    int asal = AsalSay(5_000_000);
    return metin + asal;
}
// yeni hali
public async Task<string> RaporAsync()
{
    Task<string> metin = http.GetStringAsync("https://ornek.com/metin");
    Task<int> asal = Task.Run(() => AsalSay(5_000_000));

    await Task.WhenAll(metin, asal);
    return await metin + await asal;
}

// eski hali
public List<string> AnkaraliAdlari()
{
    var hepsi = db.Ogrenciler.ToList();
    var sonuc = new List<string>();
    foreach (var o in hepsi)
        if (o.Sehir == "Ankara") sonuc.Add(o.Ad);
    return sonuc;
}
// yeni hali
public async Task<List<string>> AnkaraliAdlariAsync()
{
    Task<List<string>> ankaralilarOnlarinAMK = db.Ogrenciler
        .Where(o => o.Sehir == "Ankara")
        .Select(o => o.Ad)
        .ToListAsync();
    
    await Task(ankaralilarOnlarinAMK);

    return await ankaralilarOnlarinAMK;
}

// eski hali
public void Do(Siparis s)
{
    if (s != null)
    {
        if (s.Tutar > 0)
        {
            double k = s.Tutar * 0.20;
            double t = s.Tutar + k;
            File.AppendAllText("siparis.txt", s.Id + "," + t);
            Console.WriteLine("Kaydedildi");
        }
    }
}
// yeni hali
const decimal KDV_ORANI = 0.2m
public double SiparisToplamTutarHesapla(Siparis siparis)
{
    if(siparis == null) return;
    if(siparis.Tutar <= 0) return;
    siparis.Tutar += siparis.Tutar * KDV_ORANI;
}

public async Task<string> SiparisKaydet(Siparis siparis)
{
    Task<string> kaydetTask = File.AppendAllTextAsync("siparis.txt", siparis.Id + "," + siparis.Tutar);
    return await kaydetTask;
}

public void SiparisBildir()
{
    Console.WriteLine("Kaydedildi.");
}

// eski hali
public void Islem(Ogrenci o)
{
    if (o != null)
    {
        if (o.Devamsizlik < 14)
        {
            double n = o.Vize * 0.4 + o.Final * 0.6;
            File.AppendAllText("notlar.txt", o.Ad + "," + n);
            Console.WriteLine("Not girildi");
        }
    }
}
// yeni hali
const decimal vize_katsayi = 0.4;
const decimal final_katsayi = 0.6;

public bool ogernci_not_kaydet(Ogrenci o)
{
    if(o == null) return false;
    if(o.Devamsizlik >= 14) return false;
    ogrenci_not_dosyaya_kaydet(o, not_hesapla(o));
    Console.WriteLine("kaydedildi.");
    return true;
}

public double not_hesapla(Ogrenci o)
{
    return o.Vize * vize_katsayi +o.Final * final_katsayi;
}

public async Task ogrenci_not_dosyaya_kaydet(Ogrenci o, double not)
{
    await File.AppendAllTextAsync("notlar.txt", o.Ad, "," + not);
}