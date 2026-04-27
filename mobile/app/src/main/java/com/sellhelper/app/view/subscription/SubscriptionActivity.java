package com.sellhelper.app.view.subscription;

import android.content.Intent;
import android.net.Uri;
import android.os.Bundle;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.sellhelper.app.controller.Callback;
import com.sellhelper.app.controller.SubscriptionController;
import com.sellhelper.app.databinding.ActivitySubscriptionBinding;
import com.sellhelper.app.model.Subscription;

import java.util.Locale;
import java.util.Map;

public class SubscriptionActivity extends AppCompatActivity {
    private ActivitySubscriptionBinding binding;
    private SubscriptionController controller;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivitySubscriptionBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        controller = new SubscriptionController(this);

        binding.btnUpgradeBasic.setOnClickListener(v -> startCheckout("BASIC"));
        binding.btnUpgradePro.setOnClickListener(v -> startCheckout("PRO"));
        binding.btnCancel.setOnClickListener(v -> cancel());

        loadCurrent();
    }

    private void loadCurrent() {
        controller.getCurrent(new Callback<Subscription>() {
            @Override
            public void onSuccess(Subscription s) {
                if (s == null) {
                    binding.summary.setText("No subscription on file.");
                    return;
                }
                binding.summary.setText(String.format(Locale.US,
                    "%s · %s · $%.2f/mo · ends %s · %s",
                    s.planCode, s.status, s.monthlyPrice,
                    s.currentPeriodEndUtc != null ? s.currentPeriodEndUtc : "—",
                    s.isValid ? "ACTIVE ACCESS" : "INACTIVE"));
            }
            @Override
            public void onError(String message) {
                Toast.makeText(SubscriptionActivity.this, message, Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void startCheckout(String plan) {
        controller.startCheckout(plan,
            "https://sellhelper.app/checkout/success",
            "https://sellhelper.app/checkout/cancel",
            new Callback<Map<String, String>>() {
                @Override
                public void onSuccess(Map<String, String> value) {
                    String url = value != null ? value.get("checkoutUrl") : null;
                    if (url == null) {
                        Toast.makeText(SubscriptionActivity.this, "No checkout URL.", Toast.LENGTH_SHORT).show();
                        return;
                    }
                    startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse(url)));
                }
                @Override
                public void onError(String message) {
                    Toast.makeText(SubscriptionActivity.this, message, Toast.LENGTH_LONG).show();
                }
            });
    }

    private void cancel() {
        controller.cancel(new Callback<Void>() {
            @Override
            public void onSuccess(Void value) {
                Toast.makeText(SubscriptionActivity.this, "Cancelled.", Toast.LENGTH_SHORT).show();
                loadCurrent();
            }
            @Override
            public void onError(String message) {
                Toast.makeText(SubscriptionActivity.this, message, Toast.LENGTH_LONG).show();
            }
        });
    }
}
