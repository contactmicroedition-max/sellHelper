package com.sellhelper.app.network;

import com.sellhelper.app.model.AuthResponse;
import com.sellhelper.app.model.Comment;
import com.sellhelper.app.model.DashboardKpis;
import com.sellhelper.app.model.Order;
import com.sellhelper.app.model.Product;
import com.sellhelper.app.model.Requests;
import com.sellhelper.app.model.Subscription;

import java.util.List;
import java.util.Map;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;
import retrofit2.http.Query;

public interface ApiService {
    @POST("api/auth/register")
    Call<AuthResponse> register(@Body Requests.RegisterRequest body);

    @POST("api/auth/login")
    Call<AuthResponse> login(@Body Requests.LoginRequest body);

    @GET("api/products")
    Call<List<Product>> listProducts();

    @GET("api/products/low-stock")
    Call<List<Product>> listLowStock();

    @POST("api/products")
    Call<Product> createProduct(@Body Requests.CreateProductRequest body);

    @PUT("api/products/{id}")
    Call<Product> updateProduct(@Path("id") String id, @Body Requests.UpdateProductRequest body);

    @POST("api/products/{id}/stock")
    Call<Product> adjustStock(@Path("id") String id, @Body Requests.AdjustStockRequest body);

    @DELETE("api/products/{id}")
    Call<Void> deleteProduct(@Path("id") String id);

    @GET("api/orders")
    Call<List<Order>> listOrders(@Query("status") String status);

    @POST("api/orders")
    Call<Order> createOrder(@Body Requests.CreateOrderRequest body);

    @POST("api/orders/{id}/confirm")
    Call<Order> confirmOrder(@Path("id") String id);

    @POST("api/orders/{id}/ship")
    Call<Order> shipOrder(@Path("id") String id);

    @POST("api/orders/{id}/deliver")
    Call<Order> deliverOrder(@Path("id") String id);

    @POST("api/orders/{id}/cancel")
    Call<Order> cancelOrder(@Path("id") String id);

    @GET("api/comments")
    Call<List<Comment>> listComments(@Query("unrepliedOnly") Boolean unrepliedOnly);

    @POST("api/comments/sync")
    Call<Map<String, Object>> syncComments(@Body Requests.SyncCommentsRequest body);

    @POST("api/comments/{id}/reply")
    Call<Void> replyComment(@Path("id") String id, @Body Requests.ReplyCommentRequest body);

    @GET("api/subscriptions/me")
    Call<Subscription> currentSubscription();

    @POST("api/subscriptions/checkout")
    Call<Map<String, String>> startCheckout(@Body Requests.StartSubscriptionRequest body);

    @POST("api/subscriptions/cancel")
    Call<Void> cancelSubscription();

    @GET("api/analytics/dashboard")
    Call<DashboardKpis> dashboard();
}
