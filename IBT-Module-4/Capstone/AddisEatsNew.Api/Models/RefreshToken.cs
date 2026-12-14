namespace AddisEatsNew.Api.Models;
public sealed class RefreshToken
{
    public string Token { get; set; } = "";
    public int UserId { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public string? ReplacedBy { get; set; }
    public bool IsActive => RevokedAtUtc is null && DateTime.UtcNow < ExpiresAtUtc;
}
