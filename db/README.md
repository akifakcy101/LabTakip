# db

ER diyagramı, örnek veri ve veritabanı ile ilgili belgeler.

- **Sahibi:** Egemen Küçük

## Geliştirme Örnek Verisi

`LabTakip.Api` Development ortamında başlatıldığında [GelistirmeVeriTohumlayici.cs](../server/LabTakip.Api/Services/GelistirmeVeriTohumlayici.cs) veritabanı boşsa örnek verileri otomatik olarak ekler:

- **1 laboratuvar:** Elektronik Lab 1 (B Blok Kat 2)
- **20 ekipman:** 16 `Kullanilabilir`, 2 `Arizali`, 2 `Bakimda`
- **6 kullanıcı** (tüm rollerden en az 1 hesap)
- **15 rezervasyon:** Geçmiş, bugün ve gelecek tarihli (`Aktif`, `TeslimAlindi`, `IadeEdildi`, `IptalEdildi`)
- **3 arıza kaydı** ve **2 bakım kaydı**

### Test Hesapları

| Rol | Ad Soyad | Okul No | E-posta | Parola |
|-----|----------|---------|---------|--------|
| `SistemYoneticisi` | Sistem Yoneticisi | — | `admin@labtakip.local` | `Admin123!` |
| `LabSorumlusu` | Dr. Ahmet Yilmaz | — | `sorumlu@labtakip.local` | `Sorumlu123!` |
| `TeknikServis` | Mehmet Demir | — | `teknisyen@labtakip.local` | `Teknisyen123!` |
| `Akademisyen` | Prof. Dr. Ayse Kaya | — | `akademisyen@labtakip.local` | `Akademisyen123!` |
| `Ogrenci` | Zeynep Aydin | `20230001` | `ogrenci@labtakip.local` | `Ogrenci123!` |
| `Ogrenci` | Can Ozturk | `20230002` | `ogrenci2@labtakip.local` | `Ogrenci123!` |

## Veritabanını Sıfırlama Adımları

`GelistirmeVeriTohumlayici` yalnızca `Kullanicilar` tablosu boşken çalışır. Eski veriyi temizleyip yeni örnek veriyi yüklemek için:

### Yöntem 1: CLI ile (Çözüm kök dizininde)
```powershell
dotnet ef database drop -f --project server\LabTakip.Api
dotnet ef database update --project server\LabTakip.Api
dotnet run --project server\LabTakip.Api
```

### Yöntem 2: Visual Studio Package Manager Console ile
1. `Default project` olarak `server\LabTakip.Api` seçin.
2. Sırayla çalıştırın:
   ```powershell
   Drop-Database -Confirm:$false
   Update-Database
   ```
3. `LabTakip.Api` projesini `F5` ile çalıştırın; açılışta örnek veri otomatik olarak eklenecektir.
