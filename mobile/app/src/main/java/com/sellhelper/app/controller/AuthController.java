package com.sellhelper.app.controller;

import android.content.Context;

import com.sellhelper.app.model.AuthResponse;
import com.sellhelper.app.model.Requests;
import com.sellhelper.app.network.ApiClient;
import com.sellhelper.app.network.ApiService;
import com.sellhelper.app.network.SessionStore;

public class AuthController {
    private final ApiService api;
    private final SessionStore session;

    public AuthController(Context context) {
        this.api = ApiClient.get(context);
        this.session = SessionStore.get(context);
    }

    public void login(String email, String password, Callback<AuthResponse> cb) {
        CallAdapter.enqueue(api.login(new Requests.LoginRequest(email, password)),
            new Callback<AuthResponse>() {
                @Override
                public void onSuccess(AuthResponse value) {
                    if (value != null && value.token != null) {
                        session.save(value.token, value.user.id, value.user.email);
                    }
                    cb.onSuccess(value);
                }
                @Override
                public void onError(String message) { cb.onError(message); }
            });
    }

    public void register(Requests.RegisterRequest req, Callback<AuthResponse> cb) {
        CallAdapter.enqueue(api.register(req), new Callback<AuthResponse>() {
            @Override
            public void onSuccess(AuthResponse value) {
                if (value != null && value.token != null) {
                    session.save(value.token, value.user.id, value.user.email);
                }
                cb.onSuccess(value);
            }
            @Override
            public void onError(String message) { cb.onError(message); }
        });
    }

    public void logout() { session.clear(); }
}
