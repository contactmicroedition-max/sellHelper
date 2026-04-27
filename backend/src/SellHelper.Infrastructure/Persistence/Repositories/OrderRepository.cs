using Microsoft.EntityFrameworkCore;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Enums;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Infrastructure.Persistence.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;

    public Task<Order?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Orders.Include(o => o.Customer).Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<IReadOnlyList<Order>> ListByOwnerAsync(Guid ownerId, OrderStatus? status, CancellationToken ct = default)
    {
        var q = _db.Orders.Include(o => o.Customer).Include(o => o.Items)
            .Where(o => o.OwnerId == ownerId);
        if (status.HasValue) q = q.Where(o => o.Status == status.Value);
        return await q.OrderByDescending(o => o.CreatedAtUtc).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> ListByCustomerAsync(Guid customerId, CancellationToken ct = default) =>
        await _db.Orders.Include(o => o.Items).Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.CreatedAtUtc).ToListAsync(ct);

    public async Task AddAsync(Order order, CancellationToken ct = default) =>
        await _db.Orders.AddAsync(order, ct);
}
