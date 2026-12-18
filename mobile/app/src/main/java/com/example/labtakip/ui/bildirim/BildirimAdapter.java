package com.example.labtakip.ui.bildirim;

import android.graphics.Color;
import android.graphics.Typeface;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.example.labtakip.R;
import com.example.labtakip.model.BildirimModel;
import com.example.labtakip.ui.ortak.TarihSaatYardimcisi;
import com.google.android.material.card.MaterialCardView;

import java.util.ArrayList;
import java.util.List;

public class BildirimAdapter extends RecyclerView.Adapter<BildirimAdapter.BildirimViewHolder> {

    public interface OnBildirimClickListener {
        void onBildirimClick(BildirimModel bildirim);
    }

    private final List<BildirimModel> liste = new ArrayList<>();
    private final OnBildirimClickListener listener;

    public BildirimAdapter(OnBildirimClickListener listener) {
        this.listener = listener;
    }

    public void guncelle(List<BildirimModel> yeniListe) {
        liste.clear();
        if (yeniListe != null) {
            liste.addAll(yeniListe);
        }
        notifyDataSetChanged();
    }

    @NonNull
    @Override
    public BildirimViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_bildirim, parent, false);
        return new BildirimViewHolder(view);
    }

    @Override
    public void onBindViewHolder(@NonNull BildirimViewHolder holder, int position) {
        holder.bagla(liste.get(position), listener);
    }

    @Override
    public int getItemCount() {
        return liste.size();
    }

    static class BildirimViewHolder extends RecyclerView.ViewHolder {
        private final MaterialCardView cardBildirim;
        private final View viewOkunmadiNokta;
        private final TextView tvBildirimBaslik;
        private final TextView tvBildirimTarih;
        private final TextView tvBildirimMesaj;

        BildirimViewHolder(@NonNull View itemView) {
            super(itemView);
            cardBildirim = itemView.findViewById(R.id.cardBildirim);
            viewOkunmadiNokta = itemView.findViewById(R.id.viewOkunmadiNokta);
            tvBildirimBaslik = itemView.findViewById(R.id.tvBildirimBaslik);
            tvBildirimTarih = itemView.findViewById(R.id.tvBildirimTarih);
            tvBildirimMesaj = itemView.findViewById(R.id.tvBildirimMesaj);
        }

        void bagla(BildirimModel item, OnBildirimClickListener listener) {
            tvBildirimBaslik.setText(item.getBaslik());
            tvBildirimMesaj.setText(item.getMesaj());
            tvBildirimTarih.setText(TarihSaatYardimcisi.utcIsoToYerelTarihSaat(item.getOlusturulmaTarihi()));

            boolean okunmadi = !item.isOkundu();
            viewOkunmadiNokta.setVisibility(okunmadi ? View.VISIBLE : View.GONE);
            tvBildirimBaslik.setTypeface(null, okunmadi ? Typeface.BOLD : Typeface.NORMAL);
            cardBildirim.setCardBackgroundColor(okunmadi
                    ? Color.parseColor("#EEF4FF")
                    : Color.WHITE);

            itemView.setOnClickListener(v -> {
                if (listener != null) {
                    listener.onBildirimClick(item);
                }
            });
        }
    }
}
