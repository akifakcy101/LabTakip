package com.example.labtakip.ui.ekipman;

import android.content.Intent;
import android.os.Bundle;
import android.text.Editable;
import android.text.TextWatcher;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;
import androidx.lifecycle.ViewModelProvider;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;
import androidx.swiperefreshlayout.widget.SwipeRefreshLayout;

import com.example.labtakip.R;
import com.example.labtakip.viewmodel.EkipmanListesiViewModel;
import com.google.android.material.chip.ChipGroup;
import com.google.android.material.textfield.TextInputEditText;

public class EkipmanListesiFragment extends Fragment {

    private EkipmanListesiViewModel viewModel;
    private TextInputEditText etAra;
    private ChipGroup chipGrupDurum;
    private SwipeRefreshLayout swipeYenile;
    private RecyclerView rvEkipmanlar;
    private TextView tvBosListe;
    private EkipmanAdapter adapter;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_ekipman_listesi, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        viewModel = new ViewModelProvider(this).get(EkipmanListesiViewModel.class);

        etAra = view.findViewById(R.id.etAra);
        chipGrupDurum = view.findViewById(R.id.chipGrupDurum);
        swipeYenile = view.findViewById(R.id.swipeYenile);
        rvEkipmanlar = view.findViewById(R.id.rvEkipmanlar);
        tvBosListe = view.findViewById(R.id.tvBosListe);

        adapter = new EkipmanAdapter(ekipman -> {
            Intent intent = new Intent(requireContext(), EkipmanDetayActivity.class);
            intent.putExtra(EkipmanDetayActivity.EXTRA_EKIPMAN_ID, ekipman.getId());
            startActivity(intent);
        });

        rvEkipmanlar.setLayoutManager(new LinearLayoutManager(requireContext()));
        rvEkipmanlar.setAdapter(adapter);

        swipeYenile.setOnRefreshListener(this::listeyiYukle);

        chipGrupDurum.setOnCheckedStateChangeListener((group, checkedIds) -> listeyiYukle());

        etAra.addTextChangedListener(new TextWatcher() {
            @Override
            public void beforeTextChanged(CharSequence s, int start, int count, int after) {
            }

            @Override
            public void onTextChanged(CharSequence s, int start, int before, int count) {
            }

            @Override
            public void afterTextChanged(Editable s) {
                listeyiYukle();
            }
        });

        gozlemcileriBagla();
        listeyiYukle();
    }

    private void gozlemcileriBagla() {
        viewModel.getYukleniyor().observe(getViewLifecycleOwner(), yukleniyor ->
                swipeYenile.setRefreshing(Boolean.TRUE.equals(yukleniyor)));

        viewModel.getEkipmanlar().observe(getViewLifecycleOwner(), ekipmanlar -> {
            adapter.guncelle(ekipmanlar);
            boolean bos = ekipmanlar == null || ekipmanlar.isEmpty();
            tvBosListe.setVisibility(bos ? View.VISIBLE : View.GONE);
        });

        viewModel.getHataMesaji().observe(getViewLifecycleOwner(), hata -> {
            if (hata != null && !hata.trim().isEmpty()) {
                Toast.makeText(requireContext(), hata, Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void listeyiYukle() {
        String ara = etAra.getText() != null ? etAra.getText().toString().trim() : "";
        String durum = seciliDurum();
        viewModel.ekipmanlariYukle(ara, durum);
    }

    @Nullable
    private String seciliDurum() {
        int id = chipGrupDurum.getCheckedChipId();
        if (id == R.id.chipKullanilabilir) {
            return "Kullanilabilir";
        } else if (id == R.id.chipArizali) {
            return "Arizali";
        } else if (id == R.id.chipBakimda) {
            return "Bakimda";
        }
        return null;
    }
}
