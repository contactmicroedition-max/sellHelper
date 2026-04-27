using SellHelper.Domain.Enums;

namespace SellHelper.Application.DTOs;

public record SyncCommentsRequest(SocialPlatform Platform, string AccessToken, string ExternalPostId, Guid? ProductId);
public record ReplyCommentRequest(string AccessToken, string Message);
public record ConvertCommentToOrderRequest(IReadOnlyList<CreateOrderItemRequest> Items, string? CustomerName, string? PhoneNumber, string? Address);

public record CommentDto(Guid Id, SocialPlatform Platform, string ExternalPostId, string ExternalCommentId,
    string AuthorName, string Content, CommentIntent DetectedIntent, bool ConvertedToOrder, bool Replied, DateTime PostedAtUtc);
