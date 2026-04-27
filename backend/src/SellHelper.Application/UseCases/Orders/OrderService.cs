using SellHelper.Application.Common;
using SellHelper.Application.DTOs;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Enums;
using SellHelper.Domain.Interfaces;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.UseCases.Orders;

public class OrderService
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;
    private readonly ICustomerRepository _customers;
    private readonly ICommentRepository _comments;
    private readonly IUnitOfWork _uow;

    public OrderService(IOrderRepository orders, IProductRepository products,
        ICustomerRepository customers, ICommentRepository comments, IUnitOfWork uow)
    {
        _orders = orders;
        _products = products;
        _customers = customers;
        _comments = comments;
        _uow = uow;
    }

    public async Task<IReadOnlyList<OrderDto>> ListAsync(Guid ownerId, OrderStatus? status, CancellationToken ct = default)
    {
        var orders = await _orders.ListByOwnerAsync(ownerId, status, ct);
        return orders.Select(o => o.ToDto()).ToList();
    }

    public async Task<Result<OrderDto>> GetAsync(Guid ownerId, Guid id, CancellationToken ct = default)
    {
        var order = await _orders.GetByIdAsync(id, ct);
        if (order is null || order.OwnerId != ownerId)
            return Result<OrderDto>.Failure("Order not found.", "NOT_FOUND");
        return Result<OrderDto>.Success(order.ToDto());
    }

    public async Task<Result<OrderDto>> CreateAsync(Guid ownerId, CreateOrderRequest req, CancellationToken ct = default)
    {
        var customer = await _customers.GetByIdAsync(req.CustomerId, ct);
        if (customer is null || customer.OwnerId != ownerId)
            return Result<OrderDto>.Failure("Customer not found.", "NOT_FOUND");

        if (req.Items is null || req.Items.Count == 0)
            return Result<OrderDto>.Failure("Order must contain at least one item.", "VALIDATION");

        var order = new Order(ownerId, customer.Id, notes: req.Notes, sourceCommentId: req.SourceCommentId);

        foreach (var item in req.Items)
        {
            var product = await _products.GetByIdAsync(item.ProductId, ct);
            if (product is null || product.OwnerId != ownerId)
                return Result<OrderDto>.Failure($"Product {item.ProductId} not found.", "NOT_FOUND");
            order.AddItem(product, item.Quantity);
        }

        await _orders.AddAsync(order, ct);

        if (req.SourceCommentId is { } commentId)
        {
            var comment = await _comments.GetByIdAsync(commentId, ct);
            comment?.MarkConverted();
        }

        await _uow.SaveChangesAsync(ct);
        return Result<OrderDto>.Success(order.ToDto());
    }

    public async Task<Result<OrderDto>> TransitionAsync(Guid ownerId, Guid orderId, OrderStatus target, CancellationToken ct = default)
    {
        var order = await _orders.GetByIdAsync(orderId, ct);
        if (order is null || order.OwnerId != ownerId)
            return Result<OrderDto>.Failure("Order not found.", "NOT_FOUND");

        switch (target)
        {
            case OrderStatus.Confirmed:
                order.Confirm();
                foreach (var item in order.Items)
                {
                    var product = await _products.GetByIdAsync(item.ProductId, ct);
                    if (product is null) continue;
                    product.AdjustStock(-item.Quantity);
                    product.RegisterSale(item.Quantity);
                }
                break;
            case OrderStatus.Shipped:
                order.MarkShipped();
                break;
            case OrderStatus.Delivered:
                order.MarkDelivered();
                break;
            case OrderStatus.Cancelled:
                order.Cancel();
                break;
            default:
                return Result<OrderDto>.Failure("Unsupported transition.", "VALIDATION");
        }

        await _uow.SaveChangesAsync(ct);
        return Result<OrderDto>.Success(order.ToDto());
    }
}
