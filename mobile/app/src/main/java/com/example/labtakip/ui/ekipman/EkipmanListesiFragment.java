package com.example.labtakip.ui.ekipman;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;

import com.example.labtakip.R;

public class EkipmanListesiFragment extends Fragment {

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater, @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_yer_tutucu, container, false);
        TextView tv = view.findViewById(R.id.tvYerTutucu);
        tv.setText(getString(R.string.sekme_hazirlaniyor, getString(R.string.nav_ekipmanlar)));
        return view;
    }
}
