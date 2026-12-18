package com.example.labtakip.ui.ekipman;

import android.app.DatePickerDialog;
import android.app.TimePickerDialog;
import android.os.Bundle;
import android.view.View;
import android.widget.ProgressBar;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import com.example.labtakip.R;
import com.example.labtakip.model.EkipmanModel;
import com.example.labtakip.ui.ortak.EkipmanDurumYardimcisi;
import com.example.labtakip.ui.ortak.TarihSaatYardimcisi;
import com.example.labtakip.viewmodel.EkipmanDetayViewModel;
import com.google.android.material.appbar.MaterialToolbar;
import com.google.android.material.button.MaterialButton;

import java.util.Calendar;

public class EkipmanDetayActivity extends AppCompatActivity {

    public static final String EXTRA_EKIPMAN_ID = "extra_ekipman_id";

    private EkipmanDetayViewModel viewModel;
    private int ekipmanId;

    private TextView tvDetayAd;
    private TextView tvDetayDurum;
    private TextView tvDetayTur;
    private TextView tvDetaySeriNo;
    private TextView tvDetayLaboratuvar;
    private TextView tvMusaitDegilNotu;
    private TextView tvDoluSaatlerBos;
    private MaterialButton btnTarihSec;
    private MaterialButton btnBaslangicSaat;
    private MaterialButton btnBitisSaat;
    private MaterialButton btnRezervasyonYap;
    private RecyclerView rvDoluSaatler;
    private ProgressBar progressDetay;
    private DoluSaatAdapter doluSaatAdapter;

    private final Calendar seciliTarih = Calendar.getInstance();
    private int baslangicSaat = -1;
    private int baslangicDakika = -1;
    private int bitisSaat = -1;
    private int bitisDakika = -1;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        WindowCompat.enableEdgeToEdge(getWindow());
        setContentView(R.layout.activity_ekipman_detay);

        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.ekipmanDetayRoot), (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom);
            return insets;
        });

        ekipmanId = getIntent().getIntExtra(EXTRA_EKIPMAN_ID, -1);
        viewModel = new ViewModelProvider(this).get(EkipmanDetayViewModel.class);

        MaterialToolbar toolbar = findViewById(R.id.toolbarDetay);
        toolbar.setNavigationOnClickListener(v -> finish());

        tvDetayAd = findViewById(R.id.tvDetayAd);
        tvDetayDurum = findViewById(R.id.tvDetayDurum);
        tvDetayTur = findViewById(R.id.tvDetayTur);
        tvDetaySeriNo = findViewById(R.id.tvDetaySeriNo);
        tvDetayLaboratuvar = findViewById(R.id.tvDetayLaboratuvar);
        tvMusaitDegilNotu = findViewById(R.id.tvMusaitDegilNotu);
        tvDoluSaatlerBos = findViewById(R.id.tvDoluSaatlerBos);
        btnTarihSec = findViewById(R.id.btnTarihSec);
        btnBaslangicSaat = findViewById(R.id.btnBaslangicSaat);
        btnBitisSaat = findViewById(R.id.btnBitisSaat);
        btnRezervasyonYap = findViewById(R.id.btnRezervasyonYap);
        rvDoluSaatler = findViewById(R.id.rvDoluSaatler);
        progressDetay = findViewById(R.id.progressDetay);

        doluSaatAdapter = new DoluSaatAdapter();
        rvDoluSaatler.setLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.HORIZONTAL, false));
        rvDoluSaatler.setAdapter(doluSaatAdapter);

        btnTarihSec.setText(TarihSaatYardimcisi.gunGorunumu(seciliTarih));
        btnTarihSec.setOnClickListener(v -> tarihSeciciGoster());
        btnBaslangicSaat.setOnClickListener(v -> saatSeciciGoster(true));
        btnBitisSaat.setOnClickListener(v -> saatSeciciGoster(false));
        btnRezervasyonYap.setOnClickListener(v -> rezervasyonGonder());

        gozlemcileriBagla();

        if (ekipmanId > 0) {
            viewModel.detayYukle(ekipmanId);
            viewModel.doluSaatlariYukle(ekipmanId, TarihSaatYardimcisi.gunIso(seciliTarih));
        }
    }

    private void gozlemcileriBagla() {
        viewModel.getYukleniyor().observe(this, yukleniyor -> {
            boolean aktif = Boolean.TRUE.equals(yukleniyor);
            progressDetay.setVisibility(aktif ? View.VISIBLE : View.GONE);
            btnRezervasyonYap.setEnabled(!aktif && ekipmanMusaitMi());
        });

        viewModel.getEkipman().observe(this, this::ekipmanBilgisiniGoster);

        viewModel.getDoluSaatler().observe(this, saatler -> {
            doluSaatAdapter.guncelle(saatler);
            boolean bos = saatler == null || saatler.isEmpty();
            tvDoluSaatlerBos.setVisibility(bos ? View.VISIBLE : View.GONE);
        });

        viewModel.getRezervasyonOlusturuldu().observe(this, olusturuldu -> {
            if (Boolean.TRUE.equals(olusturuldu)) {
                viewModel.doluSaatlariYukle(ekipmanId, TarihSaatYardimcisi.gunIso(seciliTarih));
            }
        });

        viewModel.getBasariMesaji().observe(this, mesaj -> {
            if (mesaj != null && !mesaj.trim().isEmpty()) {
                Toast.makeText(this, mesaj, Toast.LENGTH_SHORT).show();
            }
        });

        viewModel.getHataMesaji().observe(this, hata -> {
            if (hata != null && !hata.trim().isEmpty()) {
                Toast.makeText(this, hata, Toast.LENGTH_LONG).show();
            }
        });
    }

    private void ekipmanBilgisiniGoster(EkipmanModel model) {
        if (model == null) {
            return;
        }
        tvDetayAd.setText(model.getAd());
        tvDetayTur.setText(model.getTur());
        tvDetaySeriNo.setText(getString(R.string.seri_no_etiket, model.getSeriNo()));
        tvDetayLaboratuvar.setText(model.getLaboratuvarAd());

        String durum = model.getDurum();
        tvDetayDurum.setText(EkipmanDurumYardimcisi.gorunenAd(this, durum));
        tvDetayDurum.setTextColor(EkipmanDurumYardimcisi.durumRengi(durum));

        boolean musait = "Kullanilabilir".equals(durum);
        btnRezervasyonYap.setEnabled(musait);
        tvMusaitDegilNotu.setVisibility(musait ? View.GONE : View.VISIBLE);
    }

    private boolean ekipmanMusaitMi() {
        EkipmanModel model = viewModel.getEkipman().getValue();
        return model != null && "Kullanilabilir".equals(model.getDurum());
    }

    private void tarihSeciciGoster() {
        new DatePickerDialog(
                this,
                (view, year, month, dayOfMonth) -> {
                    seciliTarih.set(year, month, dayOfMonth);
                    btnTarihSec.setText(TarihSaatYardimcisi.gunGorunumu(seciliTarih));
                    viewModel.doluSaatlariYukle(ekipmanId, TarihSaatYardimcisi.gunIso(seciliTarih));
                },
                seciliTarih.get(Calendar.YEAR),
                seciliTarih.get(Calendar.MONTH),
                seciliTarih.get(Calendar.DAY_OF_MONTH)
        ).show();
    }

    private void saatSeciciGoster(boolean baslangicMi) {
        int varsayilanSaat = baslangicMi
                ? (baslangicSaat >= 0 ? baslangicSaat : 9)
                : (bitisSaat >= 0 ? bitisSaat : 10);
        int varsayilanDakika = baslangicMi
                ? (baslangicDakika >= 0 ? baslangicDakika : 0)
                : (bitisDakika >= 0 ? bitisDakika : 0);

        new TimePickerDialog(
                this,
                (view, hourOfDay, minute) -> {
                    String metin = TarihSaatYardimcisi.saatGorunumu(hourOfDay, minute);
                    if (baslangicMi) {
                        baslangicSaat = hourOfDay;
                        baslangicDakika = minute;
                        btnBaslangicSaat.setText(metin);
                    } else {
                        bitisSaat = hourOfDay;
                        bitisDakika = minute;
                        btnBitisSaat.setText(metin);
                    }
                },
                varsayilanSaat,
                varsayilanDakika,
                true
        ).show();
    }

    private void rezervasyonGonder() {
        if (baslangicSaat < 0 || bitisSaat < 0) {
            Toast.makeText(this, R.string.saat_seciniz_hata, Toast.LENGTH_SHORT).show();
            return;
        }
        String baslangicUtc = TarihSaatYardimcisi.yerelTarihSaatToUtcIso(seciliTarih, baslangicSaat, baslangicDakika);
        String bitisUtc = TarihSaatYardimcisi.yerelTarihSaatToUtcIso(seciliTarih, bitisSaat, bitisDakika);
        viewModel.rezervasyonYap(ekipmanId, baslangicUtc, bitisUtc);
    }
}
