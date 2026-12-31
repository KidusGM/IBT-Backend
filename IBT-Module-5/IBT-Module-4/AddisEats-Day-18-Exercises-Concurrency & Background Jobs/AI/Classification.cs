namespace AddisEats_Day_5_RestaurantService.AI;

public sealed record Classification(string Category, decimal Confidence);

public sealed record Result<T>(bool Success, T? Value, string? Error)
{
    public static Result<T> Ok(T value) => new(true, value, null);
    public static Result<T> Fail(string error) => new(false, default, error);
}
