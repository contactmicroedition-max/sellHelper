using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellHelper.Api.Common;
using SellHelper.Application.DTOs;
using SellHelper.Application.UseCases.Subscriptions;

namespace SellHelper.Api.Controllers;

[Authorize]
[Route("api/subscriptions")]
public class SubscriptionsController : ApiBase
{
    private readonly SubscriptionService _subscriptions;
    public SubscriptionsController(SubscriptionService subscriptions) => _subscriptions = subscriptions;

    [HttpGet("me")]
    public async Task<ActionResult> GetMine(CancellationToken ct) =>
        ToActionResult(await _subscriptions.GetCurrentAsync(CurrentUserId, ct));

    [HttpPost("checkout")]
    public async Task<ActionResult> Checkout([FromBody] StartSubscriptionRequest req, CancellationToken ct) =>
        ToActionResult(await _subscriptions.StartCheckoutAsync(CurrentUserId, req, ct));

    [HttpPost("cancel")]
    public async Task<ActionResult> Cancel(CancellationToken ct) =>
        ToActionResult(await _subscriptions.CancelAsync(CurrentUserId, ct));
}
