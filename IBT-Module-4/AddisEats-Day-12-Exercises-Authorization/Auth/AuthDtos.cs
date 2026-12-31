namespace AddisEats_Day_5_RestaurantService.Auth;

public record RegisterRequest(string MobileNumber, string Password, string? Role = null);
public record LoginRequest(string MobileNumber, string Password);
public record RefreshRequest(string RefreshToken);
public record LogoutRequest(string RefreshToken);
public record AuthResponse(string AccessToken, DateTime AccessTokenExpiresAtUtc, string RefreshToken, DateTime RefreshTokenExpiresAtUtc);
public record RegisterResponse(int Id, string MobileNumber, string Role);
public record CreateMenuItemRequest(string Name, decimal PriceEtb);
