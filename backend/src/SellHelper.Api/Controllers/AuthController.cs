using Microsoft.AspNetCore.Mvc;
using SellHelper.Api.Common;
using SellHelper.Application.DTOs;
using SellHelper.Application.UseCases.Auth;

namespace SellHelper.Api.Controllers;

[Route("api/auth")]
public class AuthController : ApiBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("register")]
    public async Task<ActionResult> Register([FromBody] RegisterRequest req, CancellationToken ct) =>
        ToActionResult(await _auth.RegisterAsync(req, ct));

    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginRequest req, CancellationToken ct) =>
        ToActionResult(await _auth.LoginAsync(req, ct));
}
