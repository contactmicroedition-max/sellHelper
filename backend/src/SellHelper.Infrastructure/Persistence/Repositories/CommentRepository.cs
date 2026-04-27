using Microsoft.EntityFrameworkCore;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Infrastructure.Persistence.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly AppDbContext _db;
    public CommentRepository(AppDbContext db) => _db = db;

    public Task<Comment?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Comments.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<bool> ExistsByExternalIdAsync(string externalCommentId, CancellationToken ct = default) =>
        _db.Comments.AnyAsync(c => c.ExternalCommentId == externalCommentId, ct);

    public async Task<IReadOnlyList<Comment>> ListByOwnerAsync(Guid ownerId, bool? unrepliedOnly, CancellationToken ct = default)
    {
        var q = _db.Comments.Where(c => c.OwnerId == ownerId);
        if (unrepliedOnly == true) q = q.Where(c => !c.Replied);
        return await q.OrderByDescending(c => c.PostedAtUtc).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Comment>> ListByPostAsync(Guid ownerId, string externalPostId, CancellationToken ct = default) =>
        await _db.Comments.Where(c => c.OwnerId == ownerId && c.ExternalPostId == externalPostId)
            .OrderByDescending(c => c.PostedAtUtc).ToListAsync(ct);

    public async Task AddAsync(Comment comment, CancellationToken ct = default) =>
        await _db.Comments.AddAsync(comment, ct);
}
