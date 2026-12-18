package com.example.labtakip.model;

/**
 * Secili gune ait dolu saat araligi modeli (sozlesme: docs/mobil-sozlesme.md).
 */
public class DoluSaatModel {
    private String baslangic;
    private String bitis;

    public DoluSaatModel() {
    }

    public DoluSaatModel(String baslangic, String bitis) {
        this.baslangic = baslangic;
        this.bitis = bitis;
    }

    public String getBaslangic() {
        return baslangic;
    }

    public String getBitis() {
        return bitis;
    }
}
