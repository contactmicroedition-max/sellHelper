namespace SellHelper.Application.DTOs;

public record RegisterRequest(string Email, string Password, string FullName, string? BusinessName, string? PhoneNumber);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, DateTime ExpiresAtUtc, UserDto User);
public record UserDto(Guid Id, string Email, string FullName, string? BusinessName, string? PhoneNumber);
