package com.sellhelper.app.view.products;

import android.os.Bundle;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.sellhelper.app.controller.Callback;
import com.sellhelper.app.controller.ProductController;
import com.sellhelper.app.databinding.ActivityProductFormBinding;
import com.sellhelper.app.model.Product;
import com.sellhelper.app.model.Requests;

public class ProductFormActivity extends AppCompatActivity {
    private ActivityProductFormBinding binding;
    private ProductController controller;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityProductFormBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        controller = new ProductController(this);

        binding.btnSave.setOnClickListener(v -> save());
    }

    private void save() {
        Requests.CreateProductRequest req = new Requests.CreateProductRequest();
        req.name = binding.inputName.getText().toString().trim();
        req.description = binding.inputDescription.getText().toString().trim();
        try {
            req.price = Double.parseDouble(binding.inputPrice.getText().toString());
            req.stockQuantity = Integer.parseInt(binding.inputStock.getText().toString());
        } catch (NumberFormatException e) {
            Toast.makeText(this, "Price and stock must be numbers.", Toast.LENGTH_SHORT).show();
            return;
        }

        if (req.name.isEmpty()) {
            Toast.makeText(this, "Name required.", Toast.LENGTH_SHORT).show();
            return;
        }

        binding.btnSave.setEnabled(false);
        controller.create(req, new Callback<Product>() {
            @Override
            public void onSuccess(Product value) {
                Toast.makeText(ProductFormActivity.this, "Product created.", Toast.LENGTH_SHORT).show();
                finish();
            }
            @Override
            public void onError(String message) {
                binding.btnSave.setEnabled(true);
                Toast.makeText(ProductFormActivity.this, message, Toast.LENGTH_LONG).show();
            }
        });
    }
}
