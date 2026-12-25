# BLM4581-Proje
BLM4581 Ağ Tabanlı Teknolojiler ve Uygulamaları dönem projesi: **Ankara Üniversitesi Kampüs Portalı (AÜ Hub)**

Gölbaşı Kampüsündeki öğrencilerin derslik bulma, kütüphane masası ayırma, yemekhane menüsü, ring saatleri, etkinlikler ve kayıp eşya gibi günlük ihtiyaçlarını tek bir sitede topluyoruz.

ASP.NET Core Razor Pages (.NET 10) + Entity Framework Core (Code-First) + PostgreSQL + Leaflet.

| Grup üyesi | Öğrenci no | GitHub |
|---|---|---|
| Mehmet Barış Koyuncu | 22290625 | [MilanBaross](https://github.com/MilanBaross) |
| Kerem Özcan | 23291450 | [superkerem](https://github.com/superkerem) |

**Canlı site:** https://au-hub.onrender.com (ilk açılış yaklaşık 1 dakika sürebilir)

Mobil uygulama (BLM4587) aynı veri yapısını kullanır: [superkerem/BLM4587-Proje](https://github.com/superkerem/BLM4587-Proje).

## İçindekiler

- [Ekran görüntüleri](#ekran-görüntüleri)
- [Modüller](#modüller)
- [Hızlı kurulum (Docker, tek komut)](#hızlı-kurulum-docker-tek-komut)
- [Geliştirme kurulumu (Visual Studio)](#geliştirme-kurulumu-visual-studio)
- [Yayına alma (Render)](#yayına-alma-render)
- [Demo hesapları](#demo-hesapları)
- [Mimari](#mimari)
- [Veritabanı tabloları](#veritabanı-tabloları)
- [Web API uç noktaları](#web-api-uç-noktaları)
- [Roller ve yetkiler](#roller-ve-yetkiler)
- [Güvenlik](#güvenlik)
- [Testler](#testler)
- [Veri kaynakları](#veri-kaynakları)

## Ekran görüntüleri

Görüntüler `docs/ekranlar/` klasöründedir.

| Ana sayfa | Kampüs haritası |
|---|---|
| ![Ana sayfa](docs/ekranlar/ana-sayfa.png) | ![Kampüs haritası](docs/ekranlar/harita.png) |
| **Ring seferleri** | **Kütüphane** |
| ![Ring seferleri](docs/ekranlar/ring.png) | ![Kütüphane](docs/ekranlar/kutuphane.png) |
| **Yemekhane** | **Yönetim paneli** |
| ![Yemekhane](docs/ekranlar/yemekhane.png) | ![Yönetim paneli](docs/ekranlar/yonetim.png) |
| **Telefon görünümü** | **Swagger** |
| ![Telefon görünümü](docs/ekranlar/telefon.png) | ![Swagger](docs/ekranlar/swagger.png) |

## Modüller

| Modül | Sayfa | Ne yapıyor |
|---|---|---|
| Kampüs Haritası | `/Kampus/Harita` | Binalar, derslikler, yemekhane, kantinler ve ring durakları Leaflet haritasında; tür filtresi ve arama |
| Ring Seferleri | `/Kampus/Ring` | Gölbaşı'ndan geçen EGO hatları, durak sırası, güzergâh, sıradaki otobüse kalan süre |
| Derslik Bulucu | `/Kampus/DerslikBul` | Ders ve sınav nerede, şu an boş derslikler, dersliğin haritadaki yeri |
| Kütüphane | `/Kampus/Kutuphane` | Masa seçip saat aralığıyla ayırma, anlık doluluk oranı, `/Kampus/Rezervasyonlarim` |
| Yemekhane | `/Kampus/Yemekhane` | Günlük ve haftalık menü (öğle/akşam, kalori), kantin ürünleri ve fiyatları |
| Etkinlikler | `/Kampus/Etkinlikler` | Yaklaşan ve geçmiş etkinlikler, topluluk filtresi, etkinlik yerini haritada gösterme |
| Kayıp Eşya | `/Kampus/KayipEsya` | İlan ekleme, düzenleme, teslim edildi işareti (sadece ilan sahibi ya da yönetici) |
| Duyurular | `/` ve `/DuyuruDetay` | Ana sayfada son duyurular |
| Yönetim | `/Yonetim` | Duyuru, etkinlik, ders, sınav, kütüphane masası, yemek menüsü (Excel'den yükleme), kantin ürünü ve kullanıcı rolleri |

## Hızlı kurulum (Docker, tek komut)

Bilgisayarda sadece [Docker Desktop](https://www.docker.com/products/docker-desktop/) olması yeterli; .NET ya da PostgreSQL kurmaya gerek yok.

```bash
git clone https://github.com/MilanBaross/BLM4581-Proje.git
cd BLM4581-Proje
docker compose up --build
```

İlk açılış birkaç dakika sürer. Sonra tarayıcıda **http://localhost:8080** açılır.

- PostgreSQL ve site iki ayrı konteynerde çalışır; veritabanı tabloları ve örnek veriler açılışta migration'larla kendiliğinden oluşur.
- Yönetici ve demo öğrenci hesabı da açılışta eklenir (aşağıdaki [Demo hesapları](#demo-hesapları)).
- Şifreleri ya da portu değiştirmek için `.env.example` dosyasını `.env` adıyla kopyalayıp düzenleyin.
- Durdurmak: `docker compose down`. Veritabanını da silip baştan kurmak: `docker compose down -v`.
- Swagger: http://localhost:8080/swagger (önce siteye giriş yapın).

## Geliştirme kurulumu (Visual Studio)

1. .NET 10 SDK ve PostgreSQL kurulu olmalı.
2. EF Core aracını kurun (bir kere): `dotnet tool install --global dotnet-ef`
3. PostgreSQL bağlantı bilgilerinizi **User Secrets** ile kaydedin (bir kere). Şifre depoya değil, bilgisayarınızdaki kullanıcı klasörüne kaydedilir; `appsettings.json` dosyasını düzenlemeyin.

```bash
cd KampusPortali
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=KampusPortaliDb;Username=postgres;Password=SIFRENIZ"
```

4. İlk yönetici hesabının bilgilerini de **User Secrets** ile kaydedin. Uygulama her açılışta rolleri (`Yonetici`, `Kullanici`) oluşturur ve bu hesap yoksa açıp `Yonetici` rolüne ekler:

```bash
dotnet user-secrets set "YoneticiHesabi:Email" "yonetici@ankara.edu.tr"
dotnet user-secrets set "YoneticiHesabi:Sifre" "GucluSifre123"
```

İsteğe bağlı demo öğrenci hesabı:

```bash
dotnet user-secrets set "DemoOgrenci:Email" "ogrenci@ankara.edu.tr"
dotnet user-secrets set "DemoOgrenci:Sifre" "Ogrenci123"
dotnet user-secrets set "DemoOgrenci:OgrenciNo" "22290001"
```

5. Veritabanını oluşturun ve çalıştırın:

```bash
dotnet ef database update
dotnet run
```

Geliştirme ortamında Swagger her zaman açıktır: `/swagger`.

### Ayarlar

| Ayar | Ne işe yarar | Nerede |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | PostgreSQL bağlantısı | User Secrets / docker-compose |
| `DATABASE_URL` | Bulutun verdiği `postgresql://...` adresi; varsa önce bu kullanılır | Render |
| `YoneticiHesabi:Email`, `YoneticiHesabi:Sifre` | İlk yönetici hesabı | User Secrets / `.env` / Render |
| `DemoOgrenci:Email`, `:Sifre`, `:OgrenciNo` | Demo öğrenci hesabı (isteğe bağlı) | User Secrets / `.env` / Render |
| `VeritabaniniGuncelle` | `true` ise açılışta migration'lar uygulanır | Dockerfile |
| `SwaggerAcik` | `true` ise yayındaki sitede de Swagger açılır | docker-compose / Render |

Docker'da ve bulutta ayar adlarındaki `:` yerine `__` yazılır (ör. `YoneticiHesabi__Email`).

## Yayına alma (Render)

Depoda Render için hazır ayar dosyası var: [`render.yaml`](render.yaml). Site Docker imajıyla, veritabanı Render'ın PostgreSQL hizmetiyle çalışır.

1. [render.com](https://render.com) üzerinde GitHub hesabıyla oturum açın.
2. **New > Blueprint** seçin, `BLM4581-Proje` deposunu bağlayın.
3. Render `render.yaml` dosyasını okuyup iki şey oluşturur: `au-hub` web sitesi ve `au-hub-veritabani` PostgreSQL veritabanı.
4. Kurulum ekranında yönetici ve demo öğrenci hesap bilgilerini girin (`YoneticiHesabi__Email`, `YoneticiHesabi__Sifre`, `DemoOgrenci__...`).
5. **Apply** deyin. İlk derleme 5-10 dakika sürer; site `https://au-hub-xxxx.onrender.com` gibi bir adreste açılır.

Notlar:
- Ücretsiz planda site 15 dakika kullanılmazsa uyur, ilk açılış yaklaşık 1 dakika sürebilir.
- Ücretsiz PostgreSQL veritabanının süresi sınırlıdır; teslim ve sunum için yeterli.
- HTTPS'i Render karşılar. Uygulama isteğin HTTPS geldiğini `X-Forwarded-Proto` başlığından anlar (`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`).
- Sunucu siteyi `/saglik` adresinden yoklar.

Canlı site: **https://au-hub.onrender.com**

## Demo hesapları

Docker ile kurulduğunda (ya da aynı değerler User Secrets'a girildiğinde) şu hesaplar hazır gelir:

| Rol | Giriş | Şifre |
|---|---|---|
| Yönetici | `yonetici@ankara.edu.tr` | `Yonetici123` |
| Öğrenci | `ogrenci@ankara.edu.tr` ya da öğrenci no `22290001` | `Ogrenci123` |

Bunlar yalnızca yerel demo içindir. Canlı sitede Render'da farklı şifreler kullanıyoruz. Yeni öğrenci hesabı `/Kayit` sayfasından da açılabilir.

## Mimari

```mermaid
flowchart LR
    Tarayici["Tarayıcı<br/>(Bootstrap + Leaflet)"] -- "HTTPS" --> Site
    Mobil["Mobil uygulama<br/>(BLM4587, Flutter)"] -. "kendi API'si" .-> MobilApi["BLM4587 Web API"]

    subgraph Site["ASP.NET Core (.NET 10) — KampusPortali"]
        direction TB
        Sayfalar["Razor Pages<br/>Pages/Kampus, Areas/Yonetim"]
        Api["Web API<br/>Controllers/ (JSON)"]
        Kimlik["ASP.NET Core Identity<br/>roller: Yonetici, Kullanici"]
        Yardimcilar["Yardimcilar/<br/>iş kuralları"]
        EF["EF Core<br/>ApplicationDbContext"]
        Sayfalar --> Yardimcilar
        Api --> Yardimcilar
        Sayfalar --> EF
        Api --> EF
        Kimlik --> EF
    end

    EF -- "Npgsql" --> Db[("PostgreSQL")]
    Tarayici -. "harita altlığı" .-> OSM["OpenStreetMap"]
```

Klasörler:

| Klasör | İçerik |
|---|---|
| `KampusPortali/Pages` | Öğrenci sayfaları (`Kampus/`), giriş, kayıt, hata sayfası |
| `KampusPortali/Areas/Yonetim` | Yönetici sayfaları (tümü `SadeceYonetici` politikasıyla korunur) |
| `KampusPortali/Controllers` | Web API (Kayıp Eşya, Ders Programı, Ring) |
| `KampusPortali/Models` | EF Core varlıkları (Code-First) |
| `KampusPortali/Data` | `ApplicationDbContext`, tohum verileri, rol/yönetici ekleme |
| `KampusPortali/Migrations` | Migration'lar |
| `KampusPortali/Dtos`, `ViewModels` | API istek/yanıt ve form modelleri |
| `KampusPortali/Yardimcilar` | Ortak kurallar: çakışma, yetki, Türkiye saati, ring süreleri, bağlantı dizesi |
| `KampusPortali/wwwroot` | CSS, `harita.js`, kampüs GeoJSON verileri |
| `KampusPortali.Tests` | xUnit testleri |

## Veritabanı tabloları

| Tablo | İçerik | İlişkiler |
|---|---|---|
| Kullanicilar (Identity) | Ad, Soyad, OgrenciNo, e-posta, şifre özeti | KullaniciRolleri, MasaRezervasyonlari, KayipEsyalar, Duyurular, KullaniciDersleri |
| Roller (Identity) | `Yonetici`, `Kullanici` | KullaniciRolleri |
| KullaniciRolleri (Identity) | Kullanıcı-rol eşleşmesi | Kullanicilar, Roller (çoka-çok ara tablo) |
| Mekanlar | Binalar, kantinler, yemekhane, ring durakları: ad, tür, enlem/boylam, bina şekli (GeoJSON) | Derslikler, Etkinlikler, KantinUrunleri, RingHattiDuraklari |
| Derslikler | Ad, blok, kat, kapasite, müsait mi | Mekanlar, Dersler, Sinavlar |
| Akademisyenler | Ad, soyad, unvan, e-posta | Dersler |
| Dersler | Kod, ders adı, lab mı, grup, gün, başlangıç/bitiş saati | Derslikler, Akademisyenler |
| KullaniciDersleri | Öğrencinin seçtiği ders kodları | Kullanicilar |
| Sinavlar | Ders kodu, tür (vize/final/bütünleme/mazeret), tarih, saat | Derslikler |
| KutuphaneMasalari | Masa no, kat, kapasite, priz var mı, aktif mi | MasaRezervasyonlari |
| MasaRezervasyonlari | Başlangıç, bitiş, iptal | Kullanicilar, KutuphaneMasalari |
| Etkinlikler | Başlık, açıklama, topluluk, tarih, konum | Mekanlar |
| Duyurular | Başlık, içerik, önemli mi, yayın tarihi | Kullanicilar (yazar) |
| KayipEsyalar | Başlık, açıklama, bulunan yer, bulunma tarihi, teslim edildi mi | Kullanicilar (bildiren) |
| YemekMenuleri | Tarih, öğün (öğle/akşam), çorba, ana yemek, yan yemek, tatlı, kalorileri, vejetaryen seçenek | - |
| KantinUrunleri | Ürün adı, kategori, fiyat, mevcut mu | Mekanlar (kantin) |
| RingHatlari | Hat adı, renk, açıklama, aktif mi | RingHattiDuraklari, RingSeferleri |
| RingHattiDuraklari | Hattın durak sırası ve dakika farkı | RingHatlari, Mekanlar (durak) |
| RingSeferleri | Kalkış saati, gün türü (hafta içi/sonu) | RingHatlari |

Modeller, iOS projesindeki ([BLM4587-Proje](https://github.com/superkerem/BLM4587-Proje)) tablolarla aynı alan adlarını kullanır.

## Web API uç noktaları

Tüm uç noktalar giriş ister (sitenin oturum çerezi). Giriş yoksa `401`, yetki yoksa `403` JSON döner. Swagger: `/swagger`.

| Yöntem | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/kayip-esyalar?bekleyenler=true` | İlanlar (isteğe bağlı: sadece teslim edilmemişler) | Giriş |
| GET | `/api/kayip-esyalar/{id}` | Tek ilan | Giriş |
| POST | `/api/kayip-esyalar` | Yeni ilan | Giriş |
| PUT | `/api/kayip-esyalar/{id}` | İlanı güncelle | İlan sahibi ya da Yönetici |
| DELETE | `/api/kayip-esyalar/{id}` | İlanı sil | İlan sahibi ya da Yönetici |
| GET | `/api/ders-programi?gun=sali&kod=BLM` | Ders programı (gün ve ders koduna göre) | Giriş |
| GET | `/api/ders-programi/derslikler` | Derslikler | Giriş |
| GET | `/api/ders-programi/derslikler/{derslikId}` | Dersliğin haftalık programı | Giriş |
| GET | `/api/ders-programi/bos-derslikler?gun=&saat=10:00` | Boş derslikler (boşsa şu an) | Giriş |
| GET | `/api/ring/hatlar` | Ring hatları ve durakları | Giriş |
| GET | `/api/ring/hatlar/{id}/seferler?gun=` | Hattın sefer saatleri | Giriş |
| GET | `/api/ring/duraklar/{id}/siradaki` | Duraktan geçecek sıradaki otobüsler | Giriş |
| GET | `/saglik` | Site ayakta mı (bulut yoklaması) | Herkes |

Hatalı istekte yanıt tek biçimdedir: `{ "mesaj": "...", "hatalar": { "alan": ["..."] } }`.

## Roller ve yetkiler

| | Ziyaretçi | Kullanıcı (öğrenci/personel) | Yönetici |
|---|---|---|---|
| Giriş, kayıt | ✓ | | |
| Ana sayfa ve duyurular | | ✓ | ✓ |
| Kampüs modülleri (`/Kampus/*`) | | ✓ | ✓ |
| Masa ayırma, kayıp eşya ilanı | | ✓ | ✓ |
| Başkasının ilanını düzenleme/silme | | | ✓ |
| Yönetim paneli (`/Yonetim/*`) | | | ✓ |
| Kullanıcı rolünü değiştirme | | | ✓ (kendi rolü hariç) |

- Kayıt olan herkes `Kullanici` rolüne eklenir; ilk yönetici ayarlardan okunarak oluşturulur.
- Giriş öğrenci no ya da e-posta ile yapılır. 5 hatalı girişte hesap 5 dakika kilitlenir.
- Formlarda **Data Annotations** ile hem sunucu (`ModelState.IsValid`) hem tarayıcı (jQuery Unobtrusive Validation) doğrulaması var.

## Güvenlik

- Şifreler ve bağlantı bilgileri depoda yok: geliştirmede User Secrets, Docker'da `.env`, Render'da ortam değişkenleri.
- Şifreler Identity ile özetlenerek (hash) saklanır.
- Yayında HTTPS zorunlu: HTTPS yönlendirmesi + HSTS; çerezler HTTPS'te `Secure`, `HttpOnly`.
- Tüm formlarda CSRF koruması (antiforgery).
- Giriş ve kayıt formu aynı IP'den dakikada en fazla 10 kez gönderilebilir (`429`).
- Giriş sonrası sadece site içi adreslere dönülür (açık yönlendirme yok).
- Güvenlik başlıkları: `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`.
- Yönetim sayfaları klasör bazında `SadeceYonetici` politikasıyla, kampüs sayfaları girişle korunur; ilan işlemlerinde sahiplik sunucuda kontrol edilir.
- NuGet paketleri bilinen güvenlik açığı olmayan sürümlerde (`dotnet list package --vulnerable`).

## Testler

```bash
dotnet test
```

`KampusPortali.Tests` (xUnit + EF Core InMemory): ders çakışması, kütüphane kuralları, kayıp eşya yetkisi, ring süreleri, hata sayfası, bağlantı dizesi çevirisi.

## Veri kaynakları

- Harita [Leaflet](https://leafletjs.com/) ile çiziliyor, altlık [OpenStreetMap](https://www.openstreetmap.org/copyright).
- Binalar Leaflet şekilleriyle 3B (eğik izdüşüm) olarak çiziliyor: her binanın çatısı yüksekliği kadar kaydırılıyor, duvarlar dörtgen olarak ekleniyor (`wwwroot/js/harita.js`).
- Bina sınırları OpenStreetMap'ten (ODbL lisansı) Overpass sorgusuyla alındı; ham dosya `KampusPortali/Data/Kaynaklar/kampus_binalari.geojson`. Adı bilinmeyen binalar `wwwroot/data/kampus_diger_binalar.geojson` dosyasından gri blok olarak çiziliyor.
- Ders programı `Data/Kaynaklar/2026-2027_Guz_Ders_Programi.xlsx` dosyasından alındı.
- Ring hatları Gölbaşı'ndan geçen EGO otobüs hatlarının durak ve sefer bilgilerinden hazırlandı.
- Yemek menüleri, kantin fiyatları ve etkinlikler örnek veridir.
