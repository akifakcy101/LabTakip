package com.example.labtakip.model;

/**
 * Ekipman ozet/detay modeli (sozlesme: docs/mobil-sozlesme.md).
 */
public class EkipmanModel {
    private int id;
    private String ad;
    private String tur;
    private String seriNo;
    private String laboratuvarAd;
    private String durum;

    public EkipmanModel() {
    }

    public EkipmanModel(int id, String ad, String tur, String seriNo, String laboratuvarAd, String durum) {
        this.id = id;
        this.ad = ad;
        this.tur = tur;
        this.seriNo = seriNo;
        this.laboratuvarAd = laboratuvarAd;
        this.durum = durum;
    }

    public int getId() {
        return id;
    }

    public String getAd() {
        return ad;
    }

    public String getTur() {
        return tur;
    }

    public String getSeriNo() {
        return seriNo;
    }

    public String getLaboratuvarAd() {
        return laboratuvarAd;
    }

    public String getDurum() {
        return durum;
    }
}
