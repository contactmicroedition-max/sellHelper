using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SellHelper.Api.Common;
using SellHelper.Api.Middlewares;
using SellHelper.Application.DTOs;
using SellHelper.Application.UseCases.Products;

namespace SellHelper.Api.Controllers;

[Authorize]
[RequireActiveSubscription]
[Route("api/products")]
public class ProductsController : ApiBase
{
    private readonly ProductService _products;
    public ProductsController(ProductService products) => _products = products;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> List(CancellationToken ct) =>
        Ok(await _products.ListAsync(CurrentUserId, ct));

    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> LowStock(CancellationToken ct) =>
        Ok(await _products.ListLowStockAsync(CurrentUserId, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult> Get(Guid id, CancellationToken ct) =>
        ToActionResult(await _products.GetAsync(CurrentUserId, id, ct));

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CreateProductRequest req, CancellationToken ct) =>
        ToActionResult(await _products.CreateAsync(CurrentUserId, req, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateProductRequest req, CancellationToken ct) =>
        ToActionResult(await _products.UpdateAsync(CurrentUserId, id, req, ct));

    [HttpPost("{id:guid}/stock")]
    public async Task<ActionResult> AdjustStock(Guid id, [FromBody] AdjustStockRequest req, CancellationToken ct) =>
        ToActionResult(await _products.AdjustStockAsync(CurrentUserId, id, req.Delta, ct));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken ct) =>
        ToActionResult(await _products.DeleteAsync(CurrentUserId, id, ct));
}
