package com.sellhelper.app.controller;

import android.content.Context;

import com.sellhelper.app.model.Order;
import com.sellhelper.app.model.Requests;
import com.sellhelper.app.network.ApiClient;
import com.sellhelper.app.network.ApiService;

import java.util.List;

public class OrderController {
    private final ApiService api;

    public OrderController(Context context) {
        this.api = ApiClient.get(context);
    }

    public void list(String status, Callback<List<Order>> cb) {
        CallAdapter.enqueue(api.listOrders(status), cb);
    }

    public void create(Requests.CreateOrderRequest req, Callback<Order> cb) {
        CallAdapter.enqueue(api.createOrder(req), cb);
    }

    public void confirm(String id, Callback<Order> cb) { CallAdapter.enqueue(api.confirmOrder(id), cb); }
    public void ship(String id, Callback<Order> cb) { CallAdapter.enqueue(api.shipOrder(id), cb); }
    public void deliver(String id, Callback<Order> cb) { CallAdapter.enqueue(api.deliverOrder(id), cb); }
    public void cancel(String id, Callback<Order> cb) { CallAdapter.enqueue(api.cancelOrder(id), cb); }
}
