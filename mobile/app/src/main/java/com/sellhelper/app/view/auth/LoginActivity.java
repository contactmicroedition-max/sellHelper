package com.sellhelper.app.view.auth;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.sellhelper.app.controller.AuthController;
import com.sellhelper.app.controller.Callback;
import com.sellhelper.app.databinding.ActivityLoginBinding;
import com.sellhelper.app.model.AuthResponse;
import com.sellhelper.app.network.SessionStore;
import com.sellhelper.app.view.dashboard.DashboardActivity;

public class LoginActivity extends AppCompatActivity {
    private ActivityLoginBinding binding;
    private AuthController controller;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        if (SessionStore.get(this).isLoggedIn()) {
            startActivity(new Intent(this, DashboardActivity.class));
            finish();
            return;
        }

        binding = ActivityLoginBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        controller = new AuthController(this);

        binding.btnLogin.setOnClickListener(v -> attemptLogin());
        binding.btnRegister.setOnClickListener(v ->
            startActivity(new Intent(this, RegisterActivity.class)));
    }

    private void attemptLogin() {
        String email = binding.inputEmail.getText().toString().trim();
        String password = binding.inputPassword.getText().toString();

        if (email.isEmpty() || password.isEmpty()) {
            Toast.makeText(this, "Email and password required.", Toast.LENGTH_SHORT).show();
            return;
        }

        binding.btnLogin.setEnabled(false);
        controller.login(email, password, new Callback<AuthResponse>() {
            @Override
            public void onSuccess(AuthResponse value) {
                binding.btnLogin.setEnabled(true);
                startActivity(new Intent(LoginActivity.this, DashboardActivity.class));
                finish();
            }
            @Override
            public void onError(String message) {
                binding.btnLogin.setEnabled(true);
                Toast.makeText(LoginActivity.this, message, Toast.LENGTH_LONG).show();
            }
        });
    }
}
