using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellHelper.Api.Common;
using SellHelper.Api.Middlewares;
using SellHelper.Application.DTOs;
using SellHelper.Application.UseCases.Orders;
using SellHelper.Domain.Enums;

namespace SellHelper.Api.Controllers;

[Authorize]
[RequireActiveSubscription]
[Route("api/orders")]
public class OrdersController : ApiBase
{
    private readonly OrderService _orders;
    public OrdersController(OrderService orders) => _orders = orders;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> List([FromQuery] OrderStatus? status, CancellationToken ct) =>
        Ok(await _orders.ListAsync(CurrentUserId, status, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult> Get(Guid id, CancellationToken ct) =>
        ToActionResult(await _orders.GetAsync(CurrentUserId, id, ct));

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateOrderRequest req, CancellationToken ct) =>
        ToActionResult(await _orders.CreateAsync(CurrentUserId, req, ct));

    [HttpPost("{id:guid}/confirm")]
    public async Task<ActionResult> Confirm(Guid id, CancellationToken ct) =>
        ToActionResult(await _orders.TransitionAsync(CurrentUserId, id, OrderStatus.Confirmed, ct));

    [HttpPost("{id:guid}/ship")]
    public async Task<ActionResult> Ship(Guid id, CancellationToken ct) =>
        ToActionResult(await _orders.TransitionAsync(CurrentUserId, id, OrderStatus.Shipped, ct));

    [HttpPost("{id:guid}/deliver")]
    public async Task<ActionResult> Deliver(Guid id, CancellationToken ct) =>
        ToActionResult(await _orders.TransitionAsync(CurrentUserId, id, OrderStatus.Delivered, ct));

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult> Cancel(Guid id, CancellationToken ct) =>
        ToActionResult(await _orders.TransitionAsync(CurrentUserId, id, OrderStatus.Cancelled, ct));
}
