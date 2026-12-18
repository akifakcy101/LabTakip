package com.example.labtakip.viewmodel;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import com.example.labtakip.model.EkipmanModel;

import java.util.Collections;
import java.util.List;

/**
 * Ekipman listesi ViewModel iskeleti (sozlesme: docs/mobil-sozlesme.md).
 * Retrofit entegrasyonu eklenecektir.
 */
public class EkipmanListesiViewModel extends ViewModel {

    private final MutableLiveData<Boolean> yukleniyor = new MutableLiveData<>(false);
    private final MutableLiveData<String> hataMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<String> basariMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<List<EkipmanModel>> ekipmanlar = new MutableLiveData<>(Collections.emptyList());

    public LiveData<Boolean> getYukleniyor() {
        return yukleniyor;
    }

    public LiveData<String> getHataMesaji() {
        return hataMesaji;
    }

    public LiveData<String> getBasariMesaji() {
        return basariMesaji;
    }

    public LiveData<List<EkipmanModel>> getEkipmanlar() {
        return ekipmanlar;
    }

    public void ekipmanlariYukle(String ara, String durum) {
        yukleniyor.setValue(true);
        hataMesaji.setValue(null);
        // TODO: GET /api/ekipmanlar?ara=...&durum=... cagrisi eklenecek
        yukleniyor.setValue(false);
    }
}
