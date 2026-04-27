using SellHelper.Domain.Common;
using SellHelper.Domain.Enums;

namespace SellHelper.Domain.Entities;

public class Order : BaseEntity
{
    public Guid OwnerId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Customer? Customer { get; private set; }

    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public string Currency { get; private set; } = "USD";
    public decimal TotalAmount { get; private set; }
    public string? Notes { get; private set; }
    public Guid? SourceCommentId { get; private set; }

    private readonly List<OrderItem> _items = new();
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    private Order() { }

    public Order(Guid ownerId, Guid customerId, string currency = "USD",
        string? notes = null, Guid? sourceCommentId = null)
    {
        if (ownerId == Guid.Empty) throw new DomainException("OwnerId is required.");
        if (customerId == Guid.Empty) throw new DomainException("CustomerId is required.");

        OwnerId = ownerId;
        CustomerId = customerId;
        Currency = currency;
        Notes = notes;
        SourceCommentId = sourceCommentId;
    }

    public void AddItem(Product product, int quantity)
    {
        if (product is null) throw new DomainException("Product is required.");
        if (quantity <= 0) throw new DomainException("Quantity must be positive.");
        if (Status != OrderStatus.Pending) throw new DomainException("Cannot modify items after confirmation.");

        var existing = _items.FirstOrDefault(i => i.ProductId == product.Id);
        if (existing is not null)
        {
            existing.IncreaseQuantity(quantity);
        }
        else
        {
            _items.Add(new OrderItem(Id, product.Id, product.Name, product.Price, quantity));
        }
        Recalculate();
    }

    private void Recalculate()
    {
        TotalAmount = _items.Sum(i => i.LineTotal);
        Touch();
    }

    public void Confirm()
    {
        if (Status != OrderStatus.Pending) throw new DomainException("Only pending orders can be confirmed.");
        if (_items.Count == 0) throw new DomainException("Cannot confirm an empty order.");
        Status = OrderStatus.Confirmed;
        Touch();
    }

    public void MarkShipped()
    {
        if (Status != OrderStatus.Confirmed) throw new DomainException("Only confirmed orders can be shipped.");
        Status = OrderStatus.Shipped;
        Touch();
    }

    public void MarkDelivered()
    {
        if (Status != OrderStatus.Shipped) throw new DomainException("Only shipped orders can be delivered.");
        Status = OrderStatus.Delivered;
        Touch();
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new DomainException("Order cannot be cancelled in its current state.");
        Status = OrderStatus.Cancelled;
        Touch();
    }
}
