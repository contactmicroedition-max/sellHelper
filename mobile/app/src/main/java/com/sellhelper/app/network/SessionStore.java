package com.sellhelper.app.network;

import android.content.Context;
import android.content.SharedPreferences;

public class SessionStore {
    private static final String PREFS = "sell_helper_session";
    private static final String KEY_TOKEN = "token";
    private static final String KEY_USER_ID = "user_id";
    private static final String KEY_EMAIL = "email";

    private static SessionStore instance;
    private final SharedPreferences prefs;

    private SessionStore(Context appContext) {
        prefs = appContext.getSharedPreferences(PREFS, Context.MODE_PRIVATE);
    }

    public static synchronized SessionStore get(Context context) {
        if (instance == null) instance = new SessionStore(context.getApplicationContext());
        return instance;
    }

    public void save(String token, String userId, String email) {
        prefs.edit()
            .putString(KEY_TOKEN, token)
            .putString(KEY_USER_ID, userId)
            .putString(KEY_EMAIL, email)
            .apply();
    }

    public String token() { return prefs.getString(KEY_TOKEN, null); }
    public String userId() { return prefs.getString(KEY_USER_ID, null); }
    public String email() { return prefs.getString(KEY_EMAIL, null); }
    public boolean isLoggedIn() { return token() != null; }

    public void clear() { prefs.edit().clear().apply(); }
}
