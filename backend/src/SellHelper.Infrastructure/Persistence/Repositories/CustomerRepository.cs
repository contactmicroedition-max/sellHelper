using Microsoft.EntityFrameworkCore;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Enums;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Infrastructure.Persistence.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _db;
    public CustomerRepository(AppDbContext db) => _db = db;

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct);

    public Task<Customer?> GetByPlatformUserAsync(Guid ownerId, SocialPlatform platform, string platformUserId, CancellationToken ct = default) =>
        _db.Customers.FirstOrDefaultAsync(c =>
            c.OwnerId == ownerId && c.Platform == platform && c.PlatformUserId == platformUserId, ct);

    public async Task<IReadOnlyList<Customer>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default) =>
        await _db.Customers.Where(c => c.OwnerId == ownerId)
            .OrderByDescending(c => c.CreatedAtUtc).ToListAsync(ct);

    public async Task AddAsync(Customer customer, CancellationToken ct = default) =>
        await _db.Customers.AddAsync(customer, ct);
}
