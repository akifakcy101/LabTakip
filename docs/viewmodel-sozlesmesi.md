# ViewModel Sözleşmesi (Masaüstü)

> **Durum: KESİN (sürüm 1, 3 Aralık 2026).** Akif ve Yavuz Selim onayladı.
> Bir isim değişecekse önce bu dosya güncellenir ve diğer tarafa haber verilir, sonra kod değişir.
> Kesinleşince ekranlar (Akif) ve ViewModel'ler (Yavuz Selim) bu isimlere göre yazılır.
> Bir isim değişecekse önce bu dosya güncellenir, sonra kod.

## Genel kurallar

- **Kütüphane:** CommunityToolkit.Mvvm. Özellikler `[ObservableProperty]`, komutlar `[RelayCommand]` ile yazılır.
- **Komut adları** toolkit'in ürettiği adlardır: `Ara()` → `AraCommand`, `KaydetAsync()` → `KaydetCommand`.
- **Eşleşme:** `XxxViewModel` ↔ `XxxView` (sayfa, `UserControl`). Formlar da `UserControl`'dır (panel).
- **Listeler** `ObservableCollection<T>` türündedir.
- **Kodda Türkçe karakter yok.** Kullanıcıya görünen metinlerde var.
- **Enum'lar** veri modelindeki isimlerle birebir aynıdır (`EkipmanDurum.Arizali`). Ekranda "Arızalı" gibi gösterilmesi Akif'in converter'ının işidir.
- **Bir komut o an çalışamıyorsa** (ör. seçili satır yok) ViewModel bunu `CanExecute` ile bildirir; düğme kendiliğinden pasif olur. Ekranda ayrıca `IsEnabled` bağlanmaz.
- **Sayfa açılınca** verisini ViewModel kendisi yükler. Ekranda `Loaded` olayı kullanılmaz.
- **Herhangi bir istekte 401 gelirse** (token süresi doldu) oturum kapanır ve giriş ekranına dönülür (`MainViewModel.OturumAcik` = `false`).
- Sunucuyla konuşan tek kapı `IApiIstemcisi` arayüzüdür. Gerçeği `ApiIstemcisi`, sahte veri döndüreni `SahteApiIstemcisi`; aralarındaki geçiş `App.xaml.cs`'de tek satırdır.

### Her sayfa ViewModel'inde bulunanlar

Ortak bir taban sınıftan (`SayfaViewModel`) gelebilir.

| Özellik | Tür | Açıklama |
|---|---|---|
| `Mesgul` | `bool` | İstek sürerken `true`. Ekranda yükleniyor göstergesi çıkar, düğmeler pasifleşir. |
| `HataMesaji` | `string?` | Kullanıcıya gösterilecek Türkçe hata. Boşsa hata kutusu gizlenir. |
| `BilgiMesaji` | `string?` | Başarı mesajı ("Ekipman kaydedildi"). Boşsa gizlenir. |

| Komut | Açıklama |
|---|---|
| `YenileCommand` | Sayfanın verisini yeniden yükler. |

### Tek pencere düzeni (karar)

Uygulamada **tek pencere** vardır: `MainWindow`. Giriş ekranı da formlar da bu pencerenin içinde gösterilir; ayrı pencere açılmaz.

- **Giriş:** Oturum açık değilken `MainWindow` tamamen `GirisView`'i gösterir, menü görünmez (bkz. bölüm 2).
- **Formlar (ekle / düzenle / planla):** Sayfanın içinde, sağdan açılan bir panelde gösterilir. Panel açıkken arkadaki liste soluklaşır.
  - Sayfa ViewModel'inde formun ViewModel'ini tutan bir özellik vardır (ör. `EkipmanListesiViewModel.Form`). **`null` ise panel kapalı, dolu ise açık.**
  - `YeniEkleCommand` / `DuzenleCommand` bu özelliğe yeni bir form ViewModel'i koyar.
  - Form ViewModel'inde `KaydetCommand` ve `IptalCommand` bulunur. Kayıt başarılı olunca ya da iptal edilince sayfa ViewModel'i özelliği `null` yapar ve gerekiyorsa listeyi yeniler. (Formun sayfaya nasıl haber vereceği Yavuz Selim'in kararıdır: olay, geri çağırma, vb.)
  - Akif, paneli `ContentControl` + `DataTemplate` ile form ViewModel'inin türüne göre gösterir.
- Form ViewModel'leri `ObservableValidator`'dan türer. Zorunlu alan hataları `INotifyDataErrorInfo` ile gelir; Akif bunları alanın altında kırmızı yazıyla gösterir.
- **Tüm form ViewModel'lerinde ve `EkipmanGecmisiViewModel`'de de `Mesgul` ve `HataMesaji` bulunur** (ortak `FormViewModel` taban sınıfı). Kaydet'e basıldığında doğrulama hatası varsa `HataMesaji` = "Lütfen zorunlu alanları geçerli şekilde doldurun."

### Onay soruları ve dosya seçme (karar)

ViewModel içinde `MessageBox`, `OpenFileDialog` gibi WPF sınıfları kullanılmaz. Bunlar `Services/` içindeki bir arayüzün arkasındadır (Yavuz Selim):

```csharp
public interface IDiyalogServisi
{
    Task<bool> OnaySorAsync(string baslik, string mesaj);   // "Evet" -> true
    string? DosyaSec(string filtre);                       // iptal -> null
    string? KayitYeriSec(string varsayilanDosyaAdi, string filtre);
}
```

- İlk sürümde `OnaySorAsync` içeride `MessageBox` kullanabilir. Zaman kalırsa Akif uygulama içi bir onay kutusu tasarlar, o zaman yalnızca bu sınıfın içi değişir.
- **Hatalar ve başarı mesajları diyalogla gösterilmez;** sayfadaki `HataMesaji` / `BilgiMesaji` özelliklerine yazılır.

### Tarih ve saat (karar)

- API tarihleri **UTC** gönderir ve **UTC** bekler (`2026-12-14T10:00:00Z`).
- **Çevirme, API cevabını ViewModel'in kullandığı sınıfa dönüştürürken yapılır** (Yavuz Selim): gelen tarih `.ToLocalTime()`, giden tarih `.ToUniversalTime()`.
- Bu dosyadaki tüm `...Satiri` sınıflarında ve formlarda tarihler **yerel saattir**. Ekran tarafı hiçbir çevirme yapmaz, yalnızca biçimlendirir (`dd.MM.yyyy HH:mm`).
- Uygulamanın dili `tr-TR` olarak ayarlıdır (Styles.xaml); DatePicker ve tarih biçimleri Türkçe görünür.

---

## 1. Giriş · `GirisViewModel` ↔ `GirisView`

| Özellik | Tür | Açıklama |
|---|---|---|
| `Eposta` | `string` | |
| `Parola` | `string` | `PasswordBox` binding desteklemediği için Akif, `PasswordChanged` olayında tek satırla bu özelliğe yazar. |
| `Mesgul`, `HataMesaji` | | "E-posta veya parola hatalı", "Sunucuya bağlanılamadı" |

| Komut | Açıklama |
|---|---|
| `GirisCommand` | `POST /api/auth/giris`. Başarılıysa `MainViewModel.OturumAcik` = `true` olur, menü ve Ekipmanlar sayfası görünür. Eposta veya Parola boşken pasif. |

Masaüstüne yalnızca `LabSorumlusu`, `TeknikServis` ve `SistemYoneticisi` girebilir. Diğer roller için `HataMesaji` = "Bu uygulamayı kullanma yetkiniz yok."

## 2. Ana pencere · `MainViewModel` ↔ `MainWindow`

| Özellik | Tür | Açıklama |
|---|---|---|
| `OturumAcik` | `bool` | `false` iken pencere yalnızca giriş ekranını gösterir. |
| `Giris` | `GirisViewModel` | Giriş ekranının ViewModel'i. |
| `AktifSayfa` | `ObservableObject?` | Sağda gösterilen sayfanın ViewModel'i. Akif, `ContentControl` + `DataTemplate` ile türüne göre doğru View'i gösterir. |
| `KullaniciAdSoyad` | `string` | Sol alt köşede gösterilir. |
| `KullaniciRolu` | `Rol` | Sol alt köşede gösterilir. |
| `KullanicilarGorunur` | `bool` | Yalnızca `SistemYoneticisi` için `true`. |

| Komut | Parametre | Açıklama |
|---|---|---|
| `SayfaAcCommand` | `string`: `Ekipmanlar`, `Rezervasyonlar`, `Arizalar`, `Bakimlar`, `Raporlar`, `Kullanicilar` | `AktifSayfa`'yı ilgili ViewModel yapar. |
| `CikisCommand` | | Token silinir, `OturumAcik` = `false` olur, giriş ekranına dönülür. |

Giriş başarılı olunca `AktifSayfa` = Ekipmanlar.

## 3. Ekipmanlar · `EkipmanListesiViewModel` ↔ `EkipmanListesiView`

| Özellik | Tür | Açıklama |
|---|---|---|
| `Ekipmanlar` | `ObservableCollection<EkipmanSatiri>` | |
| `AramaMetni` | `string` | Ad, tür veya seri no'da arar. |
| `Durumlar` | `IReadOnlyList<EkipmanDurum?>` | Durum süzgeci ComboBox'ının seçenekleri. **İlk eleman `null`** (ekranda "Tümü" yazar), sonra tüm durumlar. |
| `SeciliDurum` | `EkipmanDurum?` | `null` = tümü. Değişince liste kendiliğinden süzülür. |
| `SeciliEkipman` | `EkipmanSatiri?` | DataGrid'de seçili satır. |
| `Form` | `EkipmanFormViewModel?` | Dolu ise ekle/düzenle paneli açık. |
| `Gecmis` | `EkipmanGecmisiViewModel?` | Dolu ise geçmiş paneli açık. |
| `IceAktarmaHatalari` | `ObservableCollection<string>` | Excel'den içe aktarmada atlanan satırlar ("Satır 7: Seri no boş"). Boşsa liste gizlenir. |

**`EkipmanSatiri`:** `Id`, `LaboratuvarId`, `Ad`, `Tur`, `SeriNo`, `LaboratuvarAdi`, `Durum` (`EkipmanDurum`), `Aciklama`

| Komut | Açıklama |
|---|---|
| `AraCommand` | `GET /api/ekipmanlar?ara=&durum=` |
| `YeniEkleCommand` | `Form`'a boş bir form koyar. |
| `DuzenleCommand` | `Form`'a seçili ekipmanla dolu bir form koyar. Seçim yoksa pasif. Satıra çift tıklayınca da çalışır. |
| `GecmisGosterCommand` | `Gecmis`'i seçili ekipmanın geçmişiyle doldurur. Seçim yoksa pasif. |
| `IceAktarCommand` | `IDiyalogServisi.DosyaSec` ile Excel dosyası seçtirir ve toplu ekler (`POST /api/ekipmanlar/ice-aktar`). Sonucu `BilgiMesaji`'na ("12 ekipman eklendi, 2 satır atlandı"), atlanan satırları `IceAktarmaHatalari`'na yazar. Sütunlar: Ad, Tur, SeriNo, Laboratuvar. |

### Ekipman geçmişi paneli · `EkipmanGecmisiViewModel` ↔ `EkipmanGecmisiView`

| Özellik | Tür | Açıklama |
|---|---|---|
| `EkipmanAdi` | `string` | Panel başlığı |
| `Kayitlar` | `ObservableCollection<GecmisSatiri>` | Yeniden eskiye sıralı |

**`GecmisSatiri`:** `Tarih` (yerel saat), `Tur` (`"Ariza"` / `"Bakim"`), `Aciklama`, `Durum` (metin)

| Komut | Açıklama |
|---|---|
| `KapatCommand` | Paneli kapatır. |

`GET /api/ekipmanlar/{id}/gecmis`

## 4. Ekipman formu · `EkipmanFormViewModel` ↔ `EkipmanFormView` (panel)

| Özellik | Tür | Zorunlu |
|---|---|---|
| `Baslik` | `string` | — ("Yeni Ekipman" / "Ekipmanı Düzenle") |
| `DuzenlemeModu` | `bool` | — |
| `Ad` | `string` | ✓ |
| `Tur` | `string` | ✓ |
| `SeriNo` | `string` | ✓ |
| `Laboratuvarlar` | `IReadOnlyList<LaboratuvarSecenegi>` | — |
| `SeciliLaboratuvar` | `LaboratuvarSecenegi?` | ✓ |
| `Durumlar` | `IReadOnlyList<EkipmanDurum>` | — |
| `Durum` | `EkipmanDurum` | Yalnızca düzenlemede gösterilir |
| `Aciklama` | `string?` | |

**`LaboratuvarSecenegi`:** `Id`, `Ad`, `Konum`

| Komut | Açıklama |
|---|---|
| `KaydetCommand` | Yeni ise `POST`, değilse `PUT /api/ekipmanlar/{id}`. Doğrulama hatası varsa kaydetmez. Başarılıysa panel kapanır, liste yenilenir. |
| `IptalCommand` | Kaydetmeden paneli kapatır. |

Formda da `Mesgul` ve `HataMesaji` bulunur (ör. 409 → "Bu seri numarası zaten kayıtlı").

## 5. Arızalar · `ArizaListesiViewModel` ↔ `ArizaListesiView`

Solda liste, sağda seçili arızanın ayrıntısı.

| Özellik | Tür | Açıklama |
|---|---|---|
| `Arizalar` | `ObservableCollection<ArizaSatiri>` | |
| `DurumFiltreSecenekleri` | `IReadOnlyList<ArizaDurum?>` | Durum süzgeci. İlk eleman `null` ("Tümü"). |
| `OncelikFiltreSecenekleri` | `IReadOnlyList<ArizaOncelik?>` | Öncelik süzgeci. İlk eleman `null` ("Tümü"). |
| `DurumSecenekleri` | `IReadOnlyList<ArizaDurum>` | Ayrıntı panelinde durum değiştirmek için. |
| `OncelikSecenekleri` | `IReadOnlyList<ArizaOncelik>` | Ayrıntı panelinde öncelik değiştirmek için. |
| `DurumFiltresi` | `ArizaDurum?` | `null` = tümü. Değişince liste süzülür. |
| `OncelikFiltresi` | `ArizaOncelik?` | `null` = tümü. Değişince liste süzülür. |
| `SeciliAriza` | `ArizaSatiri?` | Ayrıntı paneli buna bağlanır. Seçim yoksa panel gizlenir. |
| `DuzenlenenDurum` | `ArizaDurum` | Ayrıntı panelindeki durum ComboBox'ı. Seçim değişince seçili arızanın değeriyle dolar. |
| `DuzenlenenOncelik` | `ArizaOncelik` | Ayrıntı panelindeki öncelik ComboBox'ı. |
| `BakimFormu` | `BakimFormViewModel?` | Dolu ise bakım planlama paneli açık. |

**`ArizaSatiri`:** `Id`, `EkipmanId`, `EkipmanAdi`, `LaboratuvarAdi`, `BildirenAdSoyad`, `Aciklama`, `Oncelik`, `Durum`, `BildirimTarihi` (yerel saat)

| Komut | Açıklama |
|---|---|
| `ArizaGuncelleCommand` | `PUT /api/arizalar/{id}` ile `DuzenlenenDurum` ve `DuzenlenenOncelik`'i kaydeder. |
| `BakimPlanlaCommand` | `BakimFormu`'na seçili arızanın ekipmanı ve arıza no'su dolu bir form koyar. Arıza `Cozuldu` ise pasif. |

## 6. Bakımlar · `BakimListesiViewModel` ↔ `BakimListesiView`

| Özellik | Tür | Açıklama |
|---|---|---|
| `Bakimlar` | `ObservableCollection<BakimSatiri>` | |
| `SeciliBakim` | `BakimSatiri?` | |
| `DurumSecenekleri` | `IReadOnlyList<BakimDurum>` | |
| `DuzenlenenDurum` | `BakimDurum` | Seçili bakımın durumunu değiştirmek için. |
| `Form` | `BakimFormViewModel?` | Dolu ise bakım planlama paneli açık. |

**`BakimSatiri`:** `Id`, `EkipmanId`, `EkipmanAdi`, `EkipmanDurum`, `ArizaKaydiId` (`int?`), `YapanAdSoyad`, `PlanlananTarih` (yerel saat), `Durum`, `Not`

| Komut | Açıklama |
|---|---|
| `YeniBakimCommand` | `Form`'a boş bir bakım formu koyar. |
| `BakimGuncelleCommand` | `PUT /api/bakimlar/{id}` ile `DuzenlenenDurum`'u kaydeder. |
| `KullanimaAcCommand` | `POST /api/ekipmanlar/{id}/kullanima-ac`. **Yalnızca seçili bakımın ekipmanı `Arizali` veya `Bakimda` ise etkin.** |

## 7. Bakım formu · `BakimFormViewModel` ↔ `BakimFormView` (panel)

Hem Arızalar hem Bakımlar sayfasında aynı form kullanılır.

| Özellik | Tür | Zorunlu |
|---|---|---|
| `Ekipmanlar` | `IReadOnlyList<EkipmanSatiri>` | — |
| `SeciliEkipman` | `EkipmanSatiri?` | ✓ (arızadan açıldıysa dolu gelir) |
| `IlgiliArizaId` | `int?` | — (arızadan açıldıysa dolu, ekranda yalnızca gösterilir) |
| `Teknisyenler` | `IReadOnlyList<KullaniciSecenegi>` | — |
| `SeciliTeknisyen` | `KullaniciSecenegi?` | ✓ |
| `PlanlananTarih` | `DateTime?` | ✓ (bugünden önce olamaz) |
| `Not` | `string?` | |

**`KullaniciSecenegi`:** `Id`, `AdSoyad`

| Komut | Açıklama |
|---|---|
| `KaydetCommand` | `POST /api/bakimlar`. Başarılıysa panel kapanır. |
| `IptalCommand` | Kaydetmeden paneli kapatır. |

## 8. Rezervasyonlar · `RezervasyonTakvimiViewModel` ↔ `RezervasyonTakvimiView`

Günlük görünüm. Rezervasyonlar ekipmana göre gruplanarak gösterilir (gruplama XAML'de, `CollectionViewSource` ile).

| Özellik | Tür | Açıklama |
|---|---|---|
| `SeciliGun` | `DateTime` | Değişince liste yeniden yüklenir. |
| `Rezervasyonlar` | `ObservableCollection<RezervasyonSatiri>` | |
| `SeciliRezervasyon` | `RezervasyonSatiri?` | |

**`RezervasyonSatiri`:** `Id`, `EkipmanId`, `EkipmanAdi`, `LaboratuvarAdi`, `KullaniciAdSoyad`, `Baslangic`, `Bitis` (yerel saat), `Durum`

| Komut | Açıklama |
|---|---|
| `OncekiGunCommand` / `SonrakiGunCommand` / `BugunCommand` | `SeciliGun`'ü değiştirir. |
| `IptalEtCommand` | `IDiyalogServisi.OnaySorAsync` ile onay alır, sonra seçili rezervasyonu iptal eder (`POST /api/rezervasyonlar/{id}/iptal`). Yalnızca `Aktif` olanlarda etkin. |

## 9. Kullanıcılar · `KullaniciYonetimiViewModel` ↔ `KullaniciYonetimiView`

Yalnızca `SistemYoneticisi` görür.

| Özellik | Tür | Açıklama |
|---|---|---|
| `Kullanicilar` | `ObservableCollection<KullaniciSatiri>` | |
| `AramaMetni` | `string` | Ad, e-posta veya okul no'da arar. Yazdıkça liste kendiliğinden süzülür. |
| `SeciliKullanici` | `KullaniciSatiri?` | |
| `Roller` | `IReadOnlyList<Rol>` | |
| `DuzenlenenRol` | `Rol` | Seçili kullanıcının rolünü değiştirmek için. |
| `DuzenlenenAktif` | `bool` | Seçili kullanıcının aktifliğini değiştirmek için. |
| `Form` | `KullaniciFormViewModel?` | Dolu ise yeni kullanıcı paneli açık. |

**`KullaniciSatiri`:** `Id`, `AdSoyad`, `OkulNo`, `Eposta`, `Rol`, `Aktif`

| Komut | Açıklama |
|---|---|
| `YeniEkleCommand` | `Form`'a boş bir kullanıcı formu koyar. |
| `AraCommand` | Aramayı elle tetikler (isteğe bağlı düğme). |
| `DegisiklikleriKaydetCommand` | `PUT /api/kullanicilar/{id}` |

## 10. Kullanıcı formu · `KullaniciFormViewModel` ↔ `KullaniciFormView` (panel)

| Özellik | Tür | Zorunlu |
|---|---|---|
| `AdSoyad` | `string` | ✓ |
| `OkulNo` | `string?` | Yalnızca `Ogrenci` için ✓ |
| `Eposta` | `string` | ✓ (geçerli e-posta) |
| `GeciciParola` | `string` | ✓ (en az 8 karakter) |
| `Roller` | `IReadOnlyList<Rol>` | — |
| `Rol` | `Rol` | ✓ |

| Komut | Açıklama |
|---|---|
| `KaydetCommand` | `POST /api/kullanicilar`. Başarılıysa panel kapanır, liste yenilenir. |
| `IptalCommand` | Kaydetmeden paneli kapatır. |

## 11. Raporlar · `RaporViewModel` ↔ `RaporView`

| Özellik | Tür | Açıklama |
|---|---|---|
| `Baslangic` | `DateTime` | Varsayılan: 30 gün önce |
| `Bitis` | `DateTime` | Varsayılan: bugün |
| `Satirlar` | `ObservableCollection<RaporSatiri>` | |
| `ToplamRezervasyon` | `int` | Özet kutusu |
| `ToplamAriza` | `int` | Özet kutusu |

**`RaporSatiri`:** `EkipmanAdi`, `LaboratuvarAdi`, `RezervasyonSayisi`, `ToplamKullanimSaati`, `ArizaSayisi`
*(API'nin rapor cevabına göre Emre ile kesinleşecek.)*

| Komut | Açıklama |
|---|---|
| `RaporOlusturCommand` | `GET /api/raporlar/kullanim?baslangic=&bitis=` |
| `ExceleAktarCommand` | `IDiyalogServisi.KayitYeriSec` ile kayıt yeri sorar, `Satirlar`'ı .xlsx olarak kaydeder. `Satirlar` boşsa pasif. |

---

## Verilen kararlar

| Konu | Karar |
|---|---|
| Formlar | Ayrı pencere değil, sayfanın içinde sağdan açılan panel. Giriş ekranı da ana pencerenin içinde. |
| Onay ve dosya diyalogları | `IDiyalogServisi` arayüzü; ViewModel'de WPF diyalog sınıfı yok. Hatalar diyalogla değil `HataMesaji` ile gösterilir. |
| Tarihler | API ↔ UTC. ViewModel'deki tüm tarihler yerel saat; çevirme API cevabı dönüştürülürken yapılır. |
| Sayfa ilk açılışı | Giriş başarılı → Ekipmanlar. |
| Süzgeçlerde "Tümü" | Süzgeç listelerinin ilk elemanı `null`; ekranda converter "Tümü" yazar. Düzenleme ComboBox'ları ayrı, `null` içermeyen listeler kullanır. |
