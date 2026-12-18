package com.example.labtakip.ui.ekipman;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.example.labtakip.R;
import com.example.labtakip.model.EkipmanModel;
import com.example.labtakip.ui.ortak.EkipmanDurumYardimcisi;

import java.util.ArrayList;
import java.util.List;

public class EkipmanAdapter extends RecyclerView.Adapter<EkipmanAdapter.EkipmanViewHolder> {

    public interface OnEkipmanClickListener {
        void onEkipmanClick(EkipmanModel ekipman);
    }

    private final List<EkipmanModel> liste = new ArrayList<>();
    private final OnEkipmanClickListener listener;

    public EkipmanAdapter(OnEkipmanClickListener listener) {
        this.listener = listener;
    }

    public void guncelle(List<EkipmanModel> yeniListe) {
        liste.clear();
        if (yeniListe != null) {
            liste.addAll(yeniListe);
        }
        notifyDataSetChanged();
    }

    @NonNull
    @Override
    public EkipmanViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_ekipman, parent, false);
        return new EkipmanViewHolder(view);
    }

    @Override
    public void onBindViewHolder(@NonNull EkipmanViewHolder holder, int position) {
        EkipmanModel item = liste.get(position);
        holder.bagla(item, listener);
    }

    @Override
    public int getItemCount() {
        return liste.size();
    }

    static class EkipmanViewHolder extends RecyclerView.ViewHolder {
        private final TextView tvEkipmanAd;
        private final TextView tvEkipmanDurum;
        private final TextView tvEkipmanTur;
        private final TextView tvEkipmanSeriNo;
        private final TextView tvLaboratuvarAd;

        EkipmanViewHolder(@NonNull View itemView) {
            super(itemView);
            tvEkipmanAd = itemView.findViewById(R.id.tvEkipmanAd);
            tvEkipmanDurum = itemView.findViewById(R.id.tvEkipmanDurum);
            tvEkipmanTur = itemView.findViewById(R.id.tvEkipmanTur);
            tvEkipmanSeriNo = itemView.findViewById(R.id.tvEkipmanSeriNo);
            tvLaboratuvarAd = itemView.findViewById(R.id.tvLaboratuvarAd);
        }

        void bagla(EkipmanModel item, OnEkipmanClickListener listener) {
            tvEkipmanAd.setText(item.getAd());
            tvEkipmanTur.setText(item.getTur());
            tvEkipmanSeriNo.setText(itemView.getContext().getString(R.string.seri_no_etiket, item.getSeriNo()));
            tvLaboratuvarAd.setText(item.getLaboratuvarAd());

            String durum = item.getDurum();
            tvEkipmanDurum.setText(EkipmanDurumYardimcisi.gorunenAd(itemView.getContext(), durum));
            tvEkipmanDurum.setTextColor(EkipmanDurumYardimcisi.durumRengi(durum));

            itemView.setOnClickListener(v -> {
                if (listener != null) {
                    listener.onEkipmanClick(item);
                }
            });
        }
    }
}
