using System;

interface IAyarlanabilir
{
    bool Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik { get; private set; }
    public string Ad { get; set; }
    public bool AcikMi { get; private set; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public bool Ac()
    {
        if (AcikMi)
        {
            Console.WriteLine($"{Ad} zaten açık durumda.");
            return false;
        }

        AcikMi = true;
        return true;
    }

    public bool Kapat()
    {
        if (!AcikMi)
        {
            Console.WriteLine($"{Ad} zaten kapalı durumda.");
            return false;
        }

        AcikMi = false;
        return true;
    }

    public abstract void BilgileriGoster();
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Hata: Kapalı bir lambanın parlaklığı ayarlanamaz. Önce lambayı açınız.");
            return false;
        }

        if (deger < 1 || deger > 100)
        {
            Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer (%{Parlaklik}) korundu.");
            return false;
        }

        Parlaklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"[Lamba] Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum} | Parlaklık: %{Parlaklik}");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    public int HedefSicaklik { get; private set; }

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Hata: Kapalı bir klimanın sıcaklığı ayarlanamaz. Önce klimayı açınız.");
            return false;
        }

        if (deger < 16 || deger > 30)
        {
            Console.WriteLine($"Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer ({HedefSicaklik} °C) korundu.");
            return false;
        }

        HedefSicaklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"[Klima] Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    public override void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"[Güvenlik Sistemi] Kimlik: {Kimlik} | Ad: {Ad} | Durum: {durum}");
    }
}