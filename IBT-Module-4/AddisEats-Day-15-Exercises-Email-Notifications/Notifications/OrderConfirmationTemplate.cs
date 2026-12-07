using System.Globalization;
using System.Net;

namespace AddisEats_Day_5_RestaurantService.Notifications;

public sealed class OrderConfirmationTemplate
{
    private readonly TimeZoneInfo _addisTimeZone;
    public OrderConfirmationTemplate()
    {
        try { _addisTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa"); }
        catch (TimeZoneNotFoundException) { _addisTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time"); }
    }

    public EmailMessage Render(string recipient, string customerName, int orderId, decimal totalEtb, DateTime placedAtUtc)
    {
        var safeName = WebUtility.HtmlEncode(customerName);
        var amount = totalEtb.ToString("N2", CultureInfo.InvariantCulture);
        var localTime = TimeZoneInfo.ConvertTime(DateTime.SpecifyKind(placedAtUtc, DateTimeKind.Utc), _addisTimeZone);
        var time = localTime.ToString("dd MMM yyyy HH:mm", CultureInfo.InvariantCulture) + " (EAT)";
        var subject = $"AddisEats order #{orderId} confirmed";
        var html = $"<!doctype html><html><body><h1>Order confirmed</h1><p>Hello {safeName},</p><p>Your order <strong>#{orderId}</strong> has been placed.</p><p>Total: <strong>ETB {amount}</strong></p><p>Placed: {WebUtility.HtmlEncode(time)}</p></body></html>";
        var plain = $"Order confirmed\nHello {customerName},\nYour order #{orderId} has been placed.\nTotal: ETB {amount}\nPlaced: {time}";
        return new EmailMessage(recipient, subject, html, plain);
    }
}
