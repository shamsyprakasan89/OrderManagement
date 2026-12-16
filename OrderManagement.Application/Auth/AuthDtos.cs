namespace OrderManagement.Application.Auth;

public sealed record LoginRequest(string Username, string Password);

public sealed record LoginResponse(string AccessToken, string TokenType, DateTime ExpiresAtUtc, string Username, string Role);
