package com.example.labtakip.ui.giris;

import android.content.Intent;
import android.os.Bundle;
import android.view.View;
import android.widget.ProgressBar;
import android.widget.TextView;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.lifecycle.ViewModelProvider;

import com.example.labtakip.R;
import com.example.labtakip.ui.ana.AnaActivity;
import com.example.labtakip.viewmodel.GirisViewModel;
import com.google.android.material.button.MaterialButton;
import com.google.android.material.textfield.TextInputEditText;

public class GirisActivity extends AppCompatActivity {

    private GirisViewModel viewModel;
    private TextInputEditText etEposta;
    private TextInputEditText etParola;
    private MaterialButton btnGirisYap;
    private ProgressBar progressYukleniyor;
    private TextView tvHata;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        WindowCompat.enableEdgeToEdge(getWindow());
        setContentView(R.layout.activity_giris);

        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.girisRoot), (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom);
            return insets;
        });

        viewModel = new ViewModelProvider(this).get(GirisViewModel.class);

        if (viewModel.oturumAcikMi()) {
            anaEkranaGec();
            return;
        }

        etEposta = findViewById(R.id.etEposta);
        etParola = findViewById(R.id.etParola);
        btnGirisYap = findViewById(R.id.btnGirisYap);
        progressYukleniyor = findViewById(R.id.progressYukleniyor);
        tvHata = findViewById(R.id.tvHata);

        btnGirisYap.setOnClickListener(v -> {
            String eposta = etEposta.getText() != null ? etEposta.getText().toString() : "";
            String parola = etParola.getText() != null ? etParola.getText().toString() : "";
            viewModel.girisYap(eposta, parola);
        });

        gozlemcileriBagla();
    }

    private void gozlemcileriBagla() {
        viewModel.getYukleniyor().observe(this, yukleniyor -> {
            boolean aktif = Boolean.TRUE.equals(yukleniyor);
            progressYukleniyor.setVisibility(aktif ? View.VISIBLE : View.GONE);
            btnGirisYap.setEnabled(!aktif);
        });

        viewModel.getHataMesaji().observe(this, hata -> {
            if (hata == null || hata.trim().isEmpty()) {
                tvHata.setVisibility(View.GONE);
            } else {
                tvHata.setText(hata);
                tvHata.setVisibility(View.VISIBLE);
            }
        });

        viewModel.getGirisBasarili().observe(this, basarili -> {
            if (Boolean.TRUE.equals(basarili)) {
                anaEkranaGec();
            }
        });
    }

    private void anaEkranaGec() {
        Intent intent = new Intent(this, AnaActivity.class);
        startActivity(intent);
        finish();
    }
}
