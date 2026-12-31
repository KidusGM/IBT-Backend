using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AddisEats_Day_5_RestaurantService.Auth;
using AddisEats_Day_5_RestaurantService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace AddisEats_Day_5_RestaurantService.Services;

public class AuthService
{
    private readonly List<User> _users = new();
    private readonly List<RefreshToken> _refreshTokens = new();
    private readonly PasswordHasher<User> _passwordHasher = new();
    private readonly IConfiguration _configuration;
    private int _nextUserId = 1;
    private readonly object _lock = new();

    public AuthService(IConfiguration configuration)
    {
        _configuration = configuration;

        SeedUser("0911000101", "Customer@123", "Customer");
        SeedUser("0911000102", "Restaurant@123", "Restaurant",
            restaurantId: 1, verifiedRestaurant: true);
        SeedUser("0911000103", "Courier@123", "Courier");
    }

    public RegisterResponse Register(RegisterRequest request)
    {
        var mobile = NormalizeMobile(request.MobileNumber);
        ValidateMobile(mobile);

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters.");

        lock (_lock)
        {
            if (_users.Any(u => u.MobileNumber == mobile))
                throw new InvalidOperationException(
                    "A user with this mobile number already exists.");

            var role = string.IsNullOrWhiteSpace(request.Role)
                ? "Customer"
                : request.Role.Trim();

            if (!new[] { "Customer", "Restaurant", "Courier" }
                .Contains(role, StringComparer.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Role must be Customer, Restaurant, or Courier.");
            }

            var user = new User
            {
                Id = _nextUserId++,
                MobileNumber = mobile,
                Role = role
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, request.Password);

            _users.Add(user);

            return new RegisterResponse(
                user.Id,
                user.MobileNumber,
                user.Role);
        }
    }

    public AuthResponse Login(LoginRequest request)
    {
        var mobile = NormalizeMobile(request.MobileNumber);
        User user;

        lock (_lock)
        {
            user = _users.FirstOrDefault(u => u.MobileNumber == mobile)
                ?? throw new UnauthorizedAccessException(
                    "Invalid mobile number or password.");
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (result == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException(
                "Invalid mobile number or password.");

        return IssuePair(user);
    }

    public AuthResponse Refresh(string rawRefreshToken)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
            throw new UnauthorizedAccessException(
                "Refresh token is required.");

        var hash = HashToken(rawRefreshToken);

        lock (_lock)
        {
            var oldToken = _refreshTokens
                .FirstOrDefault(t => t.TokenHash == hash);

            if (oldToken is null)
                throw new UnauthorizedAccessException(
                    "Invalid refresh token.");

            if (!oldToken.IsActive)
                throw new UnauthorizedAccessException(
                    "Refresh token has already been revoked or expired.");

            var user = _users.First(u => u.Id == oldToken.UserId);
            var pair = IssuePair(user);
            var replacement = _refreshTokens.Last();

            oldToken.RevokedAtUtc = DateTime.UtcNow;
            oldToken.ReplacedBy = replacement.Id;

            return pair;
        }
    }

    public void Logout(string rawRefreshToken)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
            throw new UnauthorizedAccessException(
                "Refresh token is required.");

        var hash = HashToken(rawRefreshToken);

        lock (_lock)
        {
            var token = _refreshTokens.FirstOrDefault(t => t.TokenHash == hash);

            if (token is null || !token.IsActive)
                throw new UnauthorizedAccessException(
                    "Invalid or already revoked refresh token.");

            token.RevokedAtUtc = DateTime.UtcNow;
        }
    }

    private AuthResponse IssuePair(User user)
    {
        var now = DateTime.UtcNow;
        var accessExpires = now.AddMinutes(15);
        var refreshExpires = now.AddDays(14);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.MobilePhone, user.MobileNumber),
            new(ClaimTypes.Role, user.Role)
        };

        if (user.RestaurantId.HasValue)
        {
            claims.Add(new Claim(
                "restaurant_id",
                user.RestaurantId.Value.ToString()));
        }

        if (user.IsVerifiedRestaurant)
        {
            claims.Add(new Claim("verified_restaurant", "true"));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(GetRequired("Jwt:Key")));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: GetRequired("Jwt:Issuer"),
            audience: GetRequired("Jwt:Audience"),
            claims: claims,
            notBefore: now,
            expires: accessExpires,
            signingCredentials: credentials);

        var accessToken =
            new JwtSecurityTokenHandler().WriteToken(token);

        var rawRefresh =
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        var refresh = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = HashToken(rawRefresh),
            ExpiresAtUtc = refreshExpires
        };

        _refreshTokens.Add(refresh);

        return new AuthResponse(
            accessToken,
            accessExpires,
            rawRefresh,
            refreshExpires);
    }

    private void SeedUser(
        string mobile,
        string password,
        string role,
        int? restaurantId = null,
        bool verifiedRestaurant = false)
    {
        var user = new User
        {
            Id = _nextUserId++,
            MobileNumber = mobile,
            Role = role,
            RestaurantId = restaurantId,
            IsVerifiedRestaurant = verifiedRestaurant
        };

        user.PasswordHash =
            _passwordHasher.HashPassword(user, password);

        _users.Add(user);
    }

    private string GetRequired(string key) =>
        _configuration[key]
        ?? throw new InvalidOperationException(
            $"Missing configuration: {key}");

    private static string NormalizeMobile(string value)
    {
        var mobile = value.Trim().Replace(" ", "");

        if (mobile.StartsWith("+251"))
            mobile = "0" + mobile[4..];

        return mobile;
    }

    private static void ValidateMobile(string mobile)
    {
        if (mobile.Length != 10 ||
            !mobile.StartsWith("09") ||
            !mobile.All(char.IsDigit))
        {
            throw new ArgumentException(
                "Mobile number must be an Ethiopian mobile number " +
                "such as 0911000000 or +251911000000.");
        }
    }

    private static string HashToken(string token)
    {
        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
