package com.sellhelper.app.controller;

import android.content.Context;

import com.sellhelper.app.model.Comment;
import com.sellhelper.app.model.Requests;
import com.sellhelper.app.network.ApiClient;
import com.sellhelper.app.network.ApiService;

import java.util.List;

public class CommentController {
    private final ApiService api;

    public CommentController(Context context) {
        this.api = ApiClient.get(context);
    }

    public void list(Boolean unrepliedOnly, Callback<List<Comment>> cb) {
        CallAdapter.enqueue(api.listComments(unrepliedOnly), cb);
    }

    public void reply(String commentId, String accessToken, String message, Callback<Void> cb) {
        Requests.ReplyCommentRequest req = new Requests.ReplyCommentRequest();
        req.accessToken = accessToken;
        req.message = message;
        CallAdapter.enqueue(api.replyComment(commentId, req), cb);
    }
}
