using System.Data.Common;
using Microsoft.EntityFrameworkCore;

await using var db = new OkulDb();
await db.Database.EnsureCreatedAsync();      // veritabanı yoksa oluşturur

db.Ogrenciler.Add(new Ogrenci { Ad = "Elif", Sehir = "Ankara" });
await db.SaveChangesAsync();

foreach (var o in await db.Ogrenciler.ToListAsync())
    Console.WriteLine($"{o.Id} {o.Ad} {o.Sehir}");

class Ogrenci                                // tablo satırı
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string Sehir { get; set; } = "";
}

class OkulDb : DbContext                     // veritabanı oturumu
{
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();   // tablo

    protected override void OnConfiguring(DbContextOptionsBuilder o)
        => o.UseSqlite("Data Source=okul.db");
}

class OgrenciDeposu
{
    private readonly OkulDb db;
    
    public OgrenciDeposu(OkulDb db)
    {
        this.db = db;
    }

    public async Task EkleAsync(Ogrenci ogrenci)
    {
        db.Ogrenciler.Add(ogrenci);
        await db.SaveChangesAsync();
    }

    public async Task SilAsync(Ogrenci ogrenci)
    {
        db.Ogrenciler.Remove(ogrenci);
        await db.SaveChangesAsync();
    }

    public async Task SehirGuncelle(int id, string yeniSehir)
    {
        var ogrenci = await db.Ogrenciler.FindAsync(id);
        if(ogrenci == null) return;
        
        ogrenci.Sehir = yeniSehir;
        await db.SaveChangesAsync();
    }

    public async Task BolumOrtalamalariniBul()
    {
        var ogrenciler = await db.Ogrenciler    
    }
}


