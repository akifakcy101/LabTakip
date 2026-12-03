using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using LabTakip.Desktop.Models;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.Services;

public sealed class ApiIstemcisi : IApiIstemcisi
{
    private static readonly JsonSerializerOptions JsonSecenekleri = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _http;
    private readonly IExcelServisi _excel;

    // TODO (Emre): Sunucuya GET /api/bakimlar eklendiginde bu gecici liste kaldirilacak.
    private readonly List<BakimDto> _geciciBakimlar = new();

    // TODO (Emre): Sunucuya LabSorumlusu ve TeknikServis'in de erisebilecegi
    // GET /api/kullanicilar/teknisyenler ucu eklendiginde bu gecici liste kaldirilacak.
    private static readonly IReadOnlyList<KullaniciDto> GeciciTeknisyenler =
    [
        new KullaniciDto
        {
            Id = 3,
            AdSoyad = "Teknik Servis (Varsayılan)",
            Eposta = "teknik@labtakip.edu.tr",
            Rol = Rol.TeknikServis,
            Aktif = true
        }
    ];

    public string? Token { get; private set; }
    public KullaniciDto? AktifKullanici { get; private set; }

    public event Action<string?>? OturumSonlandi;

    public ApiIstemcisi(HttpClient http, IExcelServisi excel)
    {
        _http = http;
        _excel = excel;
    }

    public async Task<GirisCevabi> GirisYapAsync(string eposta, string parola, CancellationToken ct = default)
    {
        using var istek = new HttpRequestMessage(HttpMethod.Post, "api/auth/giris")
        {
            Content = JsonContent.Create(new GirisIstegi
            {
                Eposta = eposta.Trim(),
                Parola = parola
            }, options: JsonSecenekleri)
        };

        using var yanit = await _http.SendAsync(istek, ct);
        await HataVarsaFirlatAsync(yanit, girisIstegi: true, ct);

        var sonuc = await yanit.Content.ReadFromJsonAsync<GirisCevabi>(JsonSecenekleri, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan geçersiz giriş yanıtı alındı.");

        Token = sonuc.Token;
        AktifKullanici = sonuc.Kullanici;
        return sonuc;
    }

    public void CikisYap()
    {
        Token = null;
        AktifKullanici = null;
    }

    public async Task<IReadOnlyList<LaboratuvarDto>> LaboratuvarlariGetirAsync(CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<List<LaboratuvarDto>>(HttpMethod.Get, "api/laboratuvarlar", null, ct)
            ?? [];
    }

    public async Task<IReadOnlyList<EkipmanDto>> EkipmanlariGetirAsync(
        string? ara = null,
        EkipmanDurum? durum = null,
        CancellationToken ct = default)
    {
        var sorgular = new List<string>();
        if (!string.IsNullOrWhiteSpace(ara))
        {
            sorgular.Add($"ara={Uri.EscapeDataString(ara.Trim())}");
        }

        if (durum.HasValue)
        {
            sorgular.Add($"durum={Uri.EscapeDataString(durum.Value.ToString())}");
        }

        var adres = sorgular.Count > 0
            ? $"api/ekipmanlar?{string.Join('&', sorgular)}"
            : "api/ekipmanlar";

        return await YetkiliGonderAsync<List<EkipmanDto>>(HttpMethod.Get, adres, null, ct)
            ?? [];
    }

    public async Task<EkipmanDto> EkipmanEkleAsync(EkipmanOlusturIstegi istek, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<EkipmanDto>(HttpMethod.Post, "api/ekipmanlar", istek, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan ekipman bilgisi alınamadı.");
    }

    public async Task<EkipmanDto> EkipmanGuncelleAsync(int id, EkipmanGuncelleIstegi istek, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<EkipmanDto>(HttpMethod.Put, $"api/ekipmanlar/{id}", istek, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan güncellenen ekipman bilgisi alınamadı.");
    }

    public async Task<IReadOnlyList<GecmisKayitDto>> EkipmanGecmisiGetirAsync(int ekipmanId, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<List<GecmisKayitDto>>(HttpMethod.Get, $"api/ekipmanlar/{ekipmanId}/gecmis", null, ct)
            ?? [];
    }

    public async Task<IceAktarCevabi> EkipmanlariIceAktarAsync(
        IReadOnlyList<EkipmanOlusturIstegi> satirlar,
        CancellationToken ct = default)
    {
        OturumuDogrula();

        var csvIcerik = _excel.EkipmanCsvOlustur(satirlar);
        using var dosyaIcerik = new ByteArrayContent(csvIcerik);
        dosyaIcerik.Headers.ContentType = new MediaTypeHeaderValue("text/csv");

        using var form = new MultipartFormDataContent();
        form.Add(dosyaIcerik, "dosya", "ekipmanlar.csv");

        using var istek = new HttpRequestMessage(HttpMethod.Post, "api/ekipmanlar/ice-aktar")
        {
            Content = form
        };
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);

        using var yanit = await _http.SendAsync(istek, ct);
        await HataVarsaFirlatAsync(yanit, girisIstegi: false, ct);

        return await yanit.Content.ReadFromJsonAsync<IceAktarCevabi>(JsonSecenekleri, ct)
            ?? new IceAktarCevabi();
    }

    public async Task<EkipmanDto> EkipmaniKullanimaAcAsync(int ekipmanId, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<EkipmanDto>(HttpMethod.Post, $"api/ekipmanlar/{ekipmanId}/kullanima-ac", null, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan ekipman yanıtı alınamadı.");
    }

    public async Task<IReadOnlyList<ArizaDto>> ArizalariGetirAsync(
        ArizaDurum? durum = null,
        ArizaOncelik? oncelik = null,
        CancellationToken ct = default)
    {
        var adres = durum.HasValue
            ? $"api/arizalar?durum={Uri.EscapeDataString(durum.Value.ToString())}"
            : "api/arizalar";

        var liste = await YetkiliGonderAsync<List<ArizaDto>>(HttpMethod.Get, adres, null, ct)
            ?? [];

        // Sunucuda oncelik sorgu parametresi bulunmadigi icin istemci tarafinda suzulur.
        if (oncelik.HasValue)
        {
            liste = liste.Where(a => a.Oncelik == oncelik.Value).ToList();
        }

        return liste;
    }

    public async Task<ArizaDto> ArizaGuncelleAsync(int id, ArizaGuncelleIstegi istek, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<ArizaDto>(HttpMethod.Put, $"api/arizalar/{id}", istek, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan arıza yanıtı alınamadı.");
    }

    public async Task<IReadOnlyList<BakimDto>> BakimlariGetirAsync(CancellationToken ct = default)
    {
        // TODO (Emre): Sunucuya GET /api/bakimlar eklendiginde dogrudan sunucu listesi donulecek.
        OturumuDogrula();

        using var istek = YetkiliIstekOlustur(HttpMethod.Get, "api/bakimlar", null);
        using var yanit = await _http.SendAsync(istek, ct);

        if (yanit.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed)
        {
            return _geciciBakimlar
                .OrderByDescending(b => b.PlanlananTarih)
                .ToList();
        }

        await HataVarsaFirlatAsync(yanit, girisIstegi: false, ct);
        return await yanit.Content.ReadFromJsonAsync<List<BakimDto>>(JsonSecenekleri, ct)
            ?? [];
    }

    public async Task<BakimDto> BakimOlusturAsync(BakimOlusturIstegi istek, CancellationToken ct = default)
    {
        var olusan = await YetkiliGonderAsync<BakimDto>(HttpMethod.Post, "api/bakimlar", istek, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan bakım yanıtı alınamadı.");

        // TODO (Emre): GET /api/bakimlar gelene kadar yeni olusturulan bakim gecici listede tutulur.
        _geciciBakimlar.RemoveAll(b => b.Id == olusan.Id);
        _geciciBakimlar.Insert(0, olusan);
        return olusan;
    }

    public async Task<BakimDto> BakimGuncelleAsync(int id, BakimGuncelleIstegi istek, CancellationToken ct = default)
    {
        var guncellenen = await YetkiliGonderAsync<BakimDto>(HttpMethod.Put, $"api/bakimlar/{id}", istek, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan bakım yanıtı alınamadı.");

        // TODO (Emre): GET /api/bakimlar gelene kadar guncellenen bakim gecici listede guncellenir.
        var indeks = _geciciBakimlar.FindIndex(b => b.Id == guncellenen.Id);
        if (indeks >= 0)
        {
            _geciciBakimlar[indeks] = guncellenen;
        }
        else
        {
            _geciciBakimlar.Insert(0, guncellenen);
        }

        return guncellenen;
    }

    public async Task<IReadOnlyList<RezervasyonDto>> RezervasyonlariGetirAsync(DateTime gunYerel, CancellationToken ct = default)
    {
        // Sunucu tarih.ToUniversalTime().Date kullandigi icin yerel gunun ortasi UTC olarak gonderilir.
        var gunParam = $"{gunYerel.Date:yyyy-MM-dd}T12:00:00Z";
        var adres = $"api/rezervasyonlar?tarih={Uri.EscapeDataString(gunParam)}";

        return await YetkiliGonderAsync<List<RezervasyonDto>>(HttpMethod.Get, adres, null, ct)
            ?? [];
    }

    public async Task<RezervasyonDto> RezervasyonIptalEtAsync(int id, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<RezervasyonDto>(HttpMethod.Post, $"api/rezervasyonlar/{id}/iptal", null, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan rezervasyon yanıtı alınamadı.");
    }

    public async Task<IReadOnlyList<KullaniciDto>> KullanicilariGetirAsync(string? ara = null, CancellationToken ct = default)
    {
        var liste = await YetkiliGonderAsync<List<KullaniciDto>>(HttpMethod.Get, "api/kullanicilar", null, ct)
            ?? [];

        // Sunucuda ara sorgu parametresi bulunmadigi icin istemci tarafinda suzulur.
        if (!string.IsNullOrWhiteSpace(ara))
        {
            var terim = ara.Trim();
            liste = liste.Where(k =>
                k.AdSoyad.Contains(terim, StringComparison.OrdinalIgnoreCase)
                || k.Eposta.Contains(terim, StringComparison.OrdinalIgnoreCase)
                || (k.OkulNo?.Contains(terim, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        return liste;
    }

    public async Task<IReadOnlyList<KullaniciDto>> TeknisyenleriGetirAsync(CancellationToken ct = default)
    {
        // TODO (Emre): Sunucuya LabSorumlusu'nun da cagirabilecegi GET /api/kullanicilar/teknisyenler
        // ucu eklendiginde fallback mantigi kaldirilacak.
        OturumuDogrula();

        using var teknisyenIstek = YetkiliIstekOlustur(HttpMethod.Get, "api/kullanicilar/teknisyenler", null);
        using var teknisyenYanit = await _http.SendAsync(teknisyenIstek, ct);

        if (teknisyenYanit.IsSuccessStatusCode)
        {
            return await teknisyenYanit.Content.ReadFromJsonAsync<List<KullaniciDto>>(JsonSecenekleri, ct)
                ?? [];
        }

        if (teknisyenYanit.StatusCode != HttpStatusCode.NotFound)
        {
            await HataVarsaFirlatAsync(teknisyenYanit, girisIstegi: false, ct);
        }

        using var kullaniciIstek = YetkiliIstekOlustur(HttpMethod.Get, "api/kullanicilar", null);
        using var kullaniciYanit = await _http.SendAsync(kullaniciIstek, ct);

        if (kullaniciYanit.StatusCode == HttpStatusCode.Forbidden)
        {
            return GeciciTeknisyenler;
        }

        await HataVarsaFirlatAsync(kullaniciYanit, girisIstegi: false, ct);
        var tumKullanicilar = await kullaniciYanit.Content.ReadFromJsonAsync<List<KullaniciDto>>(JsonSecenekleri, ct)
            ?? [];

        return tumKullanicilar
            .Where(k => k.Aktif && k.Rol == Rol.TeknikServis)
            .OrderBy(k => k.AdSoyad)
            .ToList();
    }

    public async Task<KullaniciDto> KullaniciOlusturAsync(KullaniciOlusturIstegi istek, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<KullaniciDto>(HttpMethod.Post, "api/kullanicilar", istek, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan kullanıcı yanıtı alınamadı.");
    }

    public async Task<KullaniciDto> KullaniciGuncelleAsync(int id, KullaniciGuncelleIstegi istek, CancellationToken ct = default)
    {
        return await YetkiliGonderAsync<KullaniciDto>(HttpMethod.Put, $"api/kullanicilar/{id}", istek, ct)
            ?? throw new ApiHatasiException(500, "Sunucudan kullanıcı yanıtı alınamadı.");
    }

    public async Task<KullanimRaporuDto> KullanimRaporuGetirAsync(
        DateTime baslangicUtc,
        DateTime bitisUtc,
        CancellationToken ct = default)
    {
        var adres = $"api/raporlar/kullanim?baslangic={Uri.EscapeDataString(baslangicUtc.ToString("O"))}&bitis={Uri.EscapeDataString(bitisUtc.ToString("O"))}";
        return await YetkiliGonderAsync<KullanimRaporuDto>(HttpMethod.Get, adres, null, ct)
            ?? new KullanimRaporuDto();
    }

    private void OturumuDogrula()
    {
        if (string.IsNullOrWhiteSpace(Token))
        {
            const string mesaj = "Oturum süreniz doldu. Lütfen yeniden giriş yapın.";
            OturumSonlandi?.Invoke(mesaj);
            throw new ApiHatasiException(401, mesaj);
        }
    }

    private HttpRequestMessage YetkiliIstekOlustur(HttpMethod metot, string adres, object? govde)
    {
        OturumuDogrula();

        var istek = new HttpRequestMessage(metot, adres);
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);

        if (govde is not null)
        {
            istek.Content = JsonContent.Create(govde, options: JsonSecenekleri);
        }

        return istek;
    }

    private async Task<T?> YetkiliGonderAsync<T>(
        HttpMethod metot,
        string adres,
        object? govde,
        CancellationToken ct)
    {
        using var istek = YetkiliIstekOlustur(metot, adres, govde);
        using var yanit = await _http.SendAsync(istek, ct);
        await HataVarsaFirlatAsync(yanit, girisIstegi: false, ct);

        return await yanit.Content.ReadFromJsonAsync<T>(JsonSecenekleri, ct);
    }

    private async Task HataVarsaFirlatAsync(
        HttpResponseMessage yanit,
        bool girisIstegi,
        CancellationToken ct)
    {
        if (yanit.IsSuccessStatusCode)
        {
            return;
        }

        var durumKodu = (int)yanit.StatusCode;
        var sunucuMesaji = await HataMesajiniOkuAsync(yanit, ct);

        if (yanit.StatusCode == HttpStatusCode.Unauthorized)
        {
            if (girisIstegi)
            {
                throw new ApiHatasiException(401, sunucuMesaji ?? "E-posta veya parola hatalı.");
            }

            const string oturumMesaji = "Oturum süreniz doldu. Lütfen yeniden giriş yapın.";
            Token = null;
            AktifKullanici = null;
            OturumSonlandi?.Invoke(oturumMesaji);
            throw new ApiHatasiException(401, oturumMesaji);
        }

        var kullaniciMesaji = durumKodu switch
        {
            400 => sunucuMesaji ?? "Gönderilen bilgiler geçersiz.",
            403 => sunucuMesaji ?? "Bu işlem için yetkiniz yok.",
            404 => sunucuMesaji ?? "İstenen kayıt bulunamadı.",
            409 => sunucuMesaji ?? "Çakışan bir kayıt zaten mevcut.",
            _ => sunucuMesaji ?? $"Sunucu hatası ({durumKodu})."
        };

        throw new ApiHatasiException(durumKodu, kullaniciMesaji);
    }

    private static async Task<string?> HataMesajiniOkuAsync(HttpResponseMessage yanit, CancellationToken ct)
    {
        var icerik = await yanit.Content.ReadAsStringAsync(ct);
        if (string.IsNullOrWhiteSpace(icerik))
        {
            return null;
        }

        try
        {
            using var belge = JsonDocument.Parse(icerik);
            if (belge.RootElement.ValueKind == JsonValueKind.Object)
            {
                if (belge.RootElement.TryGetProperty("mesaj", out var mesajProp)
                    && mesajProp.ValueKind == JsonValueKind.String)
                {
                    var m = mesajProp.GetString();
                    if (!string.IsNullOrWhiteSpace(m))
                    {
                        return m;
                    }
                }

                if (belge.RootElement.TryGetProperty("title", out var titleProp)
                    && titleProp.ValueKind == JsonValueKind.String)
                {
                    var t = titleProp.GetString();
                    if (!string.IsNullOrWhiteSpace(t))
                    {
                        return t;
                    }
                }
            }
        }
        catch (JsonException)
        {
        }

        return icerik.Trim();
    }
}
