//// Bir Araba ve Motor Sistemi tasarlıyoruz (composition kullanımı)

//class Motor
//{
//    public string Model { get; set; }
//    public int Beygirgucu { get; set; }

//    public Motor(string model, int beygirgucu)
//    {
//        Model = model;
//        Beygirgucu = beygirgucu;
//    }

//    public void Calistir()
//    {
//        Console.WriteLine($"{Model} motoru calisti.");
//    }
//}

//class Araba
//{
//    public string Marka { get; set; }
//    private Motor motor;

//    public Araba(string marka, string motorModeli, int beygirgucu)
//    {
//        Marka = marka;
//        motor = new Motor(motorModeli, beygirgucu);
//    }

//    public void Calistir()
//    {
//        Console.WriteLine($"{Marka} arabasi calisti.");
//        motor.Calistir();
//    }

//    public void BilgileriGoster()
//    {
//        Console.WriteLine($"Motor Modeli: {motor.Model}");
//        Console.WriteLine($"Beygir Gücü: {motor.Beygirgucu}");
//    }
//}

//class Composition_ArabaMotor
//{
//    static void Main()
//    {
//        Araba araba = new Araba("BMW", "V8", 450);
//        araba.Calistir();
//        araba.BilgileriGoster();
//    }
//}
//// Bu çalışmamızda biz aslında Composition kullandık. Bu işlem bir inheritance değildir . çünkü motor sınıfı ve araba sınıfı arasında bir is-a ilişkisi yoktur. Araba bir motor değildir,
//// ancak araba bir motor içerir. Bu nedenle, araba sınıfı motor sınıfını içerir ve bu da composition olarak adlandırılır.   