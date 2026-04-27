package com.sellhelper.app.controller;

public interface Callback<T> {
    void onSuccess(T value);
    void onError(String message);
}
