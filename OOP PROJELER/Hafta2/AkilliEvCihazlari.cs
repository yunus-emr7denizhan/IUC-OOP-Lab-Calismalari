using System;
using System.Collections.Generic;


interface IAyarlanabilir
{
    void Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik { get; private set; }
    public string Ad { get; set; }
    public bool AcikMi { get; private set; }

    public abstract CihazTuru Tur { get; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        if (AcikMi)
        {
            Console.WriteLine($"{Ad} zaten açık durumda.");
        }
        else
        {
            AcikMi = true;
            Console.WriteLine($"{Ad} açıldı.");
        }
    }

    public void Kapat()
    {
        if (!AcikMi)
        {
            Console.WriteLine($"{Ad} zaten kapalı durumda.");
        }
        else
        {
            AcikMi = false;
            Console.WriteLine($"{Ad} kapatıldı.");
        }
    }

    public virtual void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    private int parlaklik;

    public override CihazTuru Tur => CihazTuru.Lamba;

    public int Parlaklik
    {
        get => parlaklik;
        private set
        {
            if (value < 1 || value > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Parlaklık değeri 1 ile 100 arasında olmalıdır.");
            }

            parlaklik = value;
        }
    }

    public Lamba(int kimlik, string ad)
        : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public void Ayarla(int deger)
    {
        Parlaklik = deger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık: %{Parlaklik}");
    }
}

class Klima : Cihaz, IAyarlanabilir
{
    private int hedefSicaklik;

    public override CihazTuru Tur => CihazTuru.Klima;

    public int HedefSicaklik
    {
        get => hedefSicaklik;
        private set
        {
            if (value < 1 || value > 30)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Hedef sıcaklık 1 ile 30 derece arasında olmalıdır.");
            }

            hedefSicaklik = value;
        }
    }

    public Klima(int kimlik, string ad)
        : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public void Ayarla(int deger)
    {
        HedefSicaklik = deger;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef sıcaklık: {HedefSicaklik}°C");
    }
}

class GuvenlikSistemi : Cihaz
{
    public override CihazTuru Tur => CihazTuru.GuvenlikSistemi;

    public GuvenlikSistemi(int kimlik, string ad)
        : base(kimlik, ad)
    {
    }
}

class Program
{
    static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambası"),
            new Klima(2, "Oturma Odası Kliması"),
            new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
        };

        bool devamEt = true;

        while (devamEt)
        {
            Console.WriteLine("\n===== AKILLI EV YÖNETİM SİSTEMİ =====");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Yeni Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
            Console.WriteLine("5 - Ayarlanabilir Cihazı Ayarla");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");

            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    Console.WriteLine("\n--- Cihaz Listesi ---");

                    foreach (Cihaz cihaz in cihazlar)
                    {
                        cihaz.BilgileriGoster();
                    }

                    break;

                case "2":
                    Console.Write("\nYeni Cihaz Kimliği (Sayı): ");

                    if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    bool kimlikVarMi = false;

                    foreach (Cihaz cihaz in cihazlar)
                    {
                        if (cihaz.Kimlik == yeniKimlik)
                        {
                            kimlikVarMi = true;
                            break;
                        }
                    }

                    if (kimlikVarMi)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
                        break;
                    }

                    Console.Write("Cihaz Adı: ");
                    string yeniAd = Console.ReadLine();

                    Console.WriteLine(
                        "Cihaz Türü Seçiniz (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ");

                    if (!int.TryParse(Console.ReadLine(), out int turSecim)
                        || turSecim < 0
                        || turSecim > 2)
                    {
                        Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                        break;
                    }

                    Cihaz yeniCihaz = turSecim switch
                    {
                        0 => new Lamba(yeniKimlik, yeniAd),
                        1 => new Klima(yeniKimlik, yeniAd),
                        2 => new GuvenlikSistemi(yeniKimlik, yeniAd),
                        _ => null
                    };

                    cihazlar.Add(yeniCihaz);
                    Console.WriteLine("Yeni cihaz başarıyla eklendi.");
                    break;

                case "3":
                    Console.Write("\nAçmak istediğiniz cihazın kimliği: ");

                    if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    Cihaz acilacakCihaz = cihazlar.Find(
                        cihaz => cihaz.Kimlik == acilacakKimlik);

                    if (acilacakCihaz == null)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                    }
                    else
                    {
                        acilacakCihaz.Ac();
                    }

                    break;

                case "4":
                    Console.Write("\nKapatmak istediğiniz cihazın kimliği: ");

                    if (!int.TryParse(Console.ReadLine(), out int kapanacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    Cihaz kapanacakCihaz = cihazlar.Find(
                        cihaz => cihaz.Kimlik == kapanacakKimlik);

                    if (kapanacakCihaz == null)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                    }
                    else
                    {
                        kapanacakCihaz.Kapat();
                    }

                    break;

                case "5":
                    Console.Write("\nAyarlanacak cihazın kimliği: ");

                    if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    Cihaz ayarlanacakCihaz = cihazlar.Find(
                        cihaz => cihaz.Kimlik == ayarlanacakKimlik);

                    if (ayarlanacakCihaz is not IAyarlanabilir ayarlanabilirCihaz)
                    {
                        Console.WriteLine(
                            "Hata: Bu cihaz ayarlanabilir bir cihaz değildir.");
                        break;
                    }

                    Console.Write("Yeni ayar değerini giriniz: ");

                    if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    try
                    {
                        ayarlanabilirCihaz.Ayarla(yeniDeger);
                        Console.WriteLine("Cihaz ayarı başarıyla güncellendi.");
                    }
                    catch (ArgumentOutOfRangeException hata)
                    {
                        Console.WriteLine($"Hata: {hata.Message}");
                    }

                    break;

                case "0":
                    devamEt = false;
                    Console.WriteLine("Sistemden çıkılıyor...");
                    break;

                default:
                    Console.WriteLine("Hata: Geçersiz menü seçimi.");
                    break;
            }
        }
    }
}