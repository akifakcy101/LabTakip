package com.example.labtakip.ui.ana;

import android.content.Intent;
import android.os.Bundle;
import android.view.MenuItem;

import androidx.annotation.StringRes;
import androidx.appcompat.app.AlertDialog;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;

import com.example.labtakip.R;
import com.example.labtakip.ui.ariza.ArizaBildirFragment;
import com.example.labtakip.ui.bildirim.BildirimlerFragment;
import com.example.labtakip.ui.ekipman.EkipmanListesiFragment;
import com.example.labtakip.ui.giris.GirisActivity;
import com.example.labtakip.ui.rezervasyon.RezervasyonlarimFragment;
import com.example.labtakip.viewmodel.GirisViewModel;
import com.google.android.material.appbar.MaterialToolbar;
import com.google.android.material.bottomnavigation.BottomNavigationView;

public class AnaActivity extends AppCompatActivity {

    private MaterialToolbar toolbarAna;
    private BottomNavigationView bottomNavAna;
    private GirisViewModel girisViewModel;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        WindowCompat.enableEdgeToEdge(getWindow());
        setContentView(R.layout.activity_ana);

        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.anaRoot), (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, 0);
            return insets;
        });

        girisViewModel = new ViewModelProvider(this).get(GirisViewModel.class);
        toolbarAna = findViewById(R.id.toolbarAna);
        bottomNavAna = findViewById(R.id.bottomNavAna);

        toolbarAna.setOnMenuItemClickListener(this::ustMenuTiklandi);
        bottomNavAna.setOnItemSelectedListener(this::altSekmeSecildi);

        if (savedInstanceState == null) {
            bottomNavAna.setSelectedItemId(R.id.nav_ekipmanlar);
        }
    }

    private boolean ustMenuTiklandi(MenuItem item) {
        if (item.getItemId() == R.id.menu_cikis) {
            cikisOnayiGoster();
            return true;
        }
        return false;
    }

    private boolean altSekmeSecildi(MenuItem item) {
        int id = item.getItemId();
        if (id == R.id.nav_ekipmanlar) {
            sekmeGoster(new EkipmanListesiFragment(), R.string.nav_ekipmanlar);
            return true;
        } else if (id == R.id.nav_rezervasyonlar) {
            sekmeGoster(new RezervasyonlarimFragment(), R.string.nav_rezervasyonlar);
            return true;
        } else if (id == R.id.nav_ariza_bildir) {
            sekmeGoster(new ArizaBildirFragment(), R.string.nav_ariza_bildir);
            return true;
        } else if (id == R.id.nav_bildirimler) {
            sekmeGoster(new BildirimlerFragment(), R.string.nav_bildirimler);
            return true;
        }
        return false;
    }

    private void sekmeGoster(Fragment fragment, @StringRes int baslikResId) {
        toolbarAna.setTitle(baslikResId);
        getSupportFragmentManager()
                .beginTransaction()
                .replace(R.id.anaFragmentContainer, fragment)
                .commit();
    }

    private void cikisOnayiGoster() {
        new AlertDialog.Builder(this)
                .setTitle(R.string.cikis_onay_baslik)
                .setMessage(R.string.cikis_onay_mesaj)
                .setPositiveButton(R.string.evet, (dialog, which) -> cikisYap())
                .setNegativeButton(R.string.iptal, null)
                .show();
    }

    private void cikisYap() {
        girisViewModel.cikisYap();
        Intent intent = new Intent(this, GirisActivity.class);
        intent.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TASK);
        startActivity(intent);
        finish();
    }
}
