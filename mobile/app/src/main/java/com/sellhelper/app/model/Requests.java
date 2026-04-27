package com.sellhelper.app.model;

import java.util.List;

public class Requests {
    public static class LoginRequest {
        public String email;
        public String password;
        public LoginRequest(String email, String password) {
            this.email = email;
            this.password = password;
        }
    }

    public static class RegisterRequest {
        public String email;
        public String password;
        public String fullName;
        public String businessName;
        public String phoneNumber;
    }

    public static class CreateProductRequest {
        public String name;
        public String description;
        public double price;
        public int stockQuantity;
        public String currency = "USD";
        public String imageUrl;
        public int lowStockThreshold = 5;
    }

    public static class UpdateProductRequest {
        public String name;
        public String description;
        public double price;
        public String imageUrl;
        public int lowStockThreshold;
    }

    public static class AdjustStockRequest {
        public int delta;
        public AdjustStockRequest(int delta) { this.delta = delta; }
    }

    public static class CreateOrderItemRequest {
        public String productId;
        public int quantity;
    }

    public static class CreateOrderRequest {
        public String customerId;
        public List<CreateOrderItemRequest> items;
        public String notes;
        public String sourceCommentId;
    }

    public static class StartSubscriptionRequest {
        public String planCode;
        public String successUrl;
        public String cancelUrl;
    }

    public static class ReplyCommentRequest {
        public String accessToken;
        public String message;
    }

    public static class SyncCommentsRequest {
        public String platform;
        public String accessToken;
        public String externalPostId;
        public String productId;
    }
}
