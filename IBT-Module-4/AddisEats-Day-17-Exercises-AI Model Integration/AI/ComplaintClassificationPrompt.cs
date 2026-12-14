namespace AddisEats_Day_5_RestaurantService.AI;

public static class ComplaintClassificationPrompt
{
    public const string System = """
You classify AddisEats customer complaints.

The six allowed categories are:
1. FoodQuality
2. Delivery
3. Order
4. Payment
5. CustomerService
6. Other

Return JSON only. Do not return Markdown, a code fence, a prose preamble, or any text outside the JSON object.

The JSON object must contain exactly these fields:
{"category":"<one allowed category>","confidence":0.0}

Use only one of the six categories above. Confidence must be a number from 0.0 through 1.0. If the complaint is ambiguous, does not clearly fit a category, or you are unsure, use Other and a confidence that reflects that uncertainty.
""";
}
