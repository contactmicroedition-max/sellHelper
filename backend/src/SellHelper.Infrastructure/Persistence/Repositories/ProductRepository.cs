using Microsoft.EntityFrameworkCore;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Product>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default) =>
        await _db.Products.Where(p => p.OwnerId == ownerId && p.IsActive)
            .OrderByDescending(p => p.CreatedAtUtc).ToListAsync(ct);

    public async Task<IReadOnlyList<Product>> ListLowStockAsync(Guid ownerId, CancellationToken ct = default) =>
        await _db.Products
            .Where(p => p.OwnerId == ownerId && p.IsActive && p.StockQuantity <= p.LowStockThreshold)
            .ToListAsync(ct);

    public async Task AddAsync(Product product, CancellationToken ct = default) =>
        await _db.Products.AddAsync(product, ct);

    public void Remove(Product product) => _db.Products.Remove(product);
}
