namespace AddisEats_Day_5_RestaurantService.RealTime;

public sealed record OrderStatusDto(int OrderId, string Status, DateTime ChangedAtUtc);
