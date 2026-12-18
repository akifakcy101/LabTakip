package com.example.labtakip.ui.rezervasyon;

import android.os.Bundle;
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
import com.example.labtakip.viewmodel.RezervasyonlarimViewModel;

public class RezervasyonlarimFragment extends Fragment {

    private RezervasyonlarimViewModel viewModel;
    private SwipeRefreshLayout swipeYenile;
    private RecyclerView rvRezervasyonlar;
    private TextView tvBosListe;
    private RezervasyonAdapter adapter;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_rezervasyonlarim, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        viewModel = new ViewModelProvider(this).get(RezervasyonlarimViewModel.class);

        swipeYenile = view.findViewById(R.id.swipeYenile);
        rvRezervasyonlar = view.findViewById(R.id.rvRezervasyonlar);
        tvBosListe = view.findViewById(R.id.tvBosListe);

        adapter = new RezervasyonAdapter(new RezervasyonAdapter.OnRezervasyonIslemListener() {
            @Override
            public void onTeslimAl(int id) {
                viewModel.teslimAl(id);
            }

            @Override
            public void onIadeEt(int id) {
                viewModel.iadeEt(id);
            }

            @Override
            public void onIptalEt(int id) {
                viewModel.iptalEt(id);
            }
        });

        rvRezervasyonlar.setLayoutManager(new LinearLayoutManager(requireContext()));
        rvRezervasyonlar.setAdapter(adapter);

        swipeYenile.setOnRefreshListener(() -> viewModel.yukle());

        gozlemcileriBagla();
        viewModel.yukle();
    }

    private void gozlemcileriBagla() {
        viewModel.getYukleniyor().observe(getViewLifecycleOwner(), yukleniyor ->
                swipeYenile.setRefreshing(Boolean.TRUE.equals(yukleniyor)));

        viewModel.getRezervasyonlar().observe(getViewLifecycleOwner(), liste -> {
            adapter.guncelle(liste);
            boolean bos = liste == null || liste.isEmpty();
            tvBosListe.setVisibility(bos ? View.VISIBLE : View.GONE);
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
}
