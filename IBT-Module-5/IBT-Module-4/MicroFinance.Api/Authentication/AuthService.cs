
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Auth;

namespace MicroFinance.Api.Authentication
{
    public class AuthService
    {
        private readonly InMemoryDataStore _database;
        private readonly PasswordHasher _passwordHasher;
        private readonly JwtTokenService _jwtTokenService;

        public AuthService(
            InMemoryDataStore database,
            PasswordHasher passwordHasher,
            JwtTokenService jwtTokenService)
        {
            _database = database;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService;
        }

        public LoginResponse? Login(LoginRequest request)
        {
            var user = _database.Users.FirstOrDefault(u =>
                u.Email.Equals(
                    request.Email.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (user == null || !user.IsActive)
            {
                return null;
            }

            bool passwordIsValid = _passwordHasher.VerifyPassword(
                request.Password,
                user.PasswordHash);

            if (!passwordIsValid)
            {
                return null;
            }

            var tokenResult = _jwtTokenService.GenerateToken(user);

            return new LoginResponse
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Token = tokenResult.Token,
                ExpiresAt = tokenResult.ExpiresAt
            };
        }
    }
}
