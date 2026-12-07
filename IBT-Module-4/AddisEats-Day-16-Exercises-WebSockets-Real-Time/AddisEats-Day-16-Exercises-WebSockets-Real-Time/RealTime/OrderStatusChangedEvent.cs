namespace AddisEats_Day_5_RestaurantService.RealTime;

public sealed record OrderStatusChangedEvent(int OrderId, string Status, DateTime ChangedAtUtc);
