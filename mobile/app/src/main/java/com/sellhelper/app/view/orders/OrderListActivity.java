package com.sellhelper.app.view.orders;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.appcompat.app.AppCompatActivity;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import com.sellhelper.app.R;
import com.sellhelper.app.controller.Callback;
import com.sellhelper.app.controller.OrderController;
import com.sellhelper.app.databinding.ActivityOrderListBinding;
import com.sellhelper.app.model.Order;

import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class OrderListActivity extends AppCompatActivity {
    private ActivityOrderListBinding binding;
    private OrderController controller;
    private final List<Order> items = new ArrayList<>();
    private Adapter adapter;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityOrderListBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        controller = new OrderController(this);

        adapter = new Adapter();
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
    }

    @Override
    protected void onResume() {
        super.onResume();
        controller.list(null, new Callback<List<Order>>() {
            @Override
            public void onSuccess(List<Order> value) {
                items.clear();
                if (value != null) items.addAll(value);
                adapter.notifyDataSetChanged();
                binding.empty.setVisibility(items.isEmpty() ? View.VISIBLE : View.GONE);
            }
            @Override
            public void onError(String message) {
                Toast.makeText(OrderListActivity.this, message, Toast.LENGTH_SHORT).show();
            }
        });
    }

    private class Adapter extends RecyclerView.Adapter<Holder> {
        @NonNull @Override
        public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
            View v = LayoutInflater.from(parent.getContext())
                .inflate(R.layout.item_order, parent, false);
            return new Holder(v);
        }
        @Override public void onBindViewHolder(@NonNull Holder h, int pos) { h.bind(items.get(pos)); }
        @Override public int getItemCount() { return items.size(); }
    }

    static class Holder extends RecyclerView.ViewHolder {
        final TextView title, sub;
        Holder(@NonNull View itemView) {
            super(itemView);
            title = itemView.findViewById(R.id.title);
            sub = itemView.findViewById(R.id.subtitle);
        }
        void bind(Order o) {
            title.setText(o.customerName);
            sub.setText(String.format(Locale.US, "%s · %s %.2f · %d items",
                o.status, o.currency, o.totalAmount, o.items != null ? o.items.size() : 0));
        }
    }
}
