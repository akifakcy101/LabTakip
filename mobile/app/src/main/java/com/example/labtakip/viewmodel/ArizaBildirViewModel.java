package com.example.labtakip.viewmodel;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

import com.example.labtakip.model.EkipmanModel;

import java.util.Collections;
import java.util.List;

/**
 * Ariza bildirim ViewModel iskeleti (sozlesme: docs/mobil-sozlesme.md).
 * Retrofit entegrasyonu eklenecektir.
 */
public class ArizaBildirViewModel extends ViewModel {

    private final MutableLiveData<Boolean> yukleniyor = new MutableLiveData<>(false);
    private final MutableLiveData<String> hataMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<String> basariMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<List<EkipmanModel>> ekipmanSecenekleri = new MutableLiveData<>(Collections.emptyList());
    private final MutableLiveData<Boolean> bildirimGonderildi = new MutableLiveData<>(false);

    public LiveData<Boolean> getYukleniyor() {
        return yukleniyor;
    }

    public LiveData<String> getHataMesaji() {
        return hataMesaji;
    }

    public LiveData<String> getBasariMesaji() {
        return basariMesaji;
    }

    public LiveData<List<EkipmanModel>> getEkipmanSecenekleri() {
        return ekipmanSecenekleri;
    }

    public LiveData<Boolean> getBildirimGonderildi() {
        return bildirimGonderildi;
    }

    public void ekipmanlariYukle() {
        // TODO: GET /api/ekipmanlar cagrisi eklenecek
    }

    public void arizaBildir(int ekipmanId, String aciklama, String oncelik) {
        yukleniyor.setValue(true);
        hataMesaji.setValue(null);
        bildirimGonderildi.setValue(false);
        // TODO: POST /api/arizalar cagrisi eklenecek
        yukleniyor.setValue(false);
    }
}
