package com.example.labtakip.viewmodel;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import com.example.labtakip.model.RezervasyonModel;

import java.util.Collections;
import java.util.List;

/**
 * Rezervasyonlarim ViewModel iskeleti (sozlesme: docs/mobil-sozlesme.md).
 * Retrofit entegrasyonu eklenecektir.
 */
public class RezervasyonlarimViewModel extends ViewModel {

    private final MutableLiveData<Boolean> yukleniyor = new MutableLiveData<>(false);
    private final MutableLiveData<String> hataMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<String> basariMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<List<RezervasyonModel>> rezervasyonlar = new MutableLiveData<>(Collections.emptyList());

    public LiveData<Boolean> getYukleniyor() {
        return yukleniyor;
    }

    public LiveData<String> getHataMesaji() {
        return hataMesaji;
    }

    public LiveData<String> getBasariMesaji() {
        return basariMesaji;
    }

    public LiveData<List<RezervasyonModel>> getRezervasyonlar() {
        return rezervasyonlar;
    }

    public void yukle() {
        yukleniyor.setValue(true);
        hataMesaji.setValue(null);
        // TODO: GET /api/rezervasyonlar/benim cagrisi eklenecek
        yukleniyor.setValue(false);
    }

    public void teslimAl(int id) {
        // TODO: POST /api/rezervasyonlar/{id}/teslim-al cagrisi ve liste yenileme
    }

    public void iadeEt(int id) {
        // TODO: POST /api/rezervasyonlar/{id}/iade cagrisi ve liste yenileme
    }

    public void iptalEt(int id) {
        // TODO: POST /api/rezervasyonlar/{id}/iptal cagrisi ve liste yenileme
    }
}
