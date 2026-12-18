package com.example.labtakip.viewmodel;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import com.example.labtakip.model.BildirimModel;

import java.util.Collections;
import java.util.List;

/**
 * Bildirimler ViewModel iskeleti (sozlesme: docs/mobil-sozlesme.md).
 * Retrofit entegrasyonu eklenecektir.
 */
public class BildirimlerViewModel extends ViewModel {

    private final MutableLiveData<Boolean> yukleniyor = new MutableLiveData<>(false);
    private final MutableLiveData<String> hataMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<String> basariMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<List<BildirimModel>> bildirimler = new MutableLiveData<>(Collections.emptyList());

    public LiveData<Boolean> getYukleniyor() {
        return yukleniyor;
    }

    public LiveData<String> getHataMesaji() {
        return hataMesaji;
    }

    public LiveData<String> getBasariMesaji() {
        return basariMesaji;
    }

    public LiveData<List<BildirimModel>> getBildirimler() {
        return bildirimler;
    }

    public void yukle() {
        yukleniyor.setValue(true);
        hataMesaji.setValue(null);
        // TODO: GET /api/bildirimler cagrisi eklenecek
        yukleniyor.setValue(false);
    }

    public void okunduIsaretle(int id) {
        // TODO: POST /api/bildirimler/{id}/okundu cagrisi ve liste guncelleme
    }
}
