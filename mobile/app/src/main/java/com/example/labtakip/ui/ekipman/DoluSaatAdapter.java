package com.example.labtakip.ui.ekipman;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.example.labtakip.R;
import com.example.labtakip.model.DoluSaatModel;
import com.example.labtakip.ui.ortak.TarihSaatYardimcisi;
import com.google.android.material.chip.Chip;

import java.util.ArrayList;
import java.util.List;

public class DoluSaatAdapter extends RecyclerView.Adapter<DoluSaatAdapter.DoluSaatViewHolder> {

    private final List<DoluSaatModel> liste = new ArrayList<>();

    public void guncelle(List<DoluSaatModel> yeniListe) {
        liste.clear();
        if (yeniListe != null) {
            liste.addAll(yeniListe);
        }
        notifyDataSetChanged();
    }

    @NonNull
    @Override
    public DoluSaatViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_dolu_saat, parent, false);
        return new DoluSaatViewHolder(view);
    }

    @Override
    public void onBindViewHolder(@NonNull DoluSaatViewHolder holder, int position) {
        DoluSaatModel item = liste.get(position);
        String baslangic = TarihSaatYardimcisi.utcIsoToYerelSaat(item.getBaslangic());
        String bitis = TarihSaatYardimcisi.utcIsoToYerelSaat(item.getBitis());
        holder.chipDoluSaat.setText(
                holder.itemView.getContext().getString(R.string.saat_araligi_format, baslangic, bitis));
    }

    @Override
    public int getItemCount() {
        return liste.size();
    }

    static class DoluSaatViewHolder extends RecyclerView.ViewHolder {
        final Chip chipDoluSaat;

        DoluSaatViewHolder(@NonNull View itemView) {
            super(itemView);
            chipDoluSaat = itemView.findViewById(R.id.chipDoluSaat);
        }
    }
}
