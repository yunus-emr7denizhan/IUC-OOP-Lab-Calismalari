# İÜC Nesne Yönelimli Programlama (OOP) Lab Çalışmaları

Bu repository, Nesne Yönelimli Programlama laboratuvarı kapsamında C# ile geliştirilen haftalık projeleri ve **Akıllı Ev Yönetim Sistemi** uygulamasının aşamalı geliştirme süreçlerini içermektedir.

## Klasör Yapısı

| Klasör Adı | İçerik / Kapsam |
| :--- | :--- |
| `Hafta01_ArabaMotor` | OOP giriş ve composition (bileşim) örneği |
| `Hafta01_LabAlistirma` | İlk hafta laboratuvar alıştırmaları |
| `Hafta02_AkilliEvCihazlari` | **Akıllı Ev - 1. Hafta:** Temel `Cihaz` sınıfı, `enum` ve konsol menüsü |
| `Hafta03_AkilliEvCihazlari` | **Akıllı Ev - 2. Hafta:** `abstract class`, kalıtım (`Lamba`, `Klima`, `GuvenlikSistemi`), `IAyarlanabilir` arayüzü ve polimorfizm |
| `Hafta03_AkilliEv_BildirimSistemi` | **Akıllı Ev - 3. Hafta:** `CihazYoneticisi`, `IBildirimServisi`, Dependency Injection ve SOLID prensipleri |

---

## 3. Hafta – Bildirim Sistemi ve Mimari Sorular

### 1. `CihazYoneticisi` neden oluşturuldu?
Önceki haftalarda `Program` sınıfı hem kullanıcı menüsünü yönetiyor hem de cihaz listesini tutup arama, ekleme, açma, kapama ve ayarlama işlemlerini yapıyordu. `CihazYoneticisi` oluşturularak **iş mantığı ile kullanıcı arayüzü (menü) birbirinden ayrıldı**. Böylece `Program` sınıfı yalnızca kullanıcıdan girdi alıp ilgili yönetici metodunu çağırır hale geldi; kod daha okunabilir, düzenli ve yönetilebilir oldu.

### 2. `CihazYoneticisi` neden doğrudan `KonsolBildirimServisi`'ne bağlı değildir?
`CihazYoneticisi` doğrudan `KonsolBildirimServisi` sınıfına bağlı olsaydı, ileride bildirim yöntemi değiştirilmek istendiğinde (örneğin SMS, E-posta veya Mobil Bildirim eklendiğinde) `CihazYoneticisi` sınıfının içindeki kodları değiştirmek gerekecekti. Bunun yerine `IBildirimServisi` arayüzüne bağlanarak gevşek bağlılık (loose coupling) sağlandı; böylece bildirim yöntemi değişse bile `CihazYoneticisi` etkilenmeden çalışmaya devam eder.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
Bu yaklaşım **Constructor Injection (Dependency Injection)** olarak adlandırılır. `CihazYoneticisi` kendi içinde `new KonsolBildirimServisi()` diyerek somut bir nesne üretmek yerine, hangi bildirim servisinin kullanılacağını dışarıdan (`Program.cs`'den) alır. Bu sayede bağımlılık yönetimi dışarıya devredilir, farklı bildirim servisleriyle geçiş yapmak tek satırda mümkün olur ve sınıfın test edilebilirliği artar.

### 4. Kullanılan SOLID prensipleri nelerdir ve kullanım amaçları nedir?
* **Single Responsibility Principle (Tek Sorumluluk Prensibi - SRP):** Her sınıfın yalnızca tek bir görevi vardır. `Program` sadece menü etkileşimini, `CihazYoneticisi` cihaz operasyonlarını, `Lamba/Klima/GuvenlikSistemi` kendi durum ve ayarlarını, `KonsolBildirimServisi` ise sadece bildirim yazdırmayı üstlenir.
* **Open/Closed Principle (Açık/Kapalı Prensibi - OCP):** Sistem yeni eklentilere açık, mevcut kodun değiştirilmesine kapalıdır. Yeni bir cihaz türü (`Cihaz`'dan türeyen) veya yeni bir bildirim kanalı (`IBildirimServisi` uygulayan `SmsBildirimServisi` gibi) eklenirken mevcut sınıflarda değişiklik yapmaya gerek kalmaz.
* **Liskov Substitution Principle (Liskov Yerine Geçme Prensibi - LSP):** `Lamba`, `Klima` ve `GuvenlikSistemi` alt sınıfları, üst sınıf olan `Cihaz` yerine `List<Cihaz>` içinde sorunsuzca kullanılabilir ve polimorfik davranışları bozmaz.
* **Interface Segregation Principle (Arayüz Ayrımı Prensibi - ISP):** Sınıflar kullanmadıkları metotları uygulamaya zorlanmamıştır. Ayarlama yeteneği yalnızca `IAyarlanabilir` arayüzü ile `Lamba` ve `Klima`'ya verilmiş, yalnızca açılıp kapatılan `GuvenlikSistemi` bu arayüzün dışında bırakılmıştır.
* **Dependency Inversion Principle (Bağımlılıkların Tersine Çevrilmesi Prensibi - DIP):** Üst seviye `CihazYoneticisi` sınıfı, alt seviye somut `KonsolBildirimServisi` sınıfına değil, soyutlama olan `IBildirimServisi` arayüzüne bağımlıdır.