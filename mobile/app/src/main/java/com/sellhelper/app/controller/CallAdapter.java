package com.sellhelper.app.controller;

import androidx.annotation.NonNull;

import retrofit2.Call;
import retrofit2.Response;

class CallAdapter {
    static <T> void enqueue(Call<T> call, Callback<T> cb) {
        call.enqueue(new retrofit2.Callback<T>() {
            @Override
            public void onResponse(@NonNull Call<T> c, @NonNull Response<T> response) {
                if (response.isSuccessful()) {
                    cb.onSuccess(response.body());
                } else {
                    cb.onError("Request failed: HTTP " + response.code());
                }
            }

            @Override
            public void onFailure(@NonNull Call<T> c, @NonNull Throwable t) {
                cb.onError(t.getMessage() != null ? t.getMessage() : "Network error");
            }
        });
    }
}
