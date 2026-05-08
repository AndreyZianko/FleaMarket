namespace FleaMarket.Api.Models;

public record RegisterRequest(string UserName, string Email, string Password, string? PhoneNumber);
public record LoginRequest(string Email, string Password);
public record AuthResponse(string Token, Guid UserId, string UserName);
