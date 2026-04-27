using SellHelper.Application.Common;
using SellHelper.Application.DTOs;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Interfaces;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.UseCases.Products;

public class ProductService
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public ProductService(IProductRepository products, IUnitOfWork uow)
    {
        _products = products;
        _uow = uow;
    }

    public async Task<IReadOnlyList<ProductDto>> ListAsync(Guid ownerId, CancellationToken ct = default)
    {
        var items = await _products.ListByOwnerAsync(ownerId, ct);
        return items.Select(p => p.ToDto()).ToList();
    }

    public async Task<Result<ProductDto>> GetAsync(Guid ownerId, Guid id, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct);
        if (product is null || product.OwnerId != ownerId)
            return Result<ProductDto>.Failure("Product not found.", "NOT_FOUND");
        return Result<ProductDto>.Success(product.ToDto());
    }

    public async Task<Result<ProductDto>> CreateAsync(Guid ownerId, CreateProductRequest req, CancellationToken ct = default)
    {
        var product = new Product(ownerId, req.Name, req.Price, req.StockQuantity, req.Description,
            req.Currency, req.ImageUrl, req.LowStockThreshold);
        await _products.AddAsync(product, ct);
        await _uow.SaveChangesAsync(ct);
        return Result<ProductDto>.Success(product.ToDto());
    }

    public async Task<Result<ProductDto>> UpdateAsync(Guid ownerId, Guid id, UpdateProductRequest req, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct);
        if (product is null || product.OwnerId != ownerId)
            return Result<ProductDto>.Failure("Product not found.", "NOT_FOUND");
        product.Update(req.Name, req.Description, req.Price, req.ImageUrl, req.LowStockThreshold);
        await _uow.SaveChangesAsync(ct);
        return Result<ProductDto>.Success(product.ToDto());
    }

    public async Task<Result<ProductDto>> AdjustStockAsync(Guid ownerId, Guid id, int delta, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct);
        if (product is null || product.OwnerId != ownerId)
            return Result<ProductDto>.Failure("Product not found.", "NOT_FOUND");
        product.AdjustStock(delta);
        await _uow.SaveChangesAsync(ct);
        return Result<ProductDto>.Success(product.ToDto());
    }

    public async Task<Result> DeleteAsync(Guid ownerId, Guid id, CancellationToken ct = default)
    {
        var product = await _products.GetByIdAsync(id, ct);
        if (product is null || product.OwnerId != ownerId)
            return Result.Failure("Product not found.", "NOT_FOUND");
        product.Deactivate();
        await _uow.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<IReadOnlyList<ProductDto>> ListLowStockAsync(Guid ownerId, CancellationToken ct = default)
    {
        var items = await _products.ListLowStockAsync(ownerId, ct);
        return items.Select(p => p.ToDto()).ToList();
    }
}
