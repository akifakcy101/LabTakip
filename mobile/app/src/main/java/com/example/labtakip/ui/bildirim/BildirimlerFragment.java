package com.example.labtakip.ui.bildirim;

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
import com.example.labtakip.viewmodel.BildirimlerViewModel;

public class BildirimlerFragment extends Fragment {

    private BildirimlerViewModel viewModel;
    private SwipeRefreshLayout swipeYenile;
    private RecyclerView rvBildirimler;
    private TextView tvBosListe;
    private BildirimAdapter adapter;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        return inflater.inflate(R.layout.fragment_bildirimler, container, false);
    }

    @Override
    public void onViewCreated(@NonNull View view, @Nullable Bundle savedInstanceState) {
        super.onViewCreated(view, savedInstanceState);

        viewModel = new ViewModelProvider(this).get(BildirimlerViewModel.class);

        swipeYenile = view.findViewById(R.id.swipeYenile);
        rvBildirimler = view.findViewById(R.id.rvBildirimler);
        tvBosListe = view.findViewById(R.id.tvBosListe);

        adapter = new BildirimAdapter(bildirim -> {
            if (!bildirim.isOkundu()) {
                viewModel.okunduIsaretle(bildirim.getId());
            }
        });

        rvBildirimler.setLayoutManager(new LinearLayoutManager(requireContext()));
        rvBildirimler.setAdapter(adapter);

        swipeYenile.setOnRefreshListener(() -> viewModel.yukle());

        gozlemcileriBagla();
        viewModel.yukle();
    }

    private void gozlemcileriBagla() {
        viewModel.getYukleniyor().observe(getViewLifecycleOwner(), yukleniyor ->
                swipeYenile.setRefreshing(Boolean.TRUE.equals(yukleniyor)));

        viewModel.getBildirimler().observe(getViewLifecycleOwner(), liste -> {
            adapter.guncelle(liste);
            boolean bos = liste == null || liste.isEmpty();
            tvBosListe.setVisibility(bos ? View.VISIBLE : View.GONE);
        });

        viewModel.getHataMesaji().observe(getViewLifecycleOwner(), hata -> {
            if (hata != null && !hata.trim().isEmpty()) {
                Toast.makeText(requireContext(), hata, Toast.LENGTH_SHORT).show();
            }
        });
    }
}
