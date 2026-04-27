using SellHelper.Application.Common;
using SellHelper.Application.DTOs;
using SellHelper.Application.Interfaces;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Enums;
using SellHelper.Domain.Interfaces;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.UseCases.Comments;

public class CommentService
{
    private readonly ICommentRepository _comments;
    private readonly ICustomerRepository _customers;
    private readonly IEnumerable<ISocialPlatformClient> _socialClients;
    private readonly ICommentIntentClassifier _classifier;
    private readonly IUnitOfWork _uow;

    public CommentService(ICommentRepository comments, ICustomerRepository customers,
        IEnumerable<ISocialPlatformClient> socialClients, ICommentIntentClassifier classifier, IUnitOfWork uow)
    {
        _comments = comments;
        _customers = customers;
        _socialClients = socialClients;
        _classifier = classifier;
        _uow = uow;
    }

    public async Task<IReadOnlyList<CommentDto>> ListAsync(Guid ownerId, bool? unrepliedOnly, CancellationToken ct = default)
    {
        var items = await _comments.ListByOwnerAsync(ownerId, unrepliedOnly, ct);
        return items.Select(c => c.ToDto()).ToList();
    }

    public async Task<Result<int>> SyncAsync(Guid ownerId, SyncCommentsRequest req, CancellationToken ct = default)
    {
        var client = _socialClients.FirstOrDefault(c => c.Platform == req.Platform);
        if (client is null)
            return Result<int>.Failure($"No client for platform {req.Platform}.", "NOT_SUPPORTED");

        var fetched = await client.FetchCommentsAsync(req.AccessToken, req.ExternalPostId, ct);
        var newCount = 0;

        foreach (var sc in fetched)
        {
            if (await _comments.ExistsByExternalIdAsync(sc.ExternalCommentId, ct)) continue;

            var comment = new Comment(ownerId, req.Platform, sc.ExternalPostId, sc.ExternalCommentId,
                sc.AuthorName, sc.Content, sc.PostedAtUtc, req.ProductId, sc.AuthorPlatformId);
            comment.SetIntent(_classifier.Classify(sc.Content));
            await _comments.AddAsync(comment, ct);

            var existing = await _customers.GetByPlatformUserAsync(ownerId, req.Platform, sc.AuthorPlatformId, ct);
            if (existing is null)
            {
                var customer = new Customer(ownerId, sc.AuthorName, req.Platform, platformUserId: sc.AuthorPlatformId);
                await _customers.AddAsync(customer, ct);
            }

            newCount++;
        }

        await _uow.SaveChangesAsync(ct);
        return Result<int>.Success(newCount);
    }

    public async Task<Result> ReplyAsync(Guid ownerId, Guid commentId, ReplyCommentRequest req, CancellationToken ct = default)
    {
        var comment = await _comments.GetByIdAsync(commentId, ct);
        if (comment is null || comment.OwnerId != ownerId)
            return Result.Failure("Comment not found.", "NOT_FOUND");

        var client = _socialClients.FirstOrDefault(c => c.Platform == comment.Platform);
        if (client is null)
            return Result.Failure($"No client for platform {comment.Platform}.", "NOT_SUPPORTED");

        await client.ReplyToCommentAsync(req.AccessToken, comment.ExternalCommentId, req.Message, ct);
        comment.MarkReplied();
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result> SendDirectMessageAsync(Guid ownerId, Guid commentId, string accessToken, string message, CancellationToken ct = default)
    {
        var comment = await _comments.GetByIdAsync(commentId, ct);
        if (comment is null || comment.OwnerId != ownerId)
            return Result.Failure("Comment not found.", "NOT_FOUND");
        if (string.IsNullOrEmpty(comment.AuthorPlatformId))
            return Result.Failure("Comment has no platform user id.", "VALIDATION");

        var client = _socialClients.FirstOrDefault(c => c.Platform == comment.Platform);
        if (client is null)
            return Result.Failure($"No client for platform {comment.Platform}.", "NOT_SUPPORTED");

        await client.SendDirectMessageAsync(accessToken, comment.AuthorPlatformId, message, ct);
        return Result.Success();
    }
}
