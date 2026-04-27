using SellHelper.Application.Common;
using SellHelper.Application.DTOs;
using SellHelper.Application.Interfaces;
using SellHelper.Domain.Entities;
using SellHelper.Domain.Enums;
using SellHelper.Domain.Interfaces;
using SellHelper.Domain.Interfaces.Repositories;

namespace SellHelper.Application.UseCases.Auth;

public class AuthService
{
    private readonly IUserRepository _users;
    private readonly ISubscriptionRepository _subscriptions;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IDateTimeProvider _clock;
    private readonly IUnitOfWork _uow;

    public AuthService(IUserRepository users, ISubscriptionRepository subscriptions,
        IPasswordHasher hasher, IJwtTokenGenerator jwt, IDateTimeProvider clock, IUnitOfWork uow)
    {
        _users = users;
        _subscriptions = subscriptions;
        _hasher = hasher;
        _jwt = jwt;
        _clock = clock;
        _uow = uow;
    }

    public async Task<Result<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Result<AuthResponse>.Failure("Email and password are required.", "VALIDATION");

        if (request.Password.Length < 8)
            return Result<AuthResponse>.Failure("Password must be at least 8 characters.", "VALIDATION");

        if (await _users.ExistsByEmailAsync(request.Email, ct))
            return Result<AuthResponse>.Failure("Email already registered.", "EMAIL_EXISTS");

        var user = new User(request.Email, _hasher.Hash(request.Password), request.FullName,
            request.BusinessName, request.PhoneNumber);

        var trial = new Subscription(user.Id, planCode: "TRIAL", monthlyPrice: 0m, currency: "USD",
            startedAtUtc: _clock.UtcNow, currentPeriodEndUtc: _clock.UtcNow.AddDays(14),
            status: SubscriptionStatus.Trial);
        user.AttachSubscription(trial);

        await _users.AddAsync(user, ct);
        await _subscriptions.AddAsync(trial, ct);
        await _uow.SaveChangesAsync(ct);

        var (token, expires) = _jwt.Generate(user);
        return Result<AuthResponse>.Success(new AuthResponse(token, expires, user.ToDto()));
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _users.GetByEmailAsync(request.Email, ct);
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
            return Result<AuthResponse>.Failure("Invalid credentials.", "INVALID_CREDENTIALS");

        if (!user.IsActive)
            return Result<AuthResponse>.Failure("Account is deactivated.", "ACCOUNT_INACTIVE");

        var (token, expires) = _jwt.Generate(user);
        return Result<AuthResponse>.Success(new AuthResponse(token, expires, user.ToDto()));
    }
}
