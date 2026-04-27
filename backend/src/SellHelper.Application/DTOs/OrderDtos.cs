using SellHelper.Domain.Enums;

namespace SellHelper.Application.DTOs;

public record CreateOrderItemRequest(Guid ProductId, int Quantity);
public record CreateOrderRequest(Guid CustomerId, IReadOnlyList<CreateOrderItemRequest> Items, string? Notes, Guid? SourceCommentId);
public record OrderItemDto(Guid Id, Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);
public record OrderDto(Guid Id, Guid CustomerId, string CustomerName, OrderStatus Status, decimal TotalAmount,
    string Currency, string? Notes, DateTime CreatedAtUtc, IReadOnlyList<OrderItemDto> Items);
