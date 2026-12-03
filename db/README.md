# db

ER diyagramı, örnek veri ve veritabanı ile ilgili belgeler.

- **Sahibi:** Egemen Küçük

## Geliştirme Örnek Verisi

`LabTakip.Api` Development ortamında başlatıldığında [GelistirmeVeriTohumlayici.cs](../server/LabTakip.Api/Services/GelistirmeVeriTohumlayici.cs) veritabanı boşsa örnek verileri otomatik olarak ekler:

- **1 laboratuvar:** Elektronik Lab 1 (B Blok Kat 2)
- **20 ekipman:** 16 `Kullanilabilir`, 2 `Arizali`, 1 `Bakimda`, 1 `KullanimDisi`
- **8 kullanıcı:** Tüm rollerden hesaplar (`SistemYoneticisi`, `LabSorumlusu`, 2 `TeknikServis`, `Akademisyen`, 3 `Ogrenci`)
- **15 rezervasyon:** Bugüne göre UTC tarihli geçmiş (`IadeEdildi`, `IptalEdildi`), bugün (bitişik `10-11` / `11-12` dahil `TeslimAlindi`, `IadeEdildi`, `Aktif`) ve gelecek (`Aktif`, `IptalEdildi`)
- **3 arıza kaydı:** `Kritik`/`Acik`, `Orta`/`Inceleniyor`, `Dusuk`/`Cozuldu`
- **2 bakım kaydı:** 1 arızaya bağlı (`ArizaKaydiId` dolu), 1 rutin bakım

### Test Hesapları

Tüm test hesaplarının parolası ortaktır: **`LabTakip123!`**

| Rol | Ad Soyad | Okul No | E-posta | Parola |
|-----|----------|---------|---------|--------|
| `SistemYoneticisi` | Sistem Yoneticisi | — | `admin@labtakip.local` | `LabTakip123!` |
| `LabSorumlusu` | Lab Sorumlusu | — | `sorumlu@labtakip.local` | `LabTakip123!` |
| `TeknikServis` | Teknik Servis 1 | — | `teknik1@labtakip.local` | `LabTakip123!` |
| `TeknikServis` | Teknik Servis 2 | — | `teknik2@labtakip.local` | `LabTakip123!` |
| `Akademisyen` | Ornek Akademisyen | — | `akademisyen@labtakip.local` | `LabTakip123!` |
| `Ogrenci` | Ornek Ogrenci 1 | `20230001` | `ogrenci1@labtakip.local` | `LabTakip123!` |
| `Ogrenci` | Ornek Ogrenci 2 | `20230002` | `ogrenci2@labtakip.local` | `LabTakip123!` |
| `Ogrenci` | Ornek Ogrenci 3 | `20230003` | `ogrenci3@labtakip.local` | `LabTakip123!` |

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
