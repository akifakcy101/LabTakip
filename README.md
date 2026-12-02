# LabTakip

Laboratuvar ekipmanı rezervasyon, arıza ve bakım takip sistemi.
BMT-315 Yazılım Mühendisliği dönem projesi, Gazi Üniversitesi Bilgisayar Mühendisliği (2026-27 Güz, 2. şube).

**Ana kural:** Bir ekipmana arıza bildirilince ekipman `Arizali` olur, gelecekteki rezervasyonları `IptalEdildi` olur ve sahiplerine bildirim gider. Onarılınca yeniden `Kullanilabilir` olur.

## Mimari
| Parça | Teknoloji |
|-------|-----------|
| Sunucu | ASP.NET Core Web API (.NET 10, C#), EF Core, JWT |
| Veritabanı | PostgreSQL 18 |
| Masaüstü | WPF (.NET 10, MVVM, CommunityToolkit.Mvvm) |
| Mobil | Android (Java, MVVM, Retrofit) |
| Bildirim | Firebase Cloud Messaging + e-posta |

İki uygulama da yalnızca sunucuyla konuşur (HTTPS / JSON). Veritabanına ve dış servislere yalnızca sunucu erişir.

## Klasör yapısı
```
LabTakip/
├── LabTakip.sln                 tüm C# projelerini birlikte açar
├── server/LabTakip.Api/         Web API · Data/ klasörü: Egemen
├── shared/LabTakip.Shared/      ortak DTO sınıfları
├── desktop/LabTakip.Desktop/    WPF uygulaması · Views/ klasörü: Akif
├── mobile/                      Android projesi
├── db/                          ER diyagramı, örnek veri
└── docs/                        İsterler, TEYDEB, test raporu, ViewModel sözleşmesi
```

## Ekip
| Üye | Görev |
|-----|-------|
| Akif Akçay | Proje yöneticisi · masaüstü ekranları (WPF/XAML) · GitHub deposu |
| Egemen Küçük | Proje yöneticisi · veritabanı · test |
| Emre Sekizsu | Sunucu (Web API, iş kuralları, bildirim gönderme) · mobil ekranları |
| Yavuz Selim Kibiroğlu | Masaüstü mantığı (API istemcisi, ViewModel'ler, oturum, Excel içe aktarma) |
| Mehmet Can Yurtcu | Mobil mantığı (Android iskeleti, Retrofit, oturum, ViewModel'ler, bildirim alma) |

## Çalışma düzeni
- Çalışmaya başlamadan önce GitHub Desktop'ta mutlaka **Fetch origin / Pull origin** yapılır.
- Herkes yalnızca kendi klasöründe çalışır; başkasının klasöründe değişiklik gerekiyorsa önce sahibine haber verilir.
- Commit mesajları kısa ve ne yapıldığını anlatan Türkçe cümleler olur: `Ekipman listesi ekranı eklendi`.
- Parola, bağlantı dizesi, `.env` ve Firebase anahtar dosyası depoya **gönderilmez**.
- Kodda Türkçe karakter kullanılmaz (`Ariza`, `Kullanici`).

## Kurulum
1. Repoyu GitHub Desktop ile klonlayın (File → Clone repository).
2. `LabTakip.sln` dosyasını Visual Studio 2026 ile açın.
3. Sunucuyu çalıştıracaklar PostgreSQL 18 kurar; bağlantı bilgisi için Egemen'e danışın.
