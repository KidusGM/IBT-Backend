namespace AddisEatsNew.Api.Models.Notifications;
public sealed record NotificationJob(string IdempotencyKey,string To,string EventName,string Subject,string HtmlBody,string TextBody,bool Transactional=false);
