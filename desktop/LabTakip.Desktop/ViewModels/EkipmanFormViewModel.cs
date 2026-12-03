using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LabTakip.Desktop.Models;
using LabTakip.Desktop.Services;
using LabTakip.Shared;
using LabTakip.Shared.Dtos;

namespace LabTakip.Desktop.ViewModels;

public partial class EkipmanFormViewModel : FormViewModel
{
    private readonly IApiIstemcisi _api;
    private readonly int? _ekipmanId;
    private readonly Action<bool> _kapatildi;

    public string Baslik { get; }
    public bool DuzenlemeModu { get; }

    public IReadOnlyList<LaboratuvarSecenegi> Laboratuvarlar { get; }
    public IReadOnlyList<EkipmanDurum> Durumlar { get; } = Enum.GetValues<EkipmanDurum>();

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Ekipman adı zorunludur.")]
    private string _ad = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Ekipman türü zorunludur.")]
    private string _tur = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Seri numarası zorunludur.")]
    private string _seriNo = string.Empty;

    [ObservableProperty]
    [NotifyDataErrorInfo]
    [Required(ErrorMessage = "Laboratuvar seçimi zorunludur.")]
    private LaboratuvarSecenegi? _seciliLaboratuvar;

    [ObservableProperty]
    private EkipmanDurum _durum = EkipmanDurum.Kullanilabilir;

    [ObservableProperty]
    private string? _aciklama;

    public EkipmanFormViewModel(
        IApiIstemcisi api,
        IReadOnlyList<LaboratuvarSecenegi> laboratuvarlar,
        EkipmanSatiri? duzenlenecekEkipman,
        Action<bool> kapatildi)
    {
        _api = api;
        Laboratuvarlar = laboratuvarlar;
        _kapatildi = kapatildi;

        if (duzenlenecekEkipman is not null)
        {
            _ekipmanId = duzenlenecekEkipman.Id;
            DuzenlemeModu = true;
            Baslik = "Ekipmanı Düzenle";
            Ad = duzenlenecekEkipman.Ad;
            Tur = duzenlenecekEkipman.Tur;
            SeriNo = duzenlenecekEkipman.SeriNo;
            Durum = duzenlenecekEkipman.Durum;
            Aciklama = duzenlenecekEkipman.Aciklama;
            SeciliLaboratuvar = laboratuvarlar.FirstOrDefault(l => l.Id == duzenlenecekEkipman.LaboratuvarId)
                ?? laboratuvarlar.FirstOrDefault(l => string.Equals(l.Ad, duzenlenecekEkipman.LaboratuvarAdi, StringComparison.OrdinalIgnoreCase));
        }
        else
        {
            DuzenlemeModu = false;
            Baslik = "Yeni Ekipman";
            SeciliLaboratuvar = laboratuvarlar.FirstOrDefault();
        }
    }

    protected override void MesgulDegisti(bool mesgul)
    {
        KaydetCommand.NotifyCanExecuteChanged();
        IptalCommand.NotifyCanExecuteChanged();
    }

    private bool MesgulDegil() => !Mesgul;

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private Task KaydetAsync() => KaydetGuvenliAsync(async () =>
    {
        if (DuzenlemeModu && _ekipmanId.HasValue)
        {
            await _api.EkipmanGuncelleAsync(_ekipmanId.Value, new EkipmanGuncelleIstegi
            {
                LaboratuvarId = SeciliLaboratuvar!.Id,
                Ad = Ad,
                Tur = Tur,
                SeriNo = SeriNo,
                Durum = Durum,
                Aciklama = Aciklama
            });
        }
        else
        {
            await _api.EkipmanEkleAsync(new EkipmanOlusturIstegi
            {
                LaboratuvarId = SeciliLaboratuvar!.Id,
                Ad = Ad,
                Tur = Tur,
                SeriNo = SeriNo,
                Aciklama = Aciklama
            });
        }

        _kapatildi(true);
    });

    [RelayCommand(CanExecute = nameof(MesgulDegil))]
    private void Iptal() => _kapatildi(false);
}
