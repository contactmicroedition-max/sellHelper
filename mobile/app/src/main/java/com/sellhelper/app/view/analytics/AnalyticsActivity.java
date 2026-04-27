package com.sellhelper.app.view.analytics;

import android.os.Bundle;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.sellhelper.app.controller.AnalyticsController;
import com.sellhelper.app.controller.Callback;
import com.sellhelper.app.databinding.ActivityAnalyticsBinding;
import com.sellhelper.app.model.DashboardKpis;

import java.util.Locale;

public class AnalyticsActivity extends AppCompatActivity {
    private ActivityAnalyticsBinding binding;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityAnalyticsBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());

        new AnalyticsController(this).dashboard(new Callback<DashboardKpis>() {
            @Override
            public void onSuccess(DashboardKpis k) {
                if (k == null) return;
                StringBuilder sb = new StringBuilder();
                sb.append("Revenue today: $").append(String.format(Locale.US, "%.2f", k.revenueToday)).append("\n");
                sb.append("Revenue this week: $").append(String.format(Locale.US, "%.2f", k.revenueThisWeek)).append("\n");
                sb.append("Revenue this month: $").append(String.format(Locale.US, "%.2f", k.revenueThisMonth)).append("\n\n");
                sb.append("Orders today: ").append(k.ordersToday).append("\n");
                sb.append("Orders this week: ").append(k.ordersThisWeek).append("\n");
                sb.append("Orders this month: ").append(k.ordersThisMonth).append("\n\n");
                sb.append("Comments this week: ").append(k.commentsThisWeek).append("\n");
                sb.append("Orders from comments: ").append(k.ordersFromComments).append("\n");
                sb.append("Conversion rate: ").append(String.format(Locale.US, "%.1f%%", k.conversionRate * 100)).append("\n\n");
                sb.append("Low stock products: ").append(k.lowStockProductsCount);
                binding.report.setText(sb.toString());
            }
            @Override
            public void onError(String message) {
                Toast.makeText(AnalyticsActivity.this, message, Toast.LENGTH_SHORT).show();
            }
        });
    }
}
