# Mobil Sözleşme (Android – Java)

> **Durum: TASLAK.** Emre hazırladı; Mehmet Can'ın onayını bekliyor.
> Kesinleşince ekranlar / XML düzenleri / Adapter'lar (Emre) ve ViewModel / Retrofit / FCM katmanı (Mehmet Can) bu isimlere göre yazılır.
> Bir isim değişecekse önce bu dosya güncellenir, sonra kod.

## Genel Kurallar

- **Dil ve Mimari:** Java, AndroidX (`AppCompat`, `Fragment`, `RecyclerView`), Material Components, `ViewModel` + `LiveData`, `Retrofit` + `Gson`.
- **Kodda Türkçe karakter yok.** Kullanıcıya görünen metinlerde (`strings.xml` / hata mesajları) Türkçe karakter kullanılır.
- **Emülatör API adresi:** Geliştirmede `http://10.0.2.2:<port>/` kullanılır (`network_security_config` veya geliştirme `usesCleartextTraffic="true"`).
- **Tarih / Saat:** API'ye tüm tarihler ISO-8601 UTC (`yyyy-MM-dd'T'HH:mm:ss'Z'`) gider; ekranda cihazın yerel saatine çevrilerek (`HH:mm`, `dd.MM.yyyy`) gösterilir.
- **Enum değerleri** sunucu DTO'larıyla birebir aynıdır (string):
  - `EkipmanDurum`: `Kullanilabilir`, `Arizali`, `Bakimda`, `KullanimDisi`
  - `RezervasyonDurum`: `Aktif`, `TeslimAlindi`, `IadeEdildi`, `IptalEdildi`
  - `ArizaOncelik`: `Dusuk`, `Orta`, `Kritik`
- **Ekran – ViewModel ilişkisi:** UI katmanı doğrudan Retrofit veya `SharedPreferences` çağırmaz; yalnızca `ViewModel` metotlarını çağırır ve `LiveData` gözlemler.

### Her ViewModel'de Bulunan Ortak State Alanları

| `LiveData` Alanı | Tür | Açıklama |
|---|---|---|
| `yukleniyor` | `LiveData<Boolean>` | İstek sürerken `true` (ProgressBar gösterilir, butonlar pasifleşir). |
| `hataMesaji` | `LiveData<String>` | Kullanıcıya gösterilecek Türkçe hata (`null`/boş ise gösterilmez). |
| `basariMesaji` | `LiveData<String>` | Başarı bildirimi ("Rezervasyon oluşturuldu" vb.). |

---

## 1. Giriş Ekranı (`GirisActivity` ↔ `GirisViewModel`)

- **Endpoint:** `POST /api/auth/giris` (`eposta`, `parola` → `token`, `kullanici`)
- **Ek işlem:** Giriş başarılıysa ve cihazda FCM token varsa `POST /api/cihaz-token` çağrılır.
- **UI Bileşenleri:** `etEposta`, `etParola`, `btnGirisYap`, `progressYukleniyor`, `tvHata`.

| Üye | Tür | Açıklama |
|---|---|---|
| `girisBasarili` | `LiveData<Boolean>` | `true` olunca `AnaActivity` açılır ve `GirisActivity` kapatılır. |
| `oturumAcikMi()` | `boolean` | Kayıtlı geçerli JWT varsa giriş ekranı atlanır. |
| `girisYap(String eposta, String parola)` | `void` | Boş alan kontrolü yapıp API'ye istek atar. |

---

## 2. Ana Çerçeve (`AnaActivity`)

- `BottomNavigationView` ile 4 ana sekme barındırır:
  1. `nav_ekipmanlar` → `EkipmanListesiFragment`
  2. `nav_rezervasyonlar` → `RezervasyonlarimFragment`
  3. `nav_ariza_bildir` → `ArizaBildirFragment`
  4. `nav_bildirimler` → `BildirimlerFragment`
- Üst araç çubuğunda (`MaterialToolbar`) çıkış (`menu_cikis`) bulunur; tıklandığında token silinip `GirisActivity`'ye dönülür.

---

## 3. Ekipman Listesi (`EkipmanListesiFragment` ↔ `EkipmanListesiViewModel`)

- **Endpoint:** `GET /api/ekipmanlar?ara=...&durum=...`
- **UI Bileşenleri:** `etAra` (arama), `chipGrupDurum` (Tümü / Kullanılabilir / Arızalı / Bakımda), `swipeYenile`, `rvEkipmanlar` (`EkipmanAdapter`), `tvBosListe`.
- Liste satırında gösterilen alanlar (`EkipmanModel`): `id`, `ad`, `tur`, `seriNo`, `laboratuvarAd`, `durum`.
- Satıra tıklanınca `EkipmanDetayActivity` açılır (`EXTRA_EKIPMAN_ID` ile).

| Üye | Tür | Açıklama |
|---|---|---|
| `ekipmanlar` | `LiveData<List<EkipmanModel>>` | Filtrelenmiş ekipman listesi. |
| `ekipmanlariYukle(String ara, String durum)` | `void` | `durum` `null` ise tüm durumlar gelir. |

---

## 4. Ekipman Detay ve Rezervasyon (`EkipmanDetayActivity` ↔ `EkipmanDetayViewModel`)

- **Endpoint'ler:**
  - `GET /api/ekipmanlar/{id}`
  - `GET /api/ekipmanlar/{id}/rezervasyonlar?gun=YYYY-MM-DD` (dolu saat aralıkları: `baslangic`, `bitis`)
  - `POST /api/rezervasyonlar` (`ekipmanId`, `baslangic`, `bitis`) → çakışmada sunucudan `409 Conflict` döner; `hataMesaji` kullanıcıya gösterilir.
- **UI Bileşenleri:** Ekipman özet kartı (`ad`, `tur`, `seriNo`, `laboratuvarAd`, `durum`), tarih seçici (`btnTarihSec`), o güne ait dolu saatler listesi (`rvDoluSaatler`), başlangıç/bitiş saat seçicileri (`btnBaslangicSaat`, `btnBitisSaat`), `btnRezervasyonYap`.
- Ekipman `Kullanilabilir` değilse `btnRezervasyonYap` pasif olur ve bilgi notu gösterilir.

| Üye | Tür | Açıklama |
|---|---|---|
| `ekipman` | `LiveData<EkipmanModel>` | Seçili ekipman bilgisi. |
| `doluSaatler` | `LiveData<List<DoluSaatModel>>` | Seçili güne ait dolu aralıklar. |
| `rezervasyonOlusturuldu` | `LiveData<Boolean>` | `true` olunca başarı mesajı gösterilip dolu saatler yenilenir. |
| `detayYukle(int ekipmanId)` | `void` | Ekipman bilgisini çeker. |
| `doluSaatlariYukle(int ekipmanId, String gunIso)` | `void` | Seçili günün dolu saatlerini çeker. |
| `rezervasyonYap(int ekipmanId, String baslangicUtc, String bitisUtc)` | `void` | Yeni rezervasyon isteği gönderir. |

---

## 5. Rezervasyonlarım (`RezervasyonlarimFragment` ↔ `RezervasyonlarimViewModel`)

- **Endpoint'ler:**
  - `GET /api/rezervasyonlar/benim`
  - `POST /api/rezervasyonlar/{id}/teslim-al`
  - `POST /api/rezervasyonlar/{id}/iade`
  - `POST /api/rezervasyonlar/{id}/iptal`
- **UI Bileşenleri:** `swipeYenile`, `rvRezervasyonlar` (`RezervasyonAdapter`), `tvBosListe`.
- **Satır buton kuralları (`RezervasyonModel`):**
  - `durum == "Aktif"` → `btnTeslimAl` ve `btnIptal` görünür.
  - `durum == "TeslimAlindi"` → `btnIadeEt` görünür.
  - `IadeEdildi` / `IptalEdildi` → işlem butonları gizlenir.

| Üye | Tür | Açıklama |
|---|---|---|
| `rezervasyonlar` | `LiveData<List<RezervasyonModel>>` | Öğrencinin tüm rezervasyonları. |
| `yukle()` | `void` | Listeyi getirir. |
| `teslimAl(int id)` | `void` | Teslim alma isteği atar ve listeyi yeniler. |
| `iadeEt(int id)` | `void` | İade isteği atar ve listeyi yeniler. |
| `iptalEt(int id)` | `void` | İptal isteği atar ve listeyi yeniler. |

---

## 6. Arıza Bildir (`ArizaBildirFragment` ↔ `ArizaBildirViewModel`)

- **Endpoint'ler:**
  - `GET /api/ekipmanlar` (ekipman seçimi dropdown/spinner için)
  - `POST /api/arizalar` (`ekipmanId`, `aciklama`, `oncelik`)
- **UI Bileşenleri:** `spEkipman` (`AutoCompleteTextView` / `Spinner`), `rgOncelik` (`Dusuk`, `Orta`, `Kritik`), `etAciklama`, `btnGonder`.

| Üye | Tür | Açıklama |
|---|---|---|
| `ekipmanSecenekleri` | `LiveData<List<EkipmanModel>>` | Seçilebilir ekipman listesi. |
| `bildirimGonderildi` | `LiveData<Boolean>` | `true` olunca form temizlenir ve onay mesajı gösterilir. |
| `ekipmanlariYukle()` | `void` | Ekipman listesini doldurur. |
| `arizaBildir(int ekipmanId, String aciklama, String oncelik)` | `void` | Arıza kaydını gönderir. |

---

## 7. Bildirimler (`BildirimlerFragment` ↔ `BildirimlerViewModel`)

- **Endpoint'ler:**
  - `GET /api/bildirimler`
  - `POST /api/bildirimler/{id}/okundu`
- **UI Bileşenleri:** `swipeYenile`, `rvBildirimler` (`BildirimAdapter`), `tvBosListe`.
- Okunmamış bildirimler (`okundu == false`) görsel olarak vurgulanır; satıra tıklanınca `okunduIsaretle(id)` çağrılır.

| Üye | Tür | Açıklama |
|---|---|---|
| `bildirimler` | `LiveData<List<BildirimModel>>` | Kullanıcının bildirim listesi. |
| `yukle()` | `void` | Bildirimleri getirir. |
| `okunduIsaretle(int id)` | `void` | Bildirimi okundu işaretler ve listeyi günceller. |

---

## Mehmet Can ile Netleştirilecek Kararlar

| Konu | Öneri | Durum |
|---|---|---|
| Paket adı | `com.labtakip.mobile` | Onay bekliyor |
| `minSdk` / `targetSdk` | `26` / `35` | Onay bekliyor |
| Ekipman Detay / Arıza Bildir açılışı | `EkipmanDetay` ayrı `Activity`, diğerleri `Fragment` | Onay bekliyor |
| Model sınıfı isimleri (`EkipmanModel` vb.) | `model/` paketinde sade Java POJO'ları | Onay bekliyor |
