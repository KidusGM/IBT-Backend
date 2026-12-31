namespace AddisEatsNew.Api.Models;

public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int PriceSantim { get; set; }
    public int PriceWithVATSantim => (int)Math.Round(PriceSantim * 1.15m, MidpointRounding.AwayFromZero);
    public string Currency { get; set; } = "ETB";
}
