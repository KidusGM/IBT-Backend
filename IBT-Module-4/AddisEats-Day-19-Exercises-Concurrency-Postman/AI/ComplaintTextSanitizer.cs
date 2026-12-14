using System.Text.RegularExpressions;

namespace AddisEats_Day_5_RestaurantService.AI;

public static partial class ComplaintTextSanitizer
{
    [GeneratedRegex(@"(?<!\d)(?:\+?251[\s-]?)?0?9\d{8}(?!\d)|(?<!\d)09\d{8}(?!\d)",
        RegexOptions.CultureInvariant)]
    private static partial Regex PhoneNumberRegex();

    public static string StripPhoneNumbers(string text) =>
        PhoneNumberRegex().Replace(text, "[PHONE]");
}
