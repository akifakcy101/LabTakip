using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.Models;

public sealed record ExcelEkipmanSatiri(
    int SatirNo,
    string Ad,
    string Tur,
    string SeriNo,
    string LaboratuvarAdi,
    string? Aciklama);

public sealed record ExcelDogrulamaSonucu(
    IReadOnlyList<EkipmanOlusturIstegi> GecerliSatirlar,
    IReadOnlyList<string> Hatalar);
