using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellHelper.Api.Common;
using SellHelper.Api.Middlewares;
using SellHelper.Application.DTOs;
using SellHelper.Application.UseCases.Comments;

namespace SellHelper.Api.Controllers;

[Authorize]
[RequireActiveSubscription]
[Route("api/comments")]
public class CommentsController : ApiBase
{
    private readonly CommentService _comments;
    public CommentsController(CommentService comments) => _comments = comments;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> List([FromQuery] bool? unrepliedOnly, CancellationToken ct) =>
        Ok(await _comments.ListAsync(CurrentUserId, unrepliedOnly, ct));

    [HttpPost("sync")]
    public async Task<ActionResult> Sync([FromBody] SyncCommentsRequest req, CancellationToken ct) =>
        ToActionResult(await _comments.SyncAsync(CurrentUserId, req, ct));

    [HttpPost("{id:guid}/reply")]
    public async Task<ActionResult> Reply(Guid id, [FromBody] ReplyCommentRequest req, CancellationToken ct) =>
        ToActionResult(await _comments.ReplyAsync(CurrentUserId, id, req, ct));

    [HttpPost("{id:guid}/dm")]
    public async Task<ActionResult> SendDm(Guid id, [FromBody] ReplyCommentRequest req, CancellationToken ct) =>
        ToActionResult(await _comments.SendDirectMessageAsync(CurrentUserId, id, req.AccessToken, req.Message, ct));
}
