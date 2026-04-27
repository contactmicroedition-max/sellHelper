package com.sellhelper.app.model;

import java.util.List;

public class Order {
    public String id;
    public String customerId;
    public String customerName;
    public String status;
    public double totalAmount;
    public String currency;
    public String notes;
    public String createdAtUtc;
    public List<OrderItem> items;

    public static class OrderItem {
        public String id;
        public String productId;
        public String productName;
        public double unitPrice;
        public int quantity;
        public double lineTotal;
    }
}
