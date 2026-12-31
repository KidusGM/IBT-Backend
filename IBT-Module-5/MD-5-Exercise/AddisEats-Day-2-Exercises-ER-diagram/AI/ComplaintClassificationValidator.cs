using System.Text.Json;

namespace AddisEats_Day_5_RestaurantService.AI;

public static class ComplaintClassificationValidator
{
    private static readonly HashSet<string> AllowedCategories =
        new(StringComparer.Ordinal)
        {
            "FoodQuality",
            "Delivery",
            "Order",
            "Payment",
            "CustomerService",
            "Other"
        };

    public static Result<Classification> Validate(string raw)
    {
        // Validation 1: JSON only. Markdown fences and prose therefore fail here.
        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(raw);
        }
        catch (JsonException)
        {
            return Result<Classification>.Fail("Response is not JSON only.");
        }

        using (document)
        {
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                return Result<Classification>.Fail("Response must be a JSON object.");

            // Validation 2: required fields and correct primitive types.
            var properties = document.RootElement.EnumerateObject().ToList();
            if (properties.Count != 2 ||
                !document.RootElement.TryGetProperty("category", out var categoryElement) ||
                !document.RootElement.TryGetProperty("confidence", out var confidenceElement) ||
                categoryElement.ValueKind != JsonValueKind.String ||
                confidenceElement.ValueKind != JsonValueKind.Number)
            {
                return Result<Classification>.Fail(
                    "Response must contain exactly category and confidence.");
            }

            // Validation 3: category must be one of the six allowed values.
            var category = categoryElement.GetString();
            if (category is null || !AllowedCategories.Contains(category))
                return Result<Classification>.Fail("Category is not allowed.");

            // Validation 4: confidence must be a finite number in [0, 1].
            if (!confidenceElement.TryGetDecimal(out var confidence) ||
                confidence < 0m ||
                confidence > 1m)
            {
                return Result<Classification>.Fail(
                    "Confidence must be between 0.0 and 1.0.");
            }

            return Result<Classification>.Ok(
                new Classification(category, confidence));
        }
    }
}
