using System.ComponentModel.DataAnnotations;
using AddisEatsNew.Api.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
namespace AddisEatsNew.Api.Controllers;
[ApiController, Route("api/v1/auth")]
[AllowAnonymous, EnableRateLimiting("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth=auth;
    public record RegisterRequest([Required, StringLength(100,MinimumLength=2)] string FullName,
        [EmailAddress] string? Email,
        [Required,RegularExpression(@"^(09|07)\d{8}$")] string Phone,
        [Required,MinLength(10)] string Password);
    public record LoginRequest([Required] string Phone,[Required] string Password);
    public record RefreshRequest([Required] string RefreshToken);
    private object Response((AddisEatsNew.Api.Models.User user,string access,string refresh,DateTime expires) x) =>
        new { accessToken=x.access, refreshToken=x.refresh, tokenType="Bearer", expiresAtUtc=x.expires, user=new { x.user.Id,x.user.FullName,x.user.Phone, email=x.user.Email, role=x.user.Role } };
    [HttpPost("register")]
    public IActionResult Register(RegisterRequest request)
    {
        var result=_auth.Register(request.FullName,request.Phone,request.Password,request.Email);
        return result is null ? Conflict(new { error="PHONE_ALREADY_REGISTERED" }) : StatusCode(201,Response(result.Value));
    }
    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var result=_auth.Login(request.Phone,request.Password);
        return result is null ? Unauthorized(new { error="INVALID_CREDENTIALS" }) : Ok(Response(result.Value));
    }
    [HttpPost("refresh")]
    public IActionResult Refresh(RefreshRequest request)
    {
        var result=_auth.Refresh(request.RefreshToken);
        return result is null ? Unauthorized(new { error="INVALID_REFRESH_TOKEN" }) : Ok(Response(result.Value));
    }
    [HttpPost("logout")]
    public IActionResult Logout(RefreshRequest request) =>
        _auth.Logout(request.RefreshToken) ? NoContent() : Unauthorized(new { error="INVALID_REFRESH_TOKEN" });
}
