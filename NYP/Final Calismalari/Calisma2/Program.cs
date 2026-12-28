using System.ComponentModel.Design;
using Microsoft.Win32.SafeHandles;
class Cihaz
{
    
}

interface IAyarlanabilir
{
    public bool Ayarla();
}

class Perde : Cihaz , IAyarlanabilir
{
    public decimal aciklik {get; private set;}

    public Perde(int kimlik, string ad) : base(kimlik, ad)
    {
        aciklik = 0;
    }

    public bool Ayarla(decimal deger)
    {
        if(deger < 0 || deger > 100) return false;
        aciklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Aciklik: {aciklik}");
    }
}


/*abstract class Calisan
{
    public double Saat { get; set; }
    public abstract double MaasHesapla();
}

class Muhendis : Calisan
{
    public override double MaasHesapla()
    {
        return Saat * 500;
    }
}

class Yonetici : Calisan
{
    public override double MaasHesapla()
    {
        return Saat * 800;
    }
}

class Stajyer : Calisan
{
    public override double MaasHesapla()
    {
        return Saat * 150;
    }
}
*/