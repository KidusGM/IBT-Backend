using AddisEatsNew.Api.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AddisEatsNew.Api.DTOs;

/// <summary>Canonical JSON request body for POST /api/v1/orders.</summary>
public sealed record CreateOrderDTO : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Restaurant ID must be a positive integer.")]
    public int RestaurantId { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Menu item ID must be a positive integer.")]
    public int MenuItemId { get; init; }

    [Required, StringLength(80, MinimumLength = 1)]
    public string CustomerName { get; init; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 5)]
    public string DeliveryAddress { get; init; } = string.Empty;

    [Required, EthiopianMobile]
    public string CustomerPhone { get; init; } = string.Empty;

    [Range(1, 50, ErrorMessage = "Quantity must be between 1 and 50.")]
    public int Quantity { get; init; }

    [Range(1, 100000000, ErrorMessage = "Total amount must be between 1 and 100000000 santim.")]
    public int TotalAmountSantim { get; init; }

    [Required, RegularExpression("^(CASH|TELEBIRR|CARD)$", ErrorMessage = "Payment method must be CASH, TELEBIRR, or CARD.")]
    public string PaymentMethod { get; init; } = string.Empty;

    [Required, MaxLength(5, ErrorMessage = "No more than five order notes are allowed.")]
    public List<string> SpecialInstructions { get; init; } = [];

    // Capture unknown JSON properties so they can be returned as actionable 422 field errors.
    [JsonExtensionData]
    public Dictionary<string, JsonElement>? AdditionalProperties { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AdditionalProperties is null) yield break;
        foreach (var property in AdditionalProperties.Keys)
            yield return new ValidationResult(
                $"Property '{property}' is not allowed.",
                new[] { property });
    }
}
