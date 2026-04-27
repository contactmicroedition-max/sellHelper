package com.sellhelper.app.controller;

import android.content.Context;

import com.sellhelper.app.model.DashboardKpis;
import com.sellhelper.app.network.ApiClient;
import com.sellhelper.app.network.ApiService;

public class AnalyticsController {
    private final ApiService api;

    public AnalyticsController(Context context) {
        this.api = ApiClient.get(context);
    }

    public void dashboard(Callback<DashboardKpis> cb) {
        CallAdapter.enqueue(api.dashboard(), cb);
    }
}
