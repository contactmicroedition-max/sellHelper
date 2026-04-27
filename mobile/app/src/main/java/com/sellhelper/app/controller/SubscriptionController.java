package com.sellhelper.app.controller;

import android.content.Context;

import com.sellhelper.app.model.Requests;
import com.sellhelper.app.model.Subscription;
import com.sellhelper.app.network.ApiClient;
import com.sellhelper.app.network.ApiService;

import java.util.Map;

public class SubscriptionController {
    private final ApiService api;

    public SubscriptionController(Context context) {
        this.api = ApiClient.get(context);
    }

    public void getCurrent(Callback<Subscription> cb) {
        CallAdapter.enqueue(api.currentSubscription(), cb);
    }

    public void startCheckout(String planCode, String successUrl, String cancelUrl, Callback<Map<String, String>> cb) {
        Requests.StartSubscriptionRequest req = new Requests.StartSubscriptionRequest();
        req.planCode = planCode;
        req.successUrl = successUrl;
        req.cancelUrl = cancelUrl;
        CallAdapter.enqueue(api.startCheckout(req), cb);
    }

    public void cancel(Callback<Void> cb) { CallAdapter.enqueue(api.cancelSubscription(), cb); }
}
