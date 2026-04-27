package com.sellhelper.app.view.products;

import android.content.Intent;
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
import com.sellhelper.app.controller.ProductController;
import com.sellhelper.app.databinding.ActivityProductListBinding;
import com.sellhelper.app.model.Product;

import java.util.ArrayList;
import java.util.List;
import java.util.Locale;

public class ProductListActivity extends AppCompatActivity {
    private ActivityProductListBinding binding;
    private ProductController controller;
    private final List<Product> items = new ArrayList<>();
    private Adapter adapter;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityProductListBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        controller = new ProductController(this);

        adapter = new Adapter();
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);

        binding.fabAdd.setOnClickListener(v ->
            startActivity(new Intent(this, ProductFormActivity.class)));
    }

    @Override
    protected void onResume() {
        super.onResume();
        controller.list(new Callback<List<Product>>() {
            @Override
            public void onSuccess(List<Product> value) {
                items.clear();
                if (value != null) items.addAll(value);
                adapter.notifyDataSetChanged();
                binding.empty.setVisibility(items.isEmpty() ? View.VISIBLE : View.GONE);
            }
            @Override
            public void onError(String message) {
                Toast.makeText(ProductListActivity.this, message, Toast.LENGTH_SHORT).show();
            }
        });
    }

    private class Adapter extends RecyclerView.Adapter<Holder> {
        @NonNull @Override
        public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
            View v = LayoutInflater.from(parent.getContext())
                .inflate(R.layout.item_product, parent, false);
            return new Holder(v);
        }
        @Override public void onBindViewHolder(@NonNull Holder h, int pos) { h.bind(items.get(pos)); }
        @Override public int getItemCount() { return items.size(); }
    }

    static class Holder extends RecyclerView.ViewHolder {
        final TextView name, sub;
        Holder(@NonNull View itemView) {
            super(itemView);
            name = itemView.findViewById(R.id.name);
            sub = itemView.findViewById(R.id.subtitle);
        }
        void bind(Product p) {
            name.setText(p.name);
            sub.setText(String.format(Locale.US, "%s %.2f · stock %d%s",
                p.currency, p.price, p.stockQuantity, p.isLowStock ? " ⚠ low" : ""));
        }
    }
}
