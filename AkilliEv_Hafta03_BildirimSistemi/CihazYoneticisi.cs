using System;
using System.Collections.Generic;

class CihazYoneticisi
{
    private readonly List<Cihaz> _cihazlar;
    private readonly IBildirimServisi _bildirimServisi;

    // Bildirim servisi dışarıdan constructor ile verilir(Dependency Injection)
    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi;
        _cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambası"),
            new Klima(2, "Oturma Odası Kliması"),
            new GuvenlikSistemi(3, "Giriş Kapısı Alarmı")
        };
    }

    public Cihaz CihazBul(int kimlik)
    {
        foreach (Cihaz c in _cihazlar)
        {
            if (c.Kimlik == kimlik)
            {
                return c;
            }
        }
        return null;
    }

    public void CihazlariListele()
    {
        Console.WriteLine("\n--- Cihaz Listesi ---");
        foreach (Cihaz c in _cihazlar)
        {
            c.BilgileriGoster();
        }
    }

    public void CihazEkle(Cihaz yeniCihaz)
    {
        if (CihazBul(yeniCihaz.Kimlik) != null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz zaten mevcut!");
            return;
        }

        _cihazlar.Add(yeniCihaz);
        _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} sisteme eklendi.");
    }

    public void CihazAc(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
            return;
        }

        if (cihaz.Ac())
        {
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
        }
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
            return;
        }

        if (cihaz.Kapat())
        {
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
        }
    }

    public void CihazAyarla(int kimlik, int yeniDeger)
    {
        Cihaz cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimliğe sahip bir cihaz bulunamadı.");
            return;
        }

        if (cihaz is IAyarlanabilir ayarlanabilirCihaz)
        {
            if (ayarlanabilirCihaz.Ayarla(yeniDeger))
            {
                if (cihaz is Lamba)
                    _bildirimServisi.BildirimGonder($"{cihaz.Ad} parlaklığı %{yeniDeger} olarak ayarlandı.");
                else if (cihaz is Klima)
                    _bildirimServisi.BildirimGonder($"{cihaz.Ad} {yeniDeger} dereceye ayarlandı.");
            }
        }
        else
        {
            Console.WriteLine($"Hata: {cihaz.Ad} ayarlanabilir bir cihaz değildir.");
        }
    }
}