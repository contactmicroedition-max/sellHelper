using SellHelper.Domain.Common;
using SellHelper.Domain.Enums;

namespace SellHelper.Domain.Entities;

public class Comment : BaseEntity
{
    public Guid OwnerId { get; private set; }
    public Guid? ProductId { get; private set; }
    public SocialPlatform Platform { get; private set; }
    public string ExternalPostId { get; private set; } = string.Empty;
    public string ExternalCommentId { get; private set; } = string.Empty;
    public string AuthorName { get; private set; } = string.Empty;
    public string? AuthorPlatformId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public CommentIntent DetectedIntent { get; private set; } = CommentIntent.Unknown;
    public bool ConvertedToOrder { get; private set; }
    public bool Replied { get; private set; }
    public DateTime PostedAtUtc { get; private set; }

    private Comment() { }

    public Comment(Guid ownerId, SocialPlatform platform, string externalPostId, string externalCommentId,
        string authorName, string content, DateTime postedAtUtc, Guid? productId = null,
        string? authorPlatformId = null)
    {
        if (ownerId == Guid.Empty) throw new DomainException("OwnerId is required.");
        if (string.IsNullOrWhiteSpace(externalPostId)) throw new DomainException("Post id is required.");
        if (string.IsNullOrWhiteSpace(externalCommentId)) throw new DomainException("Comment id is required.");
        if (string.IsNullOrWhiteSpace(content)) throw new DomainException("Content is required.");

        OwnerId = ownerId;
        Platform = platform;
        ExternalPostId = externalPostId;
        ExternalCommentId = externalCommentId;
        AuthorName = authorName;
        AuthorPlatformId = authorPlatformId;
        Content = content;
        ProductId = productId;
        PostedAtUtc = postedAtUtc;
    }

    public void SetIntent(CommentIntent intent)
    {
        DetectedIntent = intent;
        Touch();
    }

    public void MarkConverted()
    {
        ConvertedToOrder = true;
        Touch();
    }

    public void MarkReplied()
    {
        Replied = true;
        Touch();
    }
}
