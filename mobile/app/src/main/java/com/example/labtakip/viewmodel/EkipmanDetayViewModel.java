package com.example.labtakip.viewmodel;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import com.example.labtakip.model.DoluSaatModel;
import com.example.labtakip.model.EkipmanModel;

import java.util.Collections;
import java.util.List;

/**
 * Ekipman detay ve rezervasyon ViewModel iskeleti (sozlesme: docs/mobil-sozlesme.md).
 * Retrofit entegrasyonu eklenecektir.
 */
public class EkipmanDetayViewModel extends ViewModel {

    private final MutableLiveData<Boolean> yukleniyor = new MutableLiveData<>(false);
    private final MutableLiveData<String> hataMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<String> basariMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<EkipmanModel> ekipman = new MutableLiveData<>(null);
    private final MutableLiveData<List<DoluSaatModel>> doluSaatler = new MutableLiveData<>(Collections.emptyList());
    private final MutableLiveData<Boolean> rezervasyonOlusturuldu = new MutableLiveData<>(false);

    public LiveData<Boolean> getYukleniyor() {
        return yukleniyor;
    }

    public LiveData<String> getHataMesaji() {
        return hataMesaji;
    }

    public LiveData<String> getBasariMesaji() {
        return basariMesaji;
    }

    public LiveData<EkipmanModel> getEkipman() {
        return ekipman;
    }

    public LiveData<List<DoluSaatModel>> getDoluSaatler() {
        return doluSaatler;
    }

    public LiveData<Boolean> getRezervasyonOlusturuldu() {
        return rezervasyonOlusturuldu;
    }

    public void detayYukle(int ekipmanId) {
        yukleniyor.setValue(true);
        hataMesaji.setValue(null);
        // TODO: GET /api/ekipmanlar/{id} cagrisi eklenecek
        yukleniyor.setValue(false);
    }

    public void doluSaatlariYukle(int ekipmanId, String gunIso) {
        hataMesaji.setValue(null);
        // TODO: GET /api/ekipmanlar/{id}/rezervasyonlar?gun=YYYY-MM-DD cagrisi eklenecek
    }

    public void rezervasyonYap(int ekipmanId, String baslangicUtc, String bitisUtc) {
        yukleniyor.setValue(true);
        hataMesaji.setValue(null);
        rezervasyonOlusturuldu.setValue(false);
        // TODO: POST /api/rezervasyonlar cagrisi eklenecek (409 Conflict -> hataMesaji)
        yukleniyor.setValue(false);
    }
}
