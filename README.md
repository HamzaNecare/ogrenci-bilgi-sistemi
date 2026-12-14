# Öğrenci Bilgi Sistemi

Admin, öğretmen ve öğrenci rolleri olan basit bir okul not sistemi. ASP.NET Web Forms ve SQL Server ile yazıldı.

![Admin paneli](ekran-goruntuleri/admin.png)

## Özellikler

- **Admin:** Öğrenci, öğretmen ve ders ekler, kullanıcıları arar, günceller ve siler, öğrencileri öğretmenlerle eşleştirir.
- **Öğretmen:** Kendisiyle eşleştirilen öğrencilere, verdiği dersler için 0-100 arası not girer.
- **Öğrenci:** Derslerini, öğretmenlerini ve notlarını görür.
- Her sayfa rol kontrolü yapar, giriş yapmayan kullanıcı giriş sayfasına yönlendirilir.
- Şifreler düz metin olarak değil, PBKDF2-SHA512 hash'i olarak saklanır.

| Öğretmen | Öğrenci |
| --- | --- |
| ![Öğretmen paneli](ekran-goruntuleri/ogretmen.png) | ![Öğrenci paneli](ekran-goruntuleri/ogrenci.png) |

## Gereksinimler

- Visual Studio 2022, "ASP.NET ve web geliştirme" iş yüküyle
- .NET Framework 4.8
- SQL Server Express

## Kurulum

1. Depoyu indir.
2. `veritabani/kurulum.sql` dosyasını SQL Server Management Studio'da aç ve çalıştır. Ya da proje klasöründe şu komutu kullan:

   ```powershell
   sqlcmd -S .\SQLEXPRESS -E -f 65001 -i veritabani\kurulum.sql
   ```

   Script `EOkul` veritabanını tablolar ve örnek verilerle kurar. Bu adda bir veritabanı zaten varsa hiçbir şeyi değiştirmeden durur.
3. SQL Server'ın adı `.\SQLEXPRESS` değilse `OgrenciBilgiSistemi/Web.config` içindeki bağlantı satırını değiştir.
4. `OgrenciBilgiSistemi.sln` dosyasını Visual Studio'da aç ve F5 ile çalıştır. NuGet paketi ilk derlemede kendiliğinden iner.

## Örnek hesaplar

| Rol | Kullanıcı adı | Şifre |
| --- | --- | --- |
| Admin | `admin` | `admin-123` |
| Öğretmen | `ayse.ogretmen`, `can.ogretmen` | `ogretmen-123` |
| Öğrenci | `elif.ogrenci`, `mert.ogrenci`, `zeynep.ogrenci` | `ogrenci-123` |

Kişiler hayalîdir. Bu şifreler herkese açık olduğu için gerçek kullanımdan önce değiştirilmelidir.

## Proje yapısı

| Dosya | Görevi |
| --- | --- |
| `Giris.aspx` | Giriş sayfası |
| `AdminPanel.aspx`, `KullaniciGuncelle.aspx`, `Eslestirme.aspx` | Admin sayfaları |
| `Ogretmen.aspx` | Not girişi |
| `Ogrenci.aspx` | Not görüntüleme |
| `Site.Master`, `site.css` | Ortak menü ve tasarım |
| `SifreHash.cs` | Şifre hash'leme ve doğrulama |
| `veritabani/kurulum.sql` | Veritabanı kurulumu |
