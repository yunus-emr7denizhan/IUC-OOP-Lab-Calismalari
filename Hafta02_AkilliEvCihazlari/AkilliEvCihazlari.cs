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

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false; // Tüm cihazlar başlangıçta kapalıdır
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

    public abstract void BilgileriGoster();
}

class Lamba : Cihaz, IAyarlanabilir
{
    public int Parlaklik { get; private set; }

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50; // Başlangıç parlaklık değeri %50
    }

    public void Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Hata: Kapalı bir lambanın parlaklığı ayarlanamaz. Önce lambayı açınız.");
            return;
        }

        if (deger < 1 || deger > 100)
        {
            Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer (%{Parlaklik}) korundu.");
            return;
        }

        Parlaklik = deger;
        Console.WriteLine($"{Ad} parlaklığı %{Parlaklik} olarak ayarlandı.");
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
        HedefSicaklik = 24; // Başlangıç sıcaklığı 24 °C
    }

    public void Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine("Hata: Kapalı bir klimanın sıcaklığı ayarlanamaz. Önce klimayı açınız.");
            return;
        }

        if (deger < 16 || deger > 30)
        {
            Console.WriteLine($"Hata: Hedef sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer ({HedefSicaklik} °C) korundu.");
            return;
        }

        HedefSicaklik = deger;
        Console.WriteLine($"{Ad} hedef sıcaklığı {HedefSicaklik} °C olarak ayarlandı.");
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

class Program
{
    static void Main()
    {
        // Başlangıç cihazları - Polimophism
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
            Console.WriteLine("5 - Cihaz Ayarla");
            Console.WriteLine("0 - Çıkış");
            Console.Write("Seçiminiz: ");
            string secim = Console.ReadLine();

            switch (secim)
            {
                case "1":
                    Console.WriteLine("\n--- Cihaz Listesi ---");
                    foreach (Cihaz c in cihazlar)
                    {
                        c.BilgileriGoster();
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
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == yeniKimlik)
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

                    Console.Write("Cihaz Türü Seçiniz (0: Lamba, 1: Klima, 2: Güvenlik Sistemi): ");
                    if (!int.TryParse(Console.ReadLine(), out int turSecim) || turSecim < 0 || turSecim > 2)
                    {
                        Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                        break;
                    }

                    if (turSecim == 0)
                        cihazlar.Add(new Lamba(yeniKimlik, yeniAd));
                    else if (turSecim == 1)
                        cihazlar.Add(new Klima(yeniKimlik, yeniAd));
                    else
                        cihazlar.Add(new GuvenlikSistemi(yeniKimlik, yeniAd));

                    Console.WriteLine("Yeni cihaz başarıyla eklendi.");
                    break;

                case "3":
                    Console.Write("\nAçmak istediğiniz cihazın kimliği: ");
                    if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    Cihaz acilacakCihaz = null;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == acilacakKimlik)
                        {
                            acilacakCihaz = c;
                            break;
                        }
                    }

                    if (acilacakCihaz == null)
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                    else
                        acilacakCihaz.Ac();
                    break;

                case "4":
                    Console.Write("\nKapatmak istediğiniz cihazın kimliği: ");
                    if (!int.TryParse(Console.ReadLine(), out int kapanacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    Cihaz kapanacakCihaz = null;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == kapanacakKimlik)
                        {
                            kapanacakCihaz = c;
                            break;
                        }
                    }

                    if (kapanacakCihaz == null)
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                    else
                        kapanacakCihaz.Kapat();
                    break;

                case "5":
                    Console.Write("\nAyarlamak istediğiniz cihazın kimliği: ");
                    if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    Cihaz secilenCihaz = null;
                    foreach (Cihaz c in cihazlar)
                    {
                        if (c.Kimlik == ayarlanacakKimlik)
                        {
                            secilenCihaz = c;
                            break;
                        }
                    }

                    if (secilenCihaz == null)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                        break;
                    }

                    // Cihaz IAyarlanabilir interface'ini uyguluyor mu?
                    if (secilenCihaz is IAyarlanabilir ayarlanabilirCihaz)
                    {
                        if (!secilenCihaz.AcikMi)
                        {
                            Console.WriteLine("Hata: Kapalı bir cihaz ayarlanamaz. Önce cihazı açınız.");
                            break;
                        }

                        if (secilenCihaz is Lamba)
                            Console.Write("Yeni parlaklık değeri (1-100): ");
                        else if (secilenCihaz is Klima)
                            Console.Write("Yeni hedef sıcaklık değeri (16-30 °C): ");

                        if (!int.TryParse(Console.ReadLine(), out int yeniDeger))
                        {
                            Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                            break;
                        }

                        ayarlanabilirCihaz.Ayarla(yeniDeger);
                    }
                    else
                    {
                        Console.WriteLine($"Hata: {secilenCihaz.Ad} ayarlanabilir bir cihaz değildir.");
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