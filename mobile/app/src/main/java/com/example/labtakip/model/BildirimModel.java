package com.example.labtakip.model;

/**
 * Bildirim modeli (sozlesme: docs/mobil-sozlesme.md).
 */
public class BildirimModel {
    private int id;
    private String baslik;
    private String mesaj;
    private String olusturulmaTarihi;
    private boolean okundu;

    public BildirimModel() {
    }

    public BildirimModel(int id, String baslik, String mesaj, String olusturulmaTarihi, boolean okundu) {
        this.id = id;
        this.baslik = baslik;
        this.mesaj = mesaj;
        this.olusturulmaTarihi = olusturulmaTarihi;
        this.okundu = okundu;
    }

    public int getId() {
        return id;
    }

    public String getBaslik() {
        return baslik;
    }

    public String getMesaj() {
        return mesaj;
    }

    public String getOlusturulmaTarihi() {
        return olusturulmaTarihi;
    }

    public boolean isOkundu() {
        return okundu;
    }
}
