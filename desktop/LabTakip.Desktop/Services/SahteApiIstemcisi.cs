using LabTakip.Desktop.Models;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.Services;

public sealed class SahteApiIstemcisi : IApiIstemcisi
{
    private readonly object _kilit = new();
    private readonly List<SahteKullanici> _kullanicilar = new();
    private readonly List<LaboratuvarDto> _laboratuvarlar = new();
    private readonly List<SahteEkipman> _ekipmanlar = new();
    private readonly List<SahteAriza> _arizalar = new();
    private readonly List<SahteBakim> _bakimlar = new();
    private readonly List<SahteRezervasyon> _rezervasyonlar = new();

    private int _sonEkipmanId = 7;
    private int _sonBakimId = 3;
    private int _sonKullaniciId = 6;

    public string? Token { get; private set; }
    public KullaniciDto? AktifKullanici { get; private set; }

    public event Action<string?>? OturumSonlandi;

    public SahteApiIstemcisi()
    {
        OrnekVerileriYukle();
    }

    public async Task<GirisCevabi> GirisYapAsync(string eposta, string parola, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);

        lock (_kilit)
        {
            var temizEposta = eposta.Trim();
            var kullanici = _kullanicilar.FirstOrDefault(k =>
                string.Equals(k.Eposta, temizEposta, StringComparison.OrdinalIgnoreCase)
                && k.Parola == parola
                && k.Aktif);

            if (kullanici is null)
            {
                throw new ApiHatasiException(401, "E-posta veya parola hatalı.");
            }

            Token = $"sahte-jwt-{kullanici.Id}-{Guid.NewGuid():N}";
            AktifKullanici = KullaniciDtoyaDonustur(kullanici);

            return new GirisCevabi
            {
                Token = Token,
                BitisTarihi = DateTime.UtcNow.AddHours(8),
                Kullanici = AktifKullanici
            };
        }
    }

    public void CikisYap()
    {
        lock (_kilit)
        {
            Token = null;
            AktifKullanici = null;
        }
    }

    public async Task<IReadOnlyList<LaboratuvarDto>> LaboratuvarlariGetirAsync(CancellationToken ct = default)
    {
        await Task.Delay(40, ct);
        lock (_kilit)
        {
            OturumuDogrula();
            return _laboratuvarlar.OrderBy(l => l.Ad).ToList();
        }
    }

    public async Task<IReadOnlyList<EkipmanDto>> EkipmanlariGetirAsync(
        string? ara = null,
        EkipmanDurum? durum = null,
        CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            IEnumerable<SahteEkipman> sorgu = _ekipmanlar;
            if (!string.IsNullOrWhiteSpace(ara))
            {
                var terim = ara.Trim();
                sorgu = sorgu.Where(e =>
                    e.Ad.Contains(terim, StringComparison.OrdinalIgnoreCase)
                    || e.Tur.Contains(terim, StringComparison.OrdinalIgnoreCase)
                    || e.SeriNo.Contains(terim, StringComparison.OrdinalIgnoreCase));
            }

            if (durum.HasValue)
            {
                sorgu = sorgu.Where(e => e.Durum == durum.Value);
            }

            return sorgu.OrderBy(e => e.Ad).Select(EkipmanDtoyaDonustur).ToList();
        }
    }

    public async Task<EkipmanDto> EkipmanEkleAsync(EkipmanOlusturIstegi istek, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var temizSeriNo = istek.SeriNo.Trim();
            if (_ekipmanlar.Any(e => string.Equals(e.SeriNo, temizSeriNo, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApiHatasiException(409, "Bu seri numarası zaten kayıtlı.");
            }

            if (_laboratuvarlar.All(l => l.Id != istek.LaboratuvarId))
            {
                throw new ApiHatasiException(400, "Seçilen laboratuvar bulunamadı.");
            }

            var yeni = new SahteEkipman
            {
                Id = ++_sonEkipmanId,
                LaboratuvarId = istek.LaboratuvarId,
                Ad = istek.Ad.Trim(),
                Tur = istek.Tur.Trim(),
                SeriNo = temizSeriNo,
                Durum = EkipmanDurum.Kullanilabilir,
                Aciklama = string.IsNullOrWhiteSpace(istek.Aciklama) ? null : istek.Aciklama.Trim()
            };

            _ekipmanlar.Add(yeni);
            return EkipmanDtoyaDonustur(yeni);
        }
    }

    public async Task<EkipmanDto> EkipmanGuncelleAsync(int id, EkipmanGuncelleIstegi istek, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var ekipman = _ekipmanlar.FirstOrDefault(e => e.Id == id)
                ?? throw new ApiHatasiException(404, "Ekipman bulunamadı.");

            var temizSeriNo = istek.SeriNo.Trim();
            if (_ekipmanlar.Any(e => e.Id != id && string.Equals(e.SeriNo, temizSeriNo, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApiHatasiException(409, "Bu seri numarası zaten kayıtlı.");
            }

            if (_laboratuvarlar.All(l => l.Id != istek.LaboratuvarId))
            {
                throw new ApiHatasiException(400, "Seçilen laboratuvar bulunamadı.");
            }

            ekipman.LaboratuvarId = istek.LaboratuvarId;
            ekipman.Ad = istek.Ad.Trim();
            ekipman.Tur = istek.Tur.Trim();
            ekipman.SeriNo = temizSeriNo;
            ekipman.Durum = istek.Durum;
            ekipman.Aciklama = string.IsNullOrWhiteSpace(istek.Aciklama) ? null : istek.Aciklama.Trim();

            return EkipmanDtoyaDonustur(ekipman);
        }
    }

    public async Task<IReadOnlyList<GecmisKayitDto>> EkipmanGecmisiGetirAsync(int ekipmanId, CancellationToken ct = default)
    {
        await Task.Delay(50, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            if (_ekipmanlar.All(e => e.Id != ekipmanId))
            {
                throw new ApiHatasiException(404, "Ekipman bulunamadı.");
            }

            var arizalar = _arizalar
                .Where(a => a.EkipmanId == ekipmanId)
                .Select(a => new GecmisKayitDto
                {
                    Tarih = a.BildirimTarihiUtc,
                    Tur = "Ariza",
                    Aciklama = a.Aciklama,
                    Durum = a.Durum.ToString()
                });

            var bakimlar = _bakimlar
                .Where(b => b.EkipmanId == ekipmanId)
                .Select(b => new GecmisKayitDto
                {
                    Tarih = b.PlanlananTarihUtc,
                    Tur = "Bakim",
                    Aciklama = string.IsNullOrWhiteSpace(b.Not) ? "Planlı bakım kaydı" : b.Not!,
                    Durum = b.Durum.ToString()
                });

            return arizalar
                .Concat(bakimlar)
                .OrderByDescending(g => g.Tarih)
                .ToList();
        }
    }

    public async Task<IceAktarCevabi> EkipmanlariIceAktarAsync(
        IReadOnlyList<EkipmanOlusturIstegi> satirlar,
        CancellationToken ct = default)
    {
        await Task.Delay(80, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var eklenen = 0;
            var atlanan = 0;

            foreach (var satir in satirlar)
            {
                if (string.IsNullOrWhiteSpace(satir.Ad)
                    || string.IsNullOrWhiteSpace(satir.Tur)
                    || string.IsNullOrWhiteSpace(satir.SeriNo)
                    || _laboratuvarlar.All(l => l.Id != satir.LaboratuvarId))
                {
                    atlanan++;
                    continue;
                }

                var temizSeriNo = satir.SeriNo.Trim();
                if (_ekipmanlar.Any(e => string.Equals(e.SeriNo, temizSeriNo, StringComparison.OrdinalIgnoreCase)))
                {
                    atlanan++;
                    continue;
                }

                _ekipmanlar.Add(new SahteEkipman
                {
                    Id = ++_sonEkipmanId,
                    LaboratuvarId = satir.LaboratuvarId,
                    Ad = satir.Ad.Trim(),
                    Tur = satir.Tur.Trim(),
                    SeriNo = temizSeriNo,
                    Durum = EkipmanDurum.Kullanilabilir,
                    Aciklama = string.IsNullOrWhiteSpace(satir.Aciklama) ? null : satir.Aciklama.Trim()
                });
                eklenen++;
            }

            return new IceAktarCevabi
            {
                EklenenSayisi = eklenen,
                AtlananSayisi = atlanan,
                Mesaj = $"{eklenen} ekipman eklendi, {atlanan} satır atlandı."
            };
        }
    }

    public async Task<EkipmanDto> EkipmaniKullanimaAcAsync(int ekipmanId, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var ekipman = _ekipmanlar.FirstOrDefault(e => e.Id == ekipmanId)
                ?? throw new ApiHatasiException(404, "Ekipman bulunamadı.");

            ekipman.Durum = EkipmanDurum.Kullanilabilir;
            return EkipmanDtoyaDonustur(ekipman);
        }
    }

    public async Task<IReadOnlyList<ArizaDto>> ArizalariGetirAsync(
        ArizaDurum? durum = null,
        ArizaOncelik? oncelik = null,
        CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            IEnumerable<SahteAriza> sorgu = _arizalar;
            if (durum.HasValue)
            {
                sorgu = sorgu.Where(a => a.Durum == durum.Value);
            }

            if (oncelik.HasValue)
            {
                sorgu = sorgu.Where(a => a.Oncelik == oncelik.Value);
            }

            return sorgu.OrderByDescending(a => a.BildirimTarihiUtc).Select(ArizaDtoyaDonustur).ToList();
        }
    }

    public async Task<ArizaDto> ArizaGuncelleAsync(int id, ArizaGuncelleIstegi istek, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var ariza = _arizalar.FirstOrDefault(a => a.Id == id)
                ?? throw new ApiHatasiException(404, "Arıza kaydı bulunamadı.");

            ariza.Durum = istek.Durum;
            ariza.Oncelik = istek.Oncelik;
            return ArizaDtoyaDonustur(ariza);
        }
    }

    public async Task<IReadOnlyList<BakimDto>> BakimlariGetirAsync(CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();
            return _bakimlar.OrderByDescending(b => b.PlanlananTarihUtc).Select(BakimDtoyaDonustur).ToList();
        }
    }

    public async Task<BakimDto> BakimOlusturAsync(BakimOlusturIstegi istek, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var ekipman = _ekipmanlar.FirstOrDefault(e => e.Id == istek.EkipmanId)
                ?? throw new ApiHatasiException(404, "Ekipman bulunamadı.");

            if (_kullanicilar.All(k => k.Id != istek.YapanId))
            {
                throw new ApiHatasiException(404, "Teknisyen bulunamadı.");
            }

            var yeni = new SahteBakim
            {
                Id = ++_sonBakimId,
                EkipmanId = istek.EkipmanId,
                ArizaKaydiId = istek.ArizaKaydiId,
                YapanId = istek.YapanId,
                PlanlananTarihUtc = DateTime.SpecifyKind(istek.PlanlananTarih, DateTimeKind.Utc),
                Durum = BakimDurum.Planlandi,
                Not = string.IsNullOrWhiteSpace(istek.Not) ? null : istek.Not.Trim()
            };

            _bakimlar.Add(yeni);
            ekipman.Durum = EkipmanDurum.Bakimda;

            if (istek.ArizaKaydiId.HasValue)
            {
                var ariza = _arizalar.FirstOrDefault(a => a.Id == istek.ArizaKaydiId.Value);
                if (ariza is not null && ariza.Durum == ArizaDurum.Acik)
                {
                    ariza.Durum = ArizaDurum.Inceleniyor;
                }
            }

            return BakimDtoyaDonustur(yeni);
        }
    }

    public async Task<BakimDto> BakimGuncelleAsync(int id, BakimGuncelleIstegi istek, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var bakim = _bakimlar.FirstOrDefault(b => b.Id == id)
                ?? throw new ApiHatasiException(404, "Bakım kaydı bulunamadı.");

            bakim.Durum = istek.Durum;
            if (istek.Not is not null)
            {
                bakim.Not = string.IsNullOrWhiteSpace(istek.Not) ? null : istek.Not.Trim();
            }

            return BakimDtoyaDonustur(bakim);
        }
    }

    public async Task<IReadOnlyList<RezervasyonDto>> RezervasyonlariGetirAsync(DateTime gunYerel, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var gunBaslangicUtc = DateTime.SpecifyKind(gunYerel.Date, DateTimeKind.Local).ToUniversalTime();
            var gunBitisUtc = DateTime.SpecifyKind(gunYerel.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime();

            return _rezervasyonlar
                .Where(r => r.BitisUtc > gunBaslangicUtc && r.BaslangicUtc < gunBitisUtc)
                .OrderBy(r => r.BaslangicUtc)
                .Select(RezervasyonDtoyaDonustur)
                .ToList();
        }
    }

    public async Task<RezervasyonDto> RezervasyonIptalEtAsync(int id, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var rezervasyon = _rezervasyonlar.FirstOrDefault(r => r.Id == id)
                ?? throw new ApiHatasiException(404, "Rezervasyon bulunamadı.");

            if (rezervasyon.Durum != RezervasyonDurum.Aktif)
            {
                throw new ApiHatasiException(400, "Yalnızca aktif rezervasyonlar iptal edilebilir.");
            }

            rezervasyon.Durum = RezervasyonDurum.IptalEdildi;
            return RezervasyonDtoyaDonustur(rezervasyon);
        }
    }

    public async Task<IReadOnlyList<KullaniciDto>> KullanicilariGetirAsync(string? ara = null, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            IEnumerable<SahteKullanici> sorgu = _kullanicilar;
            if (!string.IsNullOrWhiteSpace(ara))
            {
                var terim = ara.Trim();
                sorgu = sorgu.Where(k =>
                    k.AdSoyad.Contains(terim, StringComparison.OrdinalIgnoreCase)
                    || k.Eposta.Contains(terim, StringComparison.OrdinalIgnoreCase)
                    || (k.OkulNo?.Contains(terim, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            return sorgu.OrderBy(k => k.AdSoyad).Select(KullaniciDtoyaDonustur).ToList();
        }
    }

    public async Task<IReadOnlyList<KullaniciDto>> TeknisyenleriGetirAsync(CancellationToken ct = default)
    {
        await Task.Delay(40, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            return _kullanicilar
                .Where(k => k.Aktif && k.Rol == Rol.TeknikServis)
                .OrderBy(k => k.AdSoyad)
                .Select(KullaniciDtoyaDonustur)
                .ToList();
        }
    }

    public async Task<KullaniciDto> KullaniciOlusturAsync(KullaniciOlusturIstegi istek, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var temizEposta = istek.Eposta.Trim();
            if (_kullanicilar.Any(k => string.Equals(k.Eposta, temizEposta, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApiHatasiException(409, "Bu e-posta adresi zaten kayıtlı.");
            }

            var temizOkulNo = string.IsNullOrWhiteSpace(istek.OkulNo) ? null : istek.OkulNo.Trim();
            if (temizOkulNo is not null
                && _kullanicilar.Any(k => string.Equals(k.OkulNo, temizOkulNo, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApiHatasiException(409, "Bu okul numarası zaten kayıtlı.");
            }

            var yeni = new SahteKullanici
            {
                Id = ++_sonKullaniciId,
                AdSoyad = istek.AdSoyad.Trim(),
                OkulNo = temizOkulNo,
                Eposta = temizEposta,
                Parola = istek.GeciciParola,
                Rol = istek.Rol,
                Aktif = true
            };

            _kullanicilar.Add(yeni);
            return KullaniciDtoyaDonustur(yeni);
        }
    }

    public async Task<KullaniciDto> KullaniciGuncelleAsync(int id, KullaniciGuncelleIstegi istek, CancellationToken ct = default)
    {
        await Task.Delay(60, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var kullanici = _kullanicilar.FirstOrDefault(k => k.Id == id)
                ?? throw new ApiHatasiException(404, "Kullanıcı bulunamadı.");

            kullanici.Rol = istek.Rol;
            kullanici.Aktif = istek.Aktif;
            return KullaniciDtoyaDonustur(kullanici);
        }
    }

    public async Task<KullanimRaporuDto> KullanimRaporuGetirAsync(
        DateTime baslangicUtc,
        DateTime bitisUtc,
        CancellationToken ct = default)
    {
        await Task.Delay(70, ct);
        lock (_kilit)
        {
            OturumuDogrula();

            var aralikRezervasyonlari = _rezervasyonlar
                .Where(r => r.BaslangicUtc >= baslangicUtc && r.BaslangicUtc <= bitisUtc)
                .ToList();

            var aralikArizalari = _arizalar
                .Where(a => a.BildirimTarihiUtc >= baslangicUtc && a.BildirimTarihiUtc <= bitisUtc)
                .ToList();

            var satirlar = _ekipmanlar
                .OrderBy(e => e.Ad)
                .Select(e =>
                {
                    var labAdi = _laboratuvarlar.First(l => l.Id == e.LaboratuvarId).Ad;
                    var ekipmanRez = aralikRezervasyonlari
                        .Where(r => r.EkipmanId == e.Id && r.Durum != RezervasyonDurum.IptalEdildi)
                        .ToList();
                    var ekipmanArizaSayisi = aralikArizalari.Count(a => a.EkipmanId == e.Id);
                    var toplamSaat = ekipmanRez.Sum(r => Math.Max(0, (r.BitisUtc - r.BaslangicUtc).TotalHours));

                    return new KullanimRaporSatiriDto
                    {
                        EkipmanId = e.Id,
                        EkipmanAdi = e.Ad,
                        LaboratuvarAdi = labAdi,
                        RezervasyonSayisi = ekipmanRez.Count,
                        ToplamKullanimSaati = Math.Round(toplamSaat, 2),
                        ArizaSayisi = ekipmanArizaSayisi
                    };
                })
                .Where(s => s.RezervasyonSayisi > 0 || s.ArizaSayisi > 0)
                .ToList();

            return new KullanimRaporuDto
            {
                Baslangic = baslangicUtc,
                Bitis = bitisUtc,
                ToplamRezervasyon = satirlar.Sum(s => s.RezervasyonSayisi),
                ToplamAriza = satirlar.Sum(s => s.ArizaSayisi),
                Satirlar = satirlar
            };
        }
    }

    private void OturumuDogrula()
    {
        if (string.IsNullOrEmpty(Token))
        {
            const string mesaj = "Oturum süreniz doldu. Lütfen yeniden giriş yapın.";
            OturumSonlandi?.Invoke(mesaj);
            throw new ApiHatasiException(401, mesaj);
        }
    }

    private EkipmanDto EkipmanDtoyaDonustur(SahteEkipman e)
    {
        var labAdi = _laboratuvarlar.First(l => l.Id == e.LaboratuvarId).Ad;
        return new EkipmanDto
        {
            Id = e.Id,
            LaboratuvarId = e.LaboratuvarId,
            LaboratuvarAdi = labAdi,
            Ad = e.Ad,
            Tur = e.Tur,
            SeriNo = e.SeriNo,
            Durum = e.Durum,
            Aciklama = e.Aciklama
        };
    }

    private ArizaDto ArizaDtoyaDonustur(SahteAriza a)
    {
        var ekipman = _ekipmanlar.First(e => e.Id == a.EkipmanId);
        var labAdi = _laboratuvarlar.First(l => l.Id == ekipman.LaboratuvarId).Ad;
        var bildiren = _kullanicilar.First(k => k.Id == a.BildirenId).AdSoyad;

        return new ArizaDto
        {
            Id = a.Id,
            EkipmanId = a.EkipmanId,
            EkipmanAdi = ekipman.Ad,
            LaboratuvarAdi = labAdi,
            BildirenId = a.BildirenId,
            BildirenAdSoyad = bildiren,
            Aciklama = a.Aciklama,
            Oncelik = a.Oncelik,
            Durum = a.Durum,
            BildirimTarihi = a.BildirimTarihiUtc
        };
    }

    private BakimDto BakimDtoyaDonustur(SahteBakim b)
    {
        var ekipman = _ekipmanlar.First(e => e.Id == b.EkipmanId);
        var yapan = _kullanicilar.First(k => k.Id == b.YapanId).AdSoyad;

        return new BakimDto
        {
            Id = b.Id,
            EkipmanId = b.EkipmanId,
            EkipmanAdi = ekipman.Ad,
            EkipmanDurum = ekipman.Durum,
            ArizaKaydiId = b.ArizaKaydiId,
            YapanId = b.YapanId,
            YapanAdSoyad = yapan,
            PlanlananTarih = b.PlanlananTarihUtc,
            Durum = b.Durum,
            Not = b.Not
        };
    }

    private RezervasyonDto RezervasyonDtoyaDonustur(SahteRezervasyon r)
    {
        var ekipman = _ekipmanlar.First(e => e.Id == r.EkipmanId);
        var labAdi = _laboratuvarlar.First(l => l.Id == ekipman.LaboratuvarId).Ad;
        var kullanici = _kullanicilar.First(k => k.Id == r.KullaniciId).AdSoyad;

        return new RezervasyonDto
        {
            Id = r.Id,
            EkipmanId = r.EkipmanId,
            EkipmanAdi = ekipman.Ad,
            LaboratuvarAdi = labAdi,
            KullaniciId = r.KullaniciId,
            KullaniciAdSoyad = kullanici,
            Baslangic = r.BaslangicUtc,
            Bitis = r.BitisUtc,
            Durum = r.Durum
        };
    }

    private static KullaniciDto KullaniciDtoyaDonustur(SahteKullanici k) => new()
    {
        Id = k.Id,
        AdSoyad = k.AdSoyad,
        OkulNo = k.OkulNo,
        Eposta = k.Eposta,
        Rol = k.Rol,
        Aktif = k.Aktif
    };

    private void OrnekVerileriYukle()
    {
        _kullanicilar.AddRange(
        [
            new SahteKullanici { Id = 1, AdSoyad = "Yavuz Selim Kibiroğlu", Eposta = "admin@labtakip.edu.tr", Parola = "12345678", Rol = Rol.SistemYoneticisi, Aktif = true },
            new SahteKullanici { Id = 2, AdSoyad = "Akif Akçay", Eposta = "sorumlu@labtakip.edu.tr", Parola = "12345678", Rol = Rol.LabSorumlusu, Aktif = true },
            new SahteKullanici { Id = 3, AdSoyad = "Emre Sekizsu", Eposta = "teknik@labtakip.edu.tr", Parola = "12345678", Rol = Rol.TeknikServis, Aktif = true },
            new SahteKullanici { Id = 4, AdSoyad = "Egemen Küçük", Eposta = "teknik2@labtakip.edu.tr", Parola = "12345678", Rol = Rol.TeknikServis, Aktif = true },
            new SahteKullanici { Id = 5, AdSoyad = "Mehmet Can Yurtcu", OkulNo = "24181616021", Eposta = "ogrenci@labtakip.edu.tr", Parola = "12345678", Rol = Rol.Ogrenci, Aktif = true },
            new SahteKullanici { Id = 6, AdSoyad = "Dr. Ahmet Yılmaz", Eposta = "akademisyen@labtakip.edu.tr", Parola = "12345678", Rol = Rol.Akademisyen, Aktif = true }
        ]);

        _laboratuvarlar.AddRange(
        [
            new LaboratuvarDto { Id = 1, Ad = "Gömülü Sistemler Lab", Konum = "Mühendislik Binası B-204", SorumluId = 2, SorumluAdSoyad = "Akif Akçay" },
            new LaboratuvarDto { Id = 2, Ad = "Elektronik Ölçüm Lab", Konum = "Mühendislik Binası A-108", SorumluId = 2, SorumluAdSoyad = "Akif Akçay" },
            new LaboratuvarDto { Id = 3, Ad = "Ağ ve Güvenlik Lab", Konum = "Bilgisayar Bölümü C-301", SorumluId = 2, SorumluAdSoyad = "Akif Akçay" }
        ]);

        _ekipmanlar.AddRange(
        [
            new SahteEkipman { Id = 1, LaboratuvarId = 2, Ad = "Rigol DS1054Z Osiloskop", Tur = "Ölçüm Cihazı", SeriNo = "OSL-2024-001", Durum = EkipmanDurum.Arizali, Aciklama = "1. kanal prob girişinde sinyal kaybı bildirildi." },
            new SahteEkipman { Id = 2, LaboratuvarId = 1, Ad = "Prusa MK4 3D Yazıcı", Tur = "Üretim Cihazı", SeriNo = "PRN-2024-014", Durum = EkipmanDurum.Arizali, Aciklama = "Ekstrüder ısıtıcı kartı hata veriyor." },
            new SahteEkipman { Id = 3, LaboratuvarId = 2, Ad = "Fluke 87V Multimetre", Tur = "Ölçüm Cihazı", SeriNo = "MLT-2023-009", Durum = EkipmanDurum.Bakimda, Aciklama = "Yıllık kalibrasyon sürecinde." },
            new SahteEkipman { Id = 4, LaboratuvarId = 1, Ad = "STM32F4 Discovery Kiti", Tur = "Geliştirme Kartı", SeriNo = "MCU-2025-102", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "USB kablosu ile birlikte teslim edilir." },
            new SahteEkipman { Id = 5, LaboratuvarId = 1, Ad = "Saleae Logic Pro 8", Tur = "Mantık Analizörü", SeriNo = "LOG-2024-033", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "8 kanallı USB analizör." },
            new SahteEkipman { Id = 6, LaboratuvarId = 3, Ad = "Cisco Catalyst 2960 Switch", Tur = "Ağ Cihazı", SeriNo = "NET-2022-018", Durum = EkipmanDurum.Kullanilabilir, Aciklama = "24 port yönetilebilir anahtar." },
            new SahteEkipman { Id = 7, LaboratuvarId = 3, Ad = "Eski Tip Sinyal Jeneratörü", Tur = "Sinyal Kaynağı", SeriNo = "SIG-2019-004", Durum = EkipmanDurum.KullanimDisi, Aciklama = "Yedek parça bekleniyor." }
        ]);

        var simdiUtc = DateTime.UtcNow;
        var bugunYerel = DateTime.Today;

        _arizalar.AddRange(
        [
            new SahteAriza { Id = 1, EkipmanId = 1, BildirenId = 5, Aciklama = "CH1 girişi kare dalgada gürültülü ölçüm yapıyor.", Oncelik = ArizaOncelik.Kritik, Durum = ArizaDurum.Acik, BildirimTarihiUtc = simdiUtc.AddHours(-5) },
            new SahteAriza { Id = 2, EkipmanId = 2, BildirenId = 6, Aciklama = "Baskı sırasında nozzle sıcaklığı 180°C üzerinde düşüyor.", Oncelik = ArizaOncelik.Orta, Durum = ArizaDurum.Inceleniyor, BildirimTarihiUtc = simdiUtc.AddDays(-2) },
            new SahteAriza { Id = 3, EkipmanId = 3, BildirenId = 2, Aciklama = "Direnç kademesinde sıfırlama sapması görülüyor.", Oncelik = ArizaOncelik.Dusuk, Durum = ArizaDurum.Inceleniyor, BildirimTarihiUtc = simdiUtc.AddDays(-4) },
            new SahteAriza { Id = 4, EkipmanId = 4, BildirenId = 5, Aciklama = "ST-Link bağlantı kablosu temassızlık yapıyordu, kablo yenilendi.", Oncelik = ArizaOncelik.Dusuk, Durum = ArizaDurum.Cozuldu, BildirimTarihiUtc = simdiUtc.AddDays(-10) }
        ]);

        _bakimlar.AddRange(
        [
            new SahteBakim { Id = 1, EkipmanId = 3, ArizaKaydiId = 3, YapanId = 3, PlanlananTarihUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(14)), Durum = BakimDurum.Devam, Not = "Kalibrasyon laboratuvarında test ediliyor." },
            new SahteBakim { Id = 2, EkipmanId = 1, ArizaKaydiId = 1, YapanId = 4, PlanlananTarihUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddDays(1).AddHours(10)), Durum = BakimDurum.Planlandi, Not = "Prob ve BNC soketi kontrol edilecek." },
            new SahteBakim { Id = 3, EkipmanId = 4, ArizaKaydiId = 4, YapanId = 3, PlanlananTarihUtc = simdiUtc.AddDays(-9), Durum = BakimDurum.Tamamlandi, Not = "Mini-USB kablosu değiştirildi." }
        ]);

        _rezervasyonlar.AddRange(
        [
            new SahteRezervasyon { Id = 1, EkipmanId = 4, KullaniciId = 5, BaslangicUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(9)), BitisUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(11)), Durum = RezervasyonDurum.TeslimAlindi },
            new SahteRezervasyon { Id = 2, EkipmanId = 4, KullaniciId = 6, BaslangicUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(13)), BitisUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(15)), Durum = RezervasyonDurum.Aktif },
            new SahteRezervasyon { Id = 3, EkipmanId = 5, KullaniciId = 5, BaslangicUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(10)), BitisUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(12)), Durum = RezervasyonDurum.Aktif },
            new SahteRezervasyon { Id = 4, EkipmanId = 6, KullaniciId = 6, BaslangicUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(15)), BitisUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(17)), Durum = RezervasyonDurum.Aktif },
            new SahteRezervasyon { Id = 5, EkipmanId = 1, KullaniciId = 5, BaslangicUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(14)), BitisUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddHours(16)), Durum = RezervasyonDurum.IptalEdildi },
            new SahteRezervasyon { Id = 6, EkipmanId = 5, KullaniciId = 6, BaslangicUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddDays(-1).AddHours(11)), BitisUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddDays(-1).AddHours(14)), Durum = RezervasyonDurum.IadeEdildi },
            new SahteRezervasyon { Id = 7, EkipmanId = 4, KullaniciId = 5, BaslangicUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddDays(1).AddHours(10)), BitisUtc = TarihDonusturucu.UtcSaateCevir(bugunYerel.AddDays(1).AddHours(13)), Durum = RezervasyonDurum.Aktif }
        ]);
    }

    private sealed class SahteKullanici
    {
        public int Id { get; init; }
        public string AdSoyad { get; init; } = "";
        public string? OkulNo { get; init; }
        public string Eposta { get; init; } = "";
        public string Parola { get; init; } = "";
        public Rol Rol { get; set; }
        public bool Aktif { get; set; }
    }

    private sealed class SahteEkipman
    {
        public int Id { get; init; }
        public int LaboratuvarId { get; set; }
        public string Ad { get; set; } = "";
        public string Tur { get; set; } = "";
        public string SeriNo { get; set; } = "";
        public EkipmanDurum Durum { get; set; }
        public string? Aciklama { get; set; }
    }

    private sealed class SahteAriza
    {
        public int Id { get; init; }
        public int EkipmanId { get; init; }
        public int BildirenId { get; init; }
        public string Aciklama { get; init; } = "";
        public ArizaOncelik Oncelik { get; set; }
        public ArizaDurum Durum { get; set; }
        public DateTime BildirimTarihiUtc { get; init; }
    }

    private sealed class SahteBakim
    {
        public int Id { get; init; }
        public int EkipmanId { get; init; }
        public int? ArizaKaydiId { get; init; }
        public int YapanId { get; init; }
        public DateTime PlanlananTarihUtc { get; init; }
        public BakimDurum Durum { get; set; }
        public string? Not { get; set; }
    }

    private sealed class SahteRezervasyon
    {
        public int Id { get; init; }
        public int EkipmanId { get; init; }
        public int KullaniciId { get; init; }
        public DateTime BaslangicUtc { get; init; }
        public DateTime BitisUtc { get; init; }
        public RezervasyonDurum Durum { get; set; }
    }
}
