using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AddisEatsNew.Api.Configuration;
using AddisEatsNew.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AddisEatsNew.Api.Services.AuthServices;
public sealed class AuthService
{
    private readonly AuthStore _store;
    private readonly JwtOptions _options;
    private readonly PasswordHasher<User> _hasher = new();
    public AuthService(AuthStore store, IOptions<JwtOptions> options) { _store=store; _options=options.Value; }

    public (User user, string access, string refresh, DateTime expires)? Register(string name,string phone,string password,string? email=null)
    {
        if (_store.Users.Values.Any(u => u.Phone == phone)) return null;
        var user = new User { Id=_store.NextUserId(), FullName=name.Trim(), Phone=phone, Email=string.IsNullOrWhiteSpace(email)?null:email.Trim(), Role="Customer" };
        user.PasswordHash = _hasher.HashPassword(user,password);
        _store.Users[user.Id]=user;
        return Issue(user);
    }
    public (User user, string access, string refresh, DateTime expires)? Login(string phone,string password)
    {
        var user=_store.Users.Values.FirstOrDefault(u=>u.Phone==phone);
        if(user is null || _hasher.VerifyHashedPassword(user,user.PasswordHash,password)==PasswordVerificationResult.Failed) return null;
        return Issue(user);
    }
    public (User user, string access, string refresh, DateTime expires)? Refresh(string token)
    {
        if(!_store.RefreshTokens.TryGetValue(token,out var old) || !old.IsActive) return null;
        var user=_store.Users.GetValueOrDefault(old.UserId);
        if(user is null) return null;
        var issued=Issue(user);
        old.RevokedAtUtc=DateTime.UtcNow; old.ReplacedBy=issued.refresh;
        return issued;
    }
    public bool Logout(string token)
    {
        if(!_store.RefreshTokens.TryGetValue(token,out var stored) || !stored.IsActive) return false;
        stored.RevokedAtUtc=DateTime.UtcNow; return true;
    }
    private (User user,string access,string refresh,DateTime expires) Issue(User user)
    {
        var now=DateTime.UtcNow; var expires=now.AddMinutes(_options.AccessTokenMinutes);
        var jti=Guid.NewGuid().ToString("N");
        var claims=new List<Claim> {
            new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti,jti),
            new Claim(JwtRegisteredClaimNames.Name,user.FullName),
            new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
            new Claim(ClaimTypes.Name,user.FullName),
            new Claim(ClaimTypes.Role,user.Role),
            new Claim("role",user.Role),
            new Claim("phone",user.Phone)
        };
        if (!string.IsNullOrWhiteSpace(user.Email)) claims.Add(new Claim("email", user.Email));
        var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SigningKey));
        var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
        var jwt=new JwtSecurityToken(_options.Issuer,_options.Audience,claims,now,expires,creds);
        var refresh=Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        _store.RefreshTokens[refresh]=new RefreshToken { Token=refresh, UserId=user.Id, ExpiresAtUtc=now.AddDays(_options.RefreshTokenDays) };
        return (user,new JwtSecurityTokenHandler().WriteToken(jwt),refresh,expires);
    }
}
