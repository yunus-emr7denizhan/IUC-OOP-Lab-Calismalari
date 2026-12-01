//// Bilgisayar Sistemi (Composition kullanımı)

//using System;

//class Islemci
//{
//    public string Model { get; set; }
//    public int CekirdekSayisi { get; set; }
//    public Islemci(string model, int cekirdekSayisi)
//    {
//        Model = model;
//        CekirdekSayisi = cekirdekSayisi;
//    }

//    public void Calistir()
//    {
//        Console.WriteLine($"{Model} işlemcisi calisti.");
//    }   


//}

//class Bilgisayar
//{
//    public string Marka { get; set; }
//    private Islemci islemci;

//    public Bilgisayar(string marka, string islemciModeli, int cekirdekSayisi)
//    {
//        Marka = marka;
//        islemci = new Islemci(islemciModeli, cekirdekSayisi);
//    }   

//    public void Calistir()
//    {
//        Console.WriteLine($"{Marka} bilgisayari calisti.");
//        Islemci.Calistir();
//    }

//    public void Ac()
//    {
//        Console.WriteLine($"{Marka} bilgisayari acildi.");
//        islemci.Calistir();
//    }

//    public void BilgileriGoster()
//    {
//        Console.WriteLine($"Islemci Modeli: {islemci.Model}");
//        Console.WriteLine($"Cekirdek Sayisi: {islemci.CekirdekSayisi}");
//    }   
//}

//class Program
//{
//    static void Main()
//    {
//        Bilgisayar bilgisayar = new Bilgisayar("Dell", "Intel Core i7", 8);
//        bilgisayar.BilgileriGoster();
//        Console.WriteLine();
//        bilgisayar.Ac();
//    }
//}   