using SellHelper.Domain.Enums;

namespace SellHelper.Application.Interfaces;

public record SocialComment(
    string ExternalPostId,
    string ExternalCommentId,
    string AuthorName,
    string AuthorPlatformId,
    string Content,
    DateTime PostedAtUtc);

public interface ISocialPlatformClient
{
    SocialPlatform Platform { get; }
    Task<IReadOnlyList<SocialComment>> FetchCommentsAsync(string accessToken, string postId, CancellationToken ct = default);
    Task ReplyToCommentAsync(string accessToken, string commentId, string message, CancellationToken ct = default);
    Task SendDirectMessageAsync(string accessToken, string recipientPlatformId, string message, CancellationToken ct = default);
}
