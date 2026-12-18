package com.example.labtakip.model;

/**
 * Rezervasyon modeli (sozlesme: docs/mobil-sozlesme.md).
 */
public class RezervasyonModel {
    private int id;
    private int ekipmanId;
    private String ekipmanAd;
    private String baslangic;
    private String bitis;
    private String durum;

    public RezervasyonModel() {
    }

    public RezervasyonModel(int id, int ekipmanId, String ekipmanAd, String baslangic, String bitis, String durum) {
        this.id = id;
        this.ekipmanId = ekipmanId;
        this.ekipmanAd = ekipmanAd;
        this.baslangic = baslangic;
        this.bitis = bitis;
        this.durum = durum;
    }

    public int getId() {
        return id;
    }

    public int getEkipmanId() {
        return ekipmanId;
    }

    public String getEkipmanAd() {
        return ekipmanAd;
    }

    public String getBaslangic() {
        return baslangic;
    }

    public String getBitis() {
        return bitis;
    }

    public String getDurum() {
        return durum;
    }
}
