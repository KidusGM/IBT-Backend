namespace AddisEatsNew.Api.Services.FileServices;

public interface IFileStorage
{
    Task SaveAsync(Stream content, string storedName, CancellationToken cancellationToken);
    Task<Stream?> OpenAsync(string storedName, CancellationToken cancellationToken);
    Task DeleteAsync(string storedName, CancellationToken cancellationToken);
    Task MarkRetainedAsync(string storedName, CancellationToken cancellationToken);
    Task<int> SweepOrphansAsync(IReadOnlySet<string> referencedNames, TimeSpan minimumAge, CancellationToken cancellationToken);
}
