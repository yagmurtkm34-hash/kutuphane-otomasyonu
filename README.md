# Kütüphane Otomasyonu (SQL Server & C# Windows Forms)

SQL Server (T-SQL) ilişkisel veritabanı tasarımı ve C# Windows Forms arayüzünün **Stored Procedure** mimarisiyle çalıştığı Kütüphane Otomasyonu projesi.

## Proje Özellikleri
* **Tablolar:** `Uyeler`, `Kitaplar`, `OduncIslemler`
* **İndeksler:** `IX_KitapAdi`, `IX_UyeAdSoyad`
* **Tetikleyiciler (Triggers):** `trg_StokDusur` ve `trg_StokArtir` (ödünç ve iadede stoğu otomatik günceller)
* **Stored Procedure'ler:** Kitap ekleme, listeleme, güncelleme, silme, ödünç verme, iade alma ve `sp_EnCokOkuyanUye`
* **C# Windows Forms:** `SqlConnection`, `SqlCommand` (`CommandType.StoredProcedure`), `SqlDataAdapter` ve `SqlDataReader` ile veritabanı işlemleri

## Ekran Görüntüleri

### Veritabanı Diyagramı
![Veritabanı Diyagramı](screenshots/01_veritabani_diyagramı.png.png)

### Windows Forms Arayüzü
![Windows Forms Arayüzü](screenshots/02_form_arayuz.png.png)

### Ödünç / İade ve Stok Etkisi
![Ödünç ve Stok Etkisi](screenshots/03_odunc_stok_etkisi.png.png)

### C# Stored Procedure Kodu
![C# Stored Procedure Kodu](screenshots/04_csharp_sp_kodu.png.png)

### SSMS Nesne Gezgini
![SSMS Nesne Gezgini](screenshots/05_nesne_gezgini.png.png)

### Kitap Ekleme İşlemi
![Kitap Ekleme İşlemi](screenshots/06_kitap_ekleme.png.png)

### Listeleme İşlemi
![Listeleme İşlemi](screenshots/07_listele.png.png)

### En Çok Okuyan Üye Raporu
![En Çok Okuyan Üye Raporu](screenshots/09_en_cok_okuyan_uye.png.png)

## Çalıştırma Adımları
1. `sql/` klasöründeki SQL scriptlerini SSMS'te çalıştırarak veritabanı nesnelerini oluşturun.
2. `csharp/` klasöründeki C# kodlarını/projesini Visual Studio'da açıp `connectionString` değerini kontrol edin.
3. Uygulamayı `F5` ile çalıştırın.
sss
