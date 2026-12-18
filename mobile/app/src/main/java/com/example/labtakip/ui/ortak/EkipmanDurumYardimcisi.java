package com.example.labtakip.ui.ortak;

import android.content.Context;
import android.graphics.Color;

import com.example.labtakip.R;

/**
 * Ekipman durum metni ve renk esleme yardimcisi.
 */
public final class EkipmanDurumYardimcisi {

    private EkipmanDurumYardimcisi() {
    }

    public static String gorunenAd(Context context, String durum) {
        if (durum == null) {
            return "";
        }
        switch (durum) {
            case "Kullanilabilir":
                return context.getString(R.string.durum_kullanilabilir);
            case "Arizali":
                return context.getString(R.string.durum_arizali);
            case "Bakimda":
                return context.getString(R.string.durum_bakimda);
            case "KullanimDisi":
                return context.getString(R.string.durum_kullanim_disi);
            default:
                return durum;
        }
    }

    public static int durumRengi(String durum) {
        if (durum == null) {
            return Color.GRAY;
        }
        switch (durum) {
            case "Kullanilabilir":
                return Color.parseColor("#2E7D32");
            case "Arizali":
                return Color.parseColor("#C62828");
            case "Bakimda":
                return Color.parseColor("#EF6C00");
            case "KullanimDisi":
                return Color.parseColor("#616161");
            default:
                return Color.GRAY;
        }
    }
}
