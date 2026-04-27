package com.sellhelper.app.view.comments;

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
import com.sellhelper.app.controller.CommentController;
import com.sellhelper.app.databinding.ActivityCommentListBinding;
import com.sellhelper.app.model.Comment;

import java.util.ArrayList;
import java.util.List;

public class CommentListActivity extends AppCompatActivity {
    private ActivityCommentListBinding binding;
    private CommentController controller;
    private final List<Comment> items = new ArrayList<>();
    private Adapter adapter;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        binding = ActivityCommentListBinding.inflate(getLayoutInflater());
        setContentView(binding.getRoot());
        controller = new CommentController(this);

        adapter = new Adapter();
        binding.recycler.setLayoutManager(new LinearLayoutManager(this));
        binding.recycler.setAdapter(adapter);
    }

    @Override
    protected void onResume() {
        super.onResume();
        controller.list(null, new Callback<List<Comment>>() {
            @Override
            public void onSuccess(List<Comment> value) {
                items.clear();
                if (value != null) items.addAll(value);
                adapter.notifyDataSetChanged();
                binding.empty.setVisibility(items.isEmpty() ? View.VISIBLE : View.GONE);
            }
            @Override
            public void onError(String message) {
                Toast.makeText(CommentListActivity.this, message, Toast.LENGTH_SHORT).show();
            }
        });
    }

    private class Adapter extends RecyclerView.Adapter<Holder> {
        @NonNull @Override
        public Holder onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
            View v = LayoutInflater.from(parent.getContext())
                .inflate(R.layout.item_comment, parent, false);
            return new Holder(v);
        }
        @Override public void onBindViewHolder(@NonNull Holder h, int pos) { h.bind(items.get(pos)); }
        @Override public int getItemCount() { return items.size(); }
    }

    static class Holder extends RecyclerView.ViewHolder {
        final TextView author, content, intent;
        Holder(@NonNull View itemView) {
            super(itemView);
            author = itemView.findViewById(R.id.author);
            content = itemView.findViewById(R.id.content);
            intent = itemView.findViewById(R.id.intent);
        }
        void bind(Comment c) {
            author.setText(c.authorName + " · " + c.platform);
            content.setText(c.content);
            String tag = c.detectedIntent != null ? c.detectedIntent : "";
            if (c.replied) tag += " · replied";
            if (c.convertedToOrder) tag += " · ordered";
            intent.setText(tag);
        }
    }
}
