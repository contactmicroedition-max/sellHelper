using SellHelper.Application.Interfaces;
using SellHelper.Domain.Enums;

namespace SellHelper.Infrastructure.Integrations.Meta;

public class MetaGraphClient : ISocialPlatformClient
{
    private readonly SocialPlatform _platform;
    public MetaGraphClient(SocialPlatform platform) => _platform = platform;
    public SocialPlatform Platform => _platform;

    public Task<IReadOnlyList<SocialComment>> FetchCommentsAsync(string accessToken, string postId, CancellationToken ct = default)
    {
        IReadOnlyList<SocialComment> empty = Array.Empty<SocialComment>();
        return Task.FromResult(empty);
    }

    public Task ReplyToCommentAsync(string accessToken, string commentId, string message, CancellationToken ct = default) =>
        Task.CompletedTask;

    public Task SendDirectMessageAsync(string accessToken, string recipientPlatformId, string message, CancellationToken ct = default) =>
        Task.CompletedTask;
}

public sealed class FacebookGraphClient : MetaGraphClient
{
    public FacebookGraphClient() : base(SocialPlatform.Facebook) { }
}

public sealed class InstagramGraphClient : MetaGraphClient
{
    public InstagramGraphClient() : base(SocialPlatform.Instagram) { }
}
