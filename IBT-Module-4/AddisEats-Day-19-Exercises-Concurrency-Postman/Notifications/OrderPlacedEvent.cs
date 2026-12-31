namespace AddisEats_Day_5_RestaurantService.Notifications;

public sealed record OrderPlacedEvent(int OrderId, int CustomerId, decimal TotalEtb, DateTime PlacedAtUtc);
