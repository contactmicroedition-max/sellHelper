using SellHelper.Domain.Entities;

namespace SellHelper.Domain.Interfaces.Repositories;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByExternalIdAsync(string externalCommentId, CancellationToken ct = default);
    Task<IReadOnlyList<Comment>> ListByOwnerAsync(Guid ownerId, bool? unrepliedOnly = null, CancellationToken ct = default);
    Task<IReadOnlyList<Comment>> ListByPostAsync(Guid ownerId, string externalPostId, CancellationToken ct = default);
    Task AddAsync(Comment comment, CancellationToken ct = default);
}
