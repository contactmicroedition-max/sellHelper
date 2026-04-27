using SellHelper.Domain.Entities;
using SellHelper.Domain.Enums;

namespace SellHelper.Domain.Interfaces.Repositories;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Customer?> GetByPlatformUserAsync(Guid ownerId, SocialPlatform platform, string platformUserId, CancellationToken ct = default);
    Task<IReadOnlyList<Customer>> ListByOwnerAsync(Guid ownerId, CancellationToken ct = default);
    Task AddAsync(Customer customer, CancellationToken ct = default);
}
