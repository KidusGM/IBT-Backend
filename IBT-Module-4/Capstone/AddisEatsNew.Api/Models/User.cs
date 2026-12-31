namespace AddisEatsNew.Api.Models;
public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "Customer";
    // Compatibility for older code referring to the original misspelling.
    public string Roll { get => Role; set => Role = value; }
}
