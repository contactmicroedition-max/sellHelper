package com.sellhelper.app.controller;

import android.content.Context;

import com.sellhelper.app.model.Product;
import com.sellhelper.app.model.Requests;
import com.sellhelper.app.network.ApiClient;
import com.sellhelper.app.network.ApiService;

import java.util.List;

public class ProductController {
    private final ApiService api;

    public ProductController(Context context) {
        this.api = ApiClient.get(context);
    }

    public void list(Callback<List<Product>> cb) {
        CallAdapter.enqueue(api.listProducts(), cb);
    }

    public void create(Requests.CreateProductRequest req, Callback<Product> cb) {
        CallAdapter.enqueue(api.createProduct(req), cb);
    }

    public void update(String id, Requests.UpdateProductRequest req, Callback<Product> cb) {
        CallAdapter.enqueue(api.updateProduct(id, req), cb);
    }

    public void adjustStock(String id, int delta, Callback<Product> cb) {
        CallAdapter.enqueue(api.adjustStock(id, new Requests.AdjustStockRequest(delta)), cb);
    }

    public void delete(String id, Callback<Void> cb) {
        CallAdapter.enqueue(api.deleteProduct(id), cb);
    }
}
