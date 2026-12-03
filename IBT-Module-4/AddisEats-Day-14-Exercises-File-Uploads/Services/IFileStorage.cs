namespace AddisEats_Day_5_RestaurantService.Services;

public interface IFileStorage
{
    Task SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default);
    Stream? OpenRead(string fileName);
    Task DeleteAsync(string? fileName, CancellationToken cancellationToken = default);
}
