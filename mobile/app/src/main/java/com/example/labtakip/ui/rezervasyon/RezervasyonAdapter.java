package com.example.labtakip.ui.rezervasyon;

import android.content.Context;
import android.graphics.Color;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.LinearLayout;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.example.labtakip.R;
import com.example.labtakip.model.RezervasyonModel;
import com.example.labtakip.ui.ortak.TarihSaatYardimcisi;
import com.google.android.material.button.MaterialButton;

import java.util.ArrayList;
import java.util.List;

public class RezervasyonAdapter extends RecyclerView.Adapter<RezervasyonAdapter.RezervasyonViewHolder> {

    public interface OnRezervasyonIslemListener {
        void onTeslimAl(int id);
        void onIadeEt(int id);
        void onIptalEt(int id);
    }

    private final List<RezervasyonModel> liste = new ArrayList<>();
    private final OnRezervasyonIslemListener listener;

    public RezervasyonAdapter(OnRezervasyonIslemListener listener) {
        this.listener = listener;
    }

    public void guncelle(List<RezervasyonModel> yeniListe) {
        liste.clear();
        if (yeniListe != null) {
            liste.addAll(yeniListe);
        }
        notifyDataSetChanged();
    }

    @NonNull
    @Override
    public RezervasyonViewHolder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View view = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_rezervasyon, parent, false);
        return new RezervasyonViewHolder(view);
    }

    @Override
    public void onBindViewHolder(@NonNull RezervasyonViewHolder holder, int position) {
        holder.bagla(liste.get(position), listener);
    }

    @Override
    public int getItemCount() {
        return liste.size();
    }

    static class RezervasyonViewHolder extends RecyclerView.ViewHolder {
        private final TextView tvRezervasyonEkipman;
        private final TextView tvRezervasyonDurum;
        private final TextView tvRezervasyonAralik;
        private final LinearLayout layoutIslemler;
        private final MaterialButton btnTeslimAl;
        private final MaterialButton btnIadeEt;
        private final MaterialButton btnIptal;

        RezervasyonViewHolder(@NonNull View itemView) {
            super(itemView);
            tvRezervasyonEkipman = itemView.findViewById(R.id.tvRezervasyonEkipman);
            tvRezervasyonDurum = itemView.findViewById(R.id.tvRezervasyonDurum);
            tvRezervasyonAralik = itemView.findViewById(R.id.tvRezervasyonAralik);
            layoutIslemler = itemView.findViewById(R.id.layoutIslemler);
            btnTeslimAl = itemView.findViewById(R.id.btnTeslimAl);
            btnIadeEt = itemView.findViewById(R.id.btnIadeEt);
            btnIptal = itemView.findViewById(R.id.btnIptal);
        }

        void bagla(RezervasyonModel item, OnRezervasyonIslemListener listener) {
            Context context = itemView.getContext();
            tvRezervasyonEkipman.setText(item.getEkipmanAd());

            String baslangic = TarihSaatYardimcisi.utcIsoToYerelTarihSaat(item.getBaslangic());
            String bitis = TarihSaatYardimcisi.utcIsoToYerelSaat(item.getBitis());
            tvRezervasyonAralik.setText(context.getString(R.string.saat_araligi_format, baslangic, bitis));

            String durum = item.getDurum();
            tvRezervasyonDurum.setText(durumMetni(context, durum));
            tvRezervasyonDurum.setTextColor(durumRengi(durum));

            boolean aktif = "Aktif".equals(durum);
            boolean teslimAlindi = "TeslimAlindi".equals(durum);

            btnTeslimAl.setVisibility(aktif ? View.VISIBLE : View.GONE);
            btnIptal.setVisibility(aktif ? View.VISIBLE : View.GONE);
            btnIadeEt.setVisibility(teslimAlindi ? View.VISIBLE : View.GONE);
            layoutIslemler.setVisibility((aktif || teslimAlindi) ? View.VISIBLE : View.GONE);

            btnTeslimAl.setOnClickListener(v -> {
                if (listener != null) listener.onTeslimAl(item.getId());
            });
            btnIadeEt.setOnClickListener(v -> {
                if (listener != null) listener.onIadeEt(item.getId());
            });
            btnIptal.setOnClickListener(v -> {
                if (listener != null) listener.onIptalEt(item.getId());
            });
        }

        private static String durumMetni(Context context, String durum) {
            if (durum == null) return "";
            switch (durum) {
                case "Aktif":
                    return context.getString(R.string.rezervasyon_durum_aktif);
                case "TeslimAlindi":
                    return context.getString(R.string.rezervasyon_durum_teslim_alindi);
                case "IadeEdildi":
                    return context.getString(R.string.rezervasyon_durum_iade_edildi);
                case "IptalEdildi":
                    return context.getString(R.string.rezervasyon_durum_iptal_edildi);
                default:
                    return durum;
            }
        }

        private static int durumRengi(String durum) {
            if (durum == null) return Color.GRAY;
            switch (durum) {
                case "Aktif":
                    return Color.parseColor("#1565C0");
                case "TeslimAlindi":
                    return Color.parseColor("#2E7D32");
                case "IadeEdildi":
                    return Color.parseColor("#616161");
                case "IptalEdildi":
                    return Color.parseColor("#C62828");
                default:
                    return Color.GRAY;
            }
        }
    }
}
