using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellHelper.Api.Common;
using SellHelper.Api.Middlewares;
using SellHelper.Application.DTOs;
using SellHelper.Application.UseCases.Ads;

namespace SellHelper.Api.Controllers;

[Authorize]
[RequireActiveSubscription]
[Route("api/ads")]
public class AdsController : ApiBase
{
    private readonly AdCampaignService _ads;
    public AdsController(AdCampaignService ads) => _ads = ads;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdCampaignDto>>> List(CancellationToken ct) =>
        Ok(await _ads.ListAsync(CurrentUserId, ct));

    [HttpPost("launch")]
    public async Task<ActionResult> Launch([FromBody] LaunchAdCampaignRequest req, CancellationToken ct) =>
        ToActionResult(await _ads.LaunchAsync(CurrentUserId, req, ct));

    [HttpPost("{id:guid}/refresh")]
    public async Task<ActionResult> Refresh(Guid id, [FromQuery] string accessToken, CancellationToken ct) =>
        ToActionResult(await _ads.RefreshMetricsAsync(CurrentUserId, id, accessToken, ct));

    [HttpPost("{id:guid}/pause")]
    public async Task<ActionResult> Pause(Guid id, [FromQuery] string accessToken, CancellationToken ct) =>
        ToActionResult(await _ads.PauseAsync(CurrentUserId, id, accessToken, ct));
}
