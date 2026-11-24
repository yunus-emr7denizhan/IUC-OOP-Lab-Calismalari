using System;
using System.Collections.Generic; // List<Cihaz> yapısını kullanabilmek için gerekli

enum CihazTuru
{
    Lamba,
    Klima,
    GuvenlikSistemi
}

class Cihaz
{
    public int Kimlik { get; private set; }
    public string Ad { get; set; }
    public CihazTuru Tur { get; private set; }
    public bool AcikMi { get; private set; }

    public Cihaz(int kimlik, string ad, CihazTuru tur)
    {
        Kimlik = kimlik;
        Ad = ad;
        Tur = tur;
        AcikMi = false; // Yeni oluşturulan her cihaz başlangıçta kapalıdır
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

    public void BilgileriGoster()
    {
        string durum = AcikMi ? "Açık" : "Kapalı";
        Console.WriteLine($"Kimlik: {Kimlik} | Ad: {Ad} | Tür: {Tur} | Durum: {durum}");
    }
}

class Program
{
    static void Main()
    {
        // 1. Cihazları tutacak liste ve başlangıç cihazları
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Cihaz(1, "Salon Lambası", CihazTuru.Lamba),
            new Cihaz(2, "Oturma Odası Kliması", CihazTuru.Klima),
            new Cihaz(3, "Giriş Kapısı Alarmı", CihazTuru.GuvenlikSistemi)
        };

        bool devamEt = true;

        while (devamEt)
        {
            Console.WriteLine("\n===== AKILLI EV YÖNETİM SİSTEMİ =====");
            Console.WriteLine("1 - Cihazları Listele");
            Console.WriteLine("2 - Yeni Cihaz Ekle");
            Console.WriteLine("3 - Cihaz Aç");
            Console.WriteLine("4 - Cihaz Kapat");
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

                    // Aynı kimlik kontrolü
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

                    Console.WriteLine("Cihaz Türü Seçiniz (0: Lamba, 1: Klima, 2: GuvenlikSistemi): ");
                    if (!int.TryParse(Console.ReadLine(), out int turSecim) || turSecim < 0 || turSecim > 2)
                    {
                        Console.WriteLine("Hata: Geçersiz cihaz türü seçimi.");
                        break;
                    }

                    CihazTuru secilenTur = (CihazTuru)turSecim;
                    cihazlar.Add(new Cihaz(yeniKimlik, yeniAd, secilenTur));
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
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                    }
                    else
                    {
                        kapanacakCihaz.Kapat();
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

