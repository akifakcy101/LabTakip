package com.example.labtakip.ui.ariza;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.ProgressBar;
import android.widget.RadioGroup;
import android.widget.Spinner;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;

import com.example.labtakip.R;
import com.example.labtakip.model.EkipmanModel;
import com.example.labtakip.viewmodel.ArizaBildirViewModel;
import com.google.android.material.button.MaterialButton;
import com.google.android.material.textfield.TextInputEditText;

import java.util.ArrayList;
import java.util.List;

public class ArizaBildirFragment extends Fragment {

    private ArizaBildirViewModel viewModel;
    private Spinner spEkipman;
    private RadioGroup rgOncelik;
    private TextInputEditText etAciklama;
    private MaterialButton btnGonder;
    private ProgressBar progressAriza;

    private final List<EkipmanModel> ekipmanlar = new ArrayList<>();

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_ariza_bildir, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        viewModel = new ViewModelProvider(this).get(ArizaBildirViewModel.class);

        spEkipman = view.findViewById(R.id.spEkipman);
        rgOncelik = view.findViewById(R.id.rgOncelik);
        etAciklama = view.findViewById(R.id.etAciklama);
        btnGonder = view.findViewById(R.id.btnGonder);
        progressAriza = view.findViewById(R.id.progressAriza);

        btnGonder.setOnClickListener(v -> gonder());

        gozlemcileriBagla();
        viewModel.ekipmanlariYukle();
    }

    private void gozlemcileriBagla() {
        viewModel.getYukleniyor().observe(getViewLifecycleOwner(), yukleniyor -> {
            boolean aktif = Boolean.TRUE.equals(yukleniyor);
            progressAriza.setVisibility(aktif ? View.VISIBLE : View.GONE);
            btnGonder.setEnabled(!aktif);
        });

        viewModel.getEkipmanSecenekleri().observe(getViewLifecycleOwner(), liste -> {
            ekipmanlar.clear();
            List<String> adlar = new ArrayList<>();
            if (liste != null) {
                ekipmanlar.addAll(liste);
                for (EkipmanModel e : liste) {
                    adlar.add(e.getAd() + " (" + e.getSeriNo() + ")");
                }
            }
            ArrayAdapter<String> adapter = new ArrayAdapter<>(
                    requireContext(),
                    android.R.layout.simple_spinner_item,
                    adlar
            );
            adapter.setDropDownViewResource(android.R.layout.simple_spinner_dropdown_item);
            spEkipman.setAdapter(adapter);
        });

        viewModel.getBildirimGonderildi().observe(getViewLifecycleOwner(), gonderildi -> {
            if (Boolean.TRUE.equals(gonderildi)) {
                etAciklama.setText("");
                rgOncelik.check(R.id.rbOrta);
            }
        });

        viewModel.getBasariMesaji().observe(getViewLifecycleOwner(), mesaj -> {
            if (mesaj != null && !mesaj.trim().isEmpty()) {
                Toast.makeText(requireContext(), mesaj, Toast.LENGTH_SHORT).show();
            }
        });

        viewModel.getHataMesaji().observe(getViewLifecycleOwner(), hata -> {
            if (hata != null && !hata.trim().isEmpty()) {
                Toast.makeText(requireContext(), hata, Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void gonder() {
        int seciliIndeks = spEkipman.getSelectedItemPosition();
        String aciklama = etAciklama.getText() != null ? etAciklama.getText().toString().trim() : "";

        if (seciliIndeks < 0 || seciliIndeks >= ekipmanlar.size() || aciklama.isEmpty()) {
            Toast.makeText(requireContext(), R.string.ariza_alan_hata, Toast.LENGTH_SHORT).show();
            return;
        }

        int ekipmanId = ekipmanlar.get(seciliIndeks).getId();
        String oncelik = seciliOncelik();
        viewModel.arizaBildir(ekipmanId, aciklama, oncelik);
    }

    private String seciliOncelik() {
        int id = rgOncelik.getCheckedRadioButtonId();
        if (id == R.id.rbDusuk) {
            return "Dusuk";
        } else if (id == R.id.rbKritik) {
            return "Kritik";
        }
        return "Orta";
    }
}
