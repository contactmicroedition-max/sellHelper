using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellHelper.Api.Common;
using SellHelper.Api.Middlewares;
using SellHelper.Application.UseCases.Analytics;

namespace SellHelper.Api.Controllers;

[Authorize]
[RequireActiveSubscription]
[Route("api/analytics")]
public class AnalyticsController : ApiBase
{
    private readonly AnalyticsService _analytics;
    public AnalyticsController(AnalyticsService analytics) => _analytics = analytics;

    [HttpGet("dashboard")]
    public async Task<ActionResult> Dashboard(CancellationToken ct) =>
        Ok(await _analytics.GetDashboardAsync(CurrentUserId, ct));

    [HttpGet("products")]
    public async Task<ActionResult> Products(CancellationToken ct) =>
        Ok(await _analytics.GetProductPerformanceAsync(CurrentUserId, ct));

    [HttpGet("sales-trend")]
    public async Task<ActionResult> SalesTrend([FromQuery] int days = 30, CancellationToken ct = default) =>
        Ok(await _analytics.GetSalesTrendAsync(CurrentUserId, days, ct));
}
