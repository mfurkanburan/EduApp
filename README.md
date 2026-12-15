<p align="center">
   <img width="100%" alt="EduApp Kapak Görseli" src="https://github.com/user-attachments/assets/9652a4e6-d467-46fa-a0c2-af12c5449e8f" />
</p>

# 🎓 EduApp

EduApp, üniversite ortamında öğretim elemanlarının ders içeriklerini, videolarını ve materyallerini düzenli bir yapıda sunabileceği; öğrencilerin ise ilerlemelerini etkileşimli biçimde takip edebileceği bir **ASP.NET Core MVC** eğitim platformudur.

---

## 📌 Proje Amacı

- C# ve nesne yönelimli programlama temellerini gerçek bir web mimarisinde uygulamak
- ASP.NET Core MVC, Entity Framework Core ve ASP.NET Core Identity yapılarını temiz ve sürdürülebilir bir servis mimarisiyle geliştirmek
- Git / GitHub üzerinden düzenli sürüm kontrolü ve yazılım geliştirme pratikleri kazanmak

---

## 🚀 Özellikler

### 👥 3 Kademeli Rol Mimarisi
- **Öğrenci:** Kurs arama ve filtreleme, kurslara kayıt olma, ders içeriklerini, videolarını ve materyallerini görüntüleme, ders tamamlama, ilerleme yüzdesi takibi ve otomatik rozet kazanımı.
- **Eğitmen:** Eğitmen panelinden kendi kurslarını oluşturma/yönetme, kapak görseli ve gereksinimler tanımlama, sıralı bölüm ve içerik (**Ders**, **Materyal**, **Video**) ekleme, Quill.js zengin metin editörü ile ders hazırlama, YouTube videosu ekleme ve ders materyali yükleme.
- **Yönetici:** Yönetici panelinden platform istatistiklerini ve açılan tüm kursları denetleme/yönetme, kategori sistemini yönetme.

### 📚 Kurs, Müfredat ve İçerik Yönetimi
- Başlık, zorluk seviyesi (`Başlangıç`, `Orta`, `İleri`), kapak görseli, açıklama ve gereksinimler listesi ile detaylı kurs tanımlama
- Sıralı bölüm (`CourseSection`) ve üç farklı türde (**Ders**, **Materyal**, **Video**) içerik yönetimi
- **Quill.js** zengin metin editörü, **Tailwind Typography** ile okunaklı içerik gösterimi ve **HtmlSanitizer** ile sunucu tarafı XSS koruması
- YouTube bağlantıları için sayfa içi gömülü video oynatıcı desteği
- PDF, DOC, DOCX, PPT, PPTX ve ZIP ders materyali yükleme, yetki kontrollü erişim ve silindiğinde otomatik dosya temizliği
- Kurs adı, kategori ve eğitmen adına göre Türkçe uyumlu büyük-küçük harf duyarsız arama, kategori/seviye filtreleme ve filtre korumalı sayfalama

### 👤 Profil ve Rozet Sistemi
- Profil fotoğrafı yükleme, ad-soyad düzenleme ve parola güncelleme
- Kayıtlı kurslar, tamamlanan kurs/ders sayıları ve genel tamamlanma oranı istatistikleri
- Tamamlanan ders ve kurslara göre otomatik profil rozetleri (`İlk Ders`, `10 Ders`, `İlk Kurs`, `5 Kurs`)

---

## ⚒️ Kullanılan Teknolojiler

| Katman | Teknoloji |
| :--- | :--- |
| **Back-end** | C#, ASP.NET Core MVC (.NET 10) |
| **Veritabanı** | SQLite |
| **Front-end** | Tailwind CSS, Preline UI |
| **Editör & Güvenlik** | Quill.js, HtmlSanitizer |
| **Sürüm Kontrolü** | Git & GitHub |

---

## 🤖 Yapay Zekâ Desteği Alınan Alanlar

Projenin geliştirme sürecinde öğrenme ve kod kalitesini artırma amacıyla aşağıdaki spesifik konularda yapay zekâ araçlarından destek alınmış; tüm kodlar incelenerek projeye kontrollü şekilde entegre edilmiştir:

- **Zengin Metin Editörü Entegrasyonu:** Ders içeriklerinde kullanılan Quill.js editörünün yapılandırılması, form gönderimi ve `HtmlSanitizer` ile XSS güvenliğinin sağlanması.
- **Veritabanı Bağlantıları ve İlişkiler:** Entity Framework Core üzerinde tablo ilişkilerinin (Fluent API), unique index'lerin ve silme davranışlarının yapılandırılması.
- **JavaScript Gerektiren Alanlar:** Dosya boyutu ön kontrolleri, Quill.js başlatma/doğrulama betikleri ve istemci tarafı etkileşimler.
- **Değişken İsimlendirme (VS Code Otomatik Tamamlama):** Kod yazımı sırasında tutarlı ve okunabilir isimlendirme sağlamak amacıyla başlangıç ifadeleri verilerek VS Code'un otomatik tamamlama özelliğinden faydalanılması.
- **Kod Sadeleştirme (Refactoring):** Tekrar eden kodların ortak servis/yardımcılarda toplanması ve mimarinin daha okunabilir hale getirilmesi.

---

## ⚙️ Kurulum ve Çalıştırma

1. Depoyu klonlayın ve proje dizinine geçin:
   ```bash
   git clone https://github.com/mfurkanburan/eduapp.git
   cd eduapp/EduApp.Web
   ```

2. Yönetici (Admin) hesabı için User Secrets bilgilerini tanımlayın:
   ```bash
   dotnet user-secrets set "Admin:Email" "eduapp@teknomosfer.com"
   dotnet user-secrets set "Admin:Password" "Admin1453"
   dotnet user-secrets set "Admin:FirstName" "EduApp"
   dotnet user-secrets set "Admin:LastName" "Yönetici"
   ```

3. NuGet paketlerini geri yükleyin ve veritabanını oluşturun:
   ```bash
   dotnet restore
   dotnet ef database update
   ```

4. Front-end bağımlılıklarını kurup Tailwind CSS'i derleyin:
   ```bash
   npm install
   npm run css:build
   ```

5. Uygulamayı başlatın:
   ```bash
   dotnet run
   ```

---

## 🧪 Hazır Test Verileri (Seed Data)

| Rol | Ad Soyad | E-posta | Parola |
| :--- | :--- | :--- | :--- |
| **Yönetici** *(User Secrets)* | EduApp Yönetici | `eduapp@teknomosfer.com` | `Admin1453` |
| **Eğitmen** | Muhammed Furkan Buran | `egitmen@teknomosfer.com` | `Egitmen1453` |
| **Öğrenci** | Burak Tuğra | `ogrenci@teknomosfer.com` | `Ogrenci1453` |
