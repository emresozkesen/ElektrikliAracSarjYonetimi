# YİM - Elektrikli Araç Şarj İstasyonu ve Enerji Yönetim Sistemi

ASP.NET Core Razor Pages (.NET 10) ve MSSQL (30 Tablo) ile geliştirilmiş elektrikli araç şarj ağı ve enerji yönetim sistemi.

## Projeyi Kendi Bilgisayarında Çalıştırma (GitHub'dan Çektikten Sonra)

### 1. Otomatik Veritabanı Kurulumu (Önerilen)
Uygulama açılışında çalışan bir SQL Server örneği otomatik aranır:
1. `appsettings.json` içindeki `DefaultConnection` (`.\SQLEXPRESS01`)
2. `.\SQLEXPRESS`
3. `(localdb)\mssqllocaldb`
4. `.` (varsayılan MSSQLSERVER)

Bilgisayarınızda bu SQL Server örneklerinden biri çalışıyorsa projeyi Visual Studio'da **F5** ile çalıştırmanız yeterlidir; `ElektrikliAracSarjYonetimiDb` veritabanı, **30 tablo**, trigger ve başlangıç verileri **otomatik olarak** oluşturulur.

> **Önemli:** Bilgisayarınızda hiçbir SQL Server / LocalDB kurulu veya çalışır durumda değilse uygulama hata vermeden demo verileriyle açılır ancak veritabanı oluşmaz. SQL Server Services (SQL Server / SQL Server Express / Visual Studio LocalDB) çalışır durumda olmalıdır.

### 2. Manuel SSMS Kurulumu (İsteğe Bağlı)
Veritabanını SQL Server Management Studio (SSMS) üzerinden kendiniz oluşturmak isterseniz:
1. `ElektrikliAracSarjYonetimi/Database/01_CreateTables.sql` dosyasını SSMS'de açıp çalıştırın (**F5**).
2. `ElektrikliAracSarjYonetimi/Database/02_SeedData.sql` dosyasını çalıştırın.
3. Farklı bir sunucu adı kullanıyorsanız `appsettings.json` içindeki `Server=...` değerini kendi SQL Server adınızla güncelleyin.

### 3. Tüm Ekip Tek Bir Ortak Veritabanına Bağlanacaksa
Herkes kendi bilgisayarındaki lokal veritabanını kullanmak yerine **tek bir ortak MSSQL** sunucusuna bağlanacaksa:
- SQL Server Configuration Manager'da **TCP/IP** protokolünü etkinleştirin (port `1433`), Windows Güvenlik Duvarı'nda `1433` portuna izin verin veya ortak bir bulut MSSQL (Azure SQL / sunucu) kullanın.
- Ekip arkadaşlarının `appsettings.json` dosyasındaki `Server=...` kısmına o sunucunun IP/adresini ve kullanıcı adı/şifresini yazması gerekir.
