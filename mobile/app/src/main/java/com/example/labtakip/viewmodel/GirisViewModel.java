package com.example.labtakip.viewmodel;

import androidx.lifecycle.LiveData;
import androidx.lifecycle.MutableLiveData;
import androidx.lifecycle.ViewModel;

/**
 * Giris ekrani ViewModel iskeleti (sozlesme: docs/mobil-sozlesme.md).
 * Retrofit ve oturum yonetimi entegrasyonu eklenecektir.
 */
public class GirisViewModel extends ViewModel {

    private final MutableLiveData<Boolean> yukleniyor = new MutableLiveData<>(false);
    private final MutableLiveData<String> hataMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<String> basariMesaji = new MutableLiveData<>(null);
    private final MutableLiveData<Boolean> girisBasarili = new MutableLiveData<>(false);

    public LiveData<Boolean> getYukleniyor() {
        return yukleniyor;
    }

    public LiveData<String> getHataMesaji() {
        return hataMesaji;
    }

    public LiveData<String> getBasariMesaji() {
        return basariMesaji;
    }

    public LiveData<Boolean> getGirisBasarili() {
        return girisBasarili;
    }

    public boolean oturumAcikMi() {
        // TODO: Kayitli JWT kontrolu eklenecek
        return false;
    }

    public void girisYap(String eposta, String parola) {
        if (eposta == null || eposta.trim().isEmpty() || parola == null || parola.trim().isEmpty()) {
            hataMesaji.setValue("E-posta ve parola alanları boş bırakılamaz.");
            return;
        }
        hataMesaji.setValue(null);
        // TODO: POST /api/auth/giris ve POST /api/cihaz-token cagrilari eklenecek
        girisBasarili.setValue(true);
    }

    public void cikisYap() {
        // TODO: Kayitli JWT silinecek
        girisBasarili.setValue(false);
    }
}
