package com.sellhelper.app.view.auth;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.sellhelper.app.controller.AuthController;
import com.sellhelper.app.controller.Callback;
import com.sellhelper.app.databinding.ActivityRegisterBinding;
import com.sellhelper.app.model.AuthResponse;
import com.sellhelper.app.model.Requests;
import com.sellhelper.app.view.dashboard.DashboardActivity;

public class RegisterActivity extends AppCompatActivity {
    private ActivityRegisterBinding binding;
    private AuthController controller;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityRegisterBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        controller = new AuthController(this);

        binding.btnSubmit.setOnClickListener(v -> submit());
    }

    private void submit() {
        Requests.RegisterRequest req = new Requests.RegisterRequest();
        req.email = binding.inputEmail.getText().toString().trim();
        req.password = binding.inputPassword.getText().toString();
        req.fullName = binding.inputName.getText().toString().trim();
        req.businessName = binding.inputBusiness.getText().toString().trim();
        req.phoneNumber = binding.inputPhone.getText().toString().trim();

        if (req.email.isEmpty() || req.password.length() < 8 || req.fullName.isEmpty()) {
            Toast.makeText(this, "Please fill required fields. Password ≥ 8 chars.", Toast.LENGTH_LONG).show();
            return;
        }

        binding.btnSubmit.setEnabled(false);
        controller.register(req, new Callback<AuthResponse>() {
            @Override
            public void onSuccess(AuthResponse value) {
                binding.btnSubmit.setEnabled(true);
                startActivity(new Intent(RegisterActivity.this, DashboardActivity.class));
                finishAffinity();
            }
            @Override
            public void onError(String message) {
                binding.btnSubmit.setEnabled(true);
                Toast.makeText(RegisterActivity.this, message, Toast.LENGTH_LONG).show();
            }
        });
    }
}
