namespace AddisEatsNew.Api.DTOs;
public sealed record OrderStatusChangedDTO(
    int OrderId,
    string Status,
    string Change,
    DateTime ChangedAtUtc
);
