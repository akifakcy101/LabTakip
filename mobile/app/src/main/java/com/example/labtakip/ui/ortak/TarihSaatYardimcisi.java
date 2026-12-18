package com.example.labtakip.ui.ortak;

import java.text.ParseException;
import java.text.SimpleDateFormat;
import java.util.Calendar;
import java.util.Date;
import java.util.Locale;
import java.util.TimeZone;

/**
 * ISO-8601 UTC ve cihaz yerel saati arasinda donusum yardimcisi.
 */
public final class TarihSaatYardimcisi {

    private static final String UTC_FORMAT = "yyyy-MM-dd'T'HH:mm:ss'Z'";
    private static final String GUN_ISO_FORMAT = "yyyy-MM-dd";
    private static final String GUN_GORUNUM_FORMAT = "dd.MM.yyyy";
    private static final String SAAT_GORUNUM_FORMAT = "HH:mm";
    private static final String TARIH_SAAT_GORUNUM_FORMAT = "dd.MM.yyyy HH:mm";

    private TarihSaatYardimcisi() {
    }

    public static String bugunIso() {
        return new SimpleDateFormat(GUN_ISO_FORMAT, Locale.US).format(new Date());
    }

    public static String gunGorunumu(Calendar cal) {
        return new SimpleDateFormat(GUN_GORUNUM_FORMAT, Locale.getDefault()).format(cal.getTime());
    }

    public static String gunIso(Calendar cal) {
        return new SimpleDateFormat(GUN_ISO_FORMAT, Locale.US).format(cal.getTime());
    }

    public static String saatGorunumu(int saat, int dakika) {
        return String.format(Locale.getDefault(), "%02d:%02d", saat, dakika);
    }

    public static String yerelTarihSaatToUtcIso(Calendar gun, int saat, int dakika) {
        Calendar kopya = (Calendar) gun.clone();
        kopya.set(Calendar.HOUR_OF_DAY, saat);
        kopya.set(Calendar.MINUTE, dakika);
        kopya.set(Calendar.SECOND, 0);
        kopya.set(Calendar.MILLISECOND, 0);

        SimpleDateFormat sdf = new SimpleDateFormat(UTC_FORMAT, Locale.US);
        sdf.setTimeZone(TimeZone.getTimeZone("UTC"));
        return sdf.format(kopya.getTime());
    }

    public static String utcIsoToYerelSaat(String utcIso) {
        return utcIsoFormatla(utcIso, SAAT_GORUNUM_FORMAT);
    }

    public static String utcIsoToYerelTarihSaat(String utcIso) {
        return utcIsoFormatla(utcIso, TARIH_SAAT_GORUNUM_FORMAT);
    }

    private static String utcIsoFormatla(String utcIso, String ciktiFormati) {
        if (utcIso == null || utcIso.trim().isEmpty()) {
            return "";
        }
        try {
            SimpleDateFormat parser = new SimpleDateFormat(UTC_FORMAT, Locale.US);
            parser.setTimeZone(TimeZone.getTimeZone("UTC"));
            Date tarih = parser.parse(utcIso);
            if (tarih == null) {
                return utcIso;
            }
            SimpleDateFormat cikti = new SimpleDateFormat(ciktiFormati, Locale.getDefault());
            cikti.setTimeZone(TimeZone.getDefault());
            return cikti.format(tarih);
        } catch (ParseException e) {
            return utcIso;
        }
    }
}
