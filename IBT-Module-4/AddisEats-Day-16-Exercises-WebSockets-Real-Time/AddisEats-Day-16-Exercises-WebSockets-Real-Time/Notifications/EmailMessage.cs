namespace AddisEats_Day_5_RestaurantService.Notifications;

public sealed record EmailMessage
{
    public string To { get; }
    public string Subject { get; }
    public string HtmlBody { get; }
    public string TextBody { get; }

    public EmailMessage(string to, string subject, string htmlBody, string textBody)
    {
        To = !string.IsNullOrWhiteSpace(to) ? to : throw new ArgumentException("Recipient is required.", nameof(to));
        Subject = !string.IsNullOrWhiteSpace(subject) ? subject : throw new ArgumentException("Subject is required.", nameof(subject));
        HtmlBody = !string.IsNullOrWhiteSpace(htmlBody) ? htmlBody : throw new ArgumentException("HTML body is required.", nameof(htmlBody));
        TextBody = !string.IsNullOrWhiteSpace(textBody) ? textBody : throw new ArgumentException("Plain-text body is required.", nameof(textBody));
    }
}
