## UserProfileApp

Profil fotoğrafı destekli kullanıcı kayıt, görüntüleme ve düzenleme işlemlerini yapan ASP.NET Core 8.0 + Entity Framework Core + SQL Server örnek uygulaması.

### Özellikler
- Ad, e-posta, parola ve profil görseli saklama
- E-posta benzersizliği ve form doğrulama
- Şifre kriterleri için gerçek zamanlı checklist + SHA-256 hashleme
- Profil fotoğrafı yükleme, güncelleme ve silerken eski dosyayı temizleme
- Neon temalı responsive UI ile liste, detay, düzenleme ve silme ekranları

### Kurulum Adımları
1. **Gereksinimler**
   - [.NET 8 SDK](https://dotnet.microsoft.com/download)
   - SQL Server (LocalDB veya erişebildiğiniz bir SQL Server örneği)

2. **Depoyu Açın**
   ```bash
   cd D:\Proje\UserProfileApp
   ```

3. **Bağlantı dizesini düzenleyin (opsiyonel)**
   - `appsettings.Development.json` içindeki `DefaultConnection` değerini kendi SQL Server bilginize göre güncelleyin.

4. **Veritabanını oluşturun**
   ```bash
   dotnet ef database update
   ```

5. **Unit testleri (bonus) çalıştırın**
   ```bash
   cd D:\Proje
   dotnet test UserProfileApp.sln
   ```
   - Çözüm kökünde çalıştırmalısınız; aksi halde `UserProfileApp.sln` bulunamaz hatası alırsınız.
   - `UserProfileApp.Tests` projesi; parola hash fonksiyonu ve kullanıcı oluşturma senaryolarını doğrular.
   - Test kapsamı:
     - `PasswordHelperTests.HashPassword_ReturnsDeterministicHash`: aynı parola için aynı hash değerini bekler.
     - `PasswordHelperTests.HashPassword_DoesNotReturnPlainText`: hash uzunluğu ve düz metin farklılığını doğrular.
     - `UserProfilesControllerTests.Create_ReturnsValidationError_WhenPasswordTooShort`: 6 karakterden kısa parolalara ModelState hatası bekler.
     - `UserProfilesControllerTests.Create_ReturnsValidationError_WhenEmailAlreadyExists`: aynı e-postayla ikinci kayıt denemesinde hata verir.

6. **Uygulamayı çalıştırın**
   ```bash
   dotnet run
   ```
   - Tarayıcıda `https://localhost:5001` (veya terminal çıktısındaki URL) adresine gidin.

### Dosya Yüklemeleri
- Yüklenen fotoğraflar `wwwroot/uploads` altına kaydedilir.
- Yeni görsel yüklendiğinde eski dosya otomatik silinir.

