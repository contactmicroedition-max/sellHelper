package com.sellhelper.app.view.dashboard;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.sellhelper.app.controller.AnalyticsController;
import com.sellhelper.app.controller.AuthController;
import com.sellhelper.app.controller.Callback;
import com.sellhelper.app.databinding.ActivityDashboardBinding;
import com.sellhelper.app.model.DashboardKpis;
import com.sellhelper.app.view.analytics.AnalyticsActivity;
import com.sellhelper.app.view.auth.LoginActivity;
import com.sellhelper.app.view.comments.CommentListActivity;
import com.sellhelper.app.view.orders.OrderListActivity;
import com.sellhelper.app.view.products.ProductListActivity;
import com.sellhelper.app.view.subscription.SubscriptionActivity;

import java.util.Locale;

public class DashboardActivity extends AppCompatActivity {
    private ActivityDashboardBinding binding;
    private AnalyticsController analytics;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityDashboardBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        analytics = new AnalyticsController(this);

        binding.btnProducts.setOnClickListener(v -> startActivity(new Intent(this, ProductListActivity.class)));
        binding.btnOrders.setOnClickListener(v -> startActivity(new Intent(this, OrderListActivity.class)));
        binding.btnComments.setOnClickListener(v -> startActivity(new Intent(this, CommentListActivity.class)));
        binding.btnAnalytics.setOnClickListener(v -> startActivity(new Intent(this, AnalyticsActivity.class)));
        binding.btnSubscription.setOnClickListener(v -> startActivity(new Intent(this, SubscriptionActivity.class)));
        binding.btnLogout.setOnClickListener(v -> {
            new AuthController(this).logout();
            startActivity(new Intent(this, LoginActivity.class));
            finishAffinity();
        });
    }

    @Override
    protected void onResume() {
        super.onResume();
        loadKpis();
    }

    private void loadKpis() {
        analytics.dashboard(new Callback<DashboardKpis>() {
            @Override
            public void onSuccess(DashboardKpis k) {
                if (k == null) return;
                binding.kpiRevenueToday.setText(String.format(Locale.US, "$%.2f", k.revenueToday));
                binding.kpiOrdersToday.setText(String.valueOf(k.ordersToday));
                binding.kpiRevenueMonth.setText(String.format(Locale.US, "$%.2f", k.revenueThisMonth));
                binding.kpiCommentsWeek.setText(String.valueOf(k.commentsThisWeek));
                binding.kpiConversion.setText(String.format(Locale.US, "%.1f%%", k.conversionRate * 100));
                binding.kpiLowStock.setText(String.valueOf(k.lowStockProductsCount));
            }
            @Override
            public void onError(String message) {
                Toast.makeText(DashboardActivity.this, message, Toast.LENGTH_SHORT).show();
            }
        });
    }
}
