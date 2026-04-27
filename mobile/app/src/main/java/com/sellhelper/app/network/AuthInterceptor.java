package com.sellhelper.app.network;

import androidx.annotation.NonNull;

import java.io.IOException;

import okhttp3.Interceptor;
import okhttp3.Request;
import okhttp3.Response;

public class AuthInterceptor implements Interceptor {
    private final SessionStore session;

    public AuthInterceptor(SessionStore session) {
        this.session = session;
    }

    @NonNull
    @Override
    public Response intercept(@NonNull Chain chain) throws IOException {
        Request original = chain.request();
        String token = session.token();
        if (token == null || token.isEmpty()) return chain.proceed(original);

        Request authed = original.newBuilder()
            .header("Authorization", "Bearer " + token)
            .build();
        return chain.proceed(authed);
    }
}
