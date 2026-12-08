using System;

class Program
{
    static void Main()
    {
        // Bağımlılıkları oluşturup yöneticiye enjekte ediyoruz
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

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
                    yonetici.CihazlariListele();
                    break;

                case "2":
                    Console.Write("\nYeni Cihaz Kimliği (Sayı): ");
                    if (!int.TryParse(Console.ReadLine(), out int yeniKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    if (yonetici.CihazBul(yeniKimlik) != null)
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

                    Cihaz yeniCihaz;
                    if (turSecim == 0)
                        yeniCihaz = new Lamba(yeniKimlik, yeniAd);
                    else if (turSecim == 1)
                        yeniCihaz = new Klima(yeniKimlik, yeniAd);
                    else
                        yeniCihaz = new GuvenlikSistemi(yeniKimlik, yeniAd);

                    yonetici.CihazEkle(yeniCihaz);
                    break;

                case "3":
                    Console.Write("\nAçmak istediğiniz cihazın kimliği: ");
                    if (!int.TryParse(Console.ReadLine(), out int acilacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    yonetici.CihazAc(acilacakKimlik);
                    break;

                case "4":
                    Console.Write("\nKapatmak istediğiniz cihazın kimliği: ");
                    if (!int.TryParse(Console.ReadLine(), out int kapanacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    yonetici.CihazKapat(kapanacakKimlik);
                    break;

                case "5":
                    Console.Write("\nAyarlamak istediğiniz cihazın kimliği: ");
                    if (!int.TryParse(Console.ReadLine(), out int ayarlanacakKimlik))
                    {
                        Console.WriteLine("Hata: Geçerli bir sayı giriniz.");
                        break;
                    }

                    Cihaz secilenCihaz = yonetici.CihazBul(ayarlanacakKimlik);
                    if (secilenCihaz == null)
                    {
                        Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
                        break;
                    }

                    if (!(secilenCihaz is IAyarlanabilir))
                    {
                        Console.WriteLine($"Hata: {secilenCihaz.Ad} ayarlanabilir bir cihaz değildir.");
                        break;
                    }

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

                    yonetici.CihazAyarla(ayarlanacakKimlik, yeniDeger);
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