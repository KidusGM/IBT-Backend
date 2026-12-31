namespace AddisEatsNew.Api.Services.FileServices;

public sealed class FileStorage : IFileStorage
{
    private readonly string _root;
    public FileStorage(IWebHostEnvironment environment)
    {
        _root = Path.Combine(environment.ContentRootPath, "App_Data", "Uploads");
        Directory.CreateDirectory(_root);
    }

    private string PathFor(string name) => Path.Combine(_root, Path.GetFileName(name));
    private string RetentionMarkerFor(string name) => PathFor(name) + ".keep";

    public async Task SaveAsync(Stream content, string storedName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (content.CanSeek) content.Position = 0;
        await using var file = new FileStream(PathFor(storedName), FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        await content.CopyToAsync(file, cancellationToken);
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Stream? stream = File.Exists(PathFor(storedName))
            ? new FileStream(PathFor(storedName), FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var path = PathFor(storedName);
        if (File.Exists(path)) File.Delete(path);
        var marker = RetentionMarkerFor(storedName);
        if (File.Exists(marker)) File.Delete(marker);
        return Task.CompletedTask;
    }

    public async Task MarkRetainedAsync(string storedName, CancellationToken cancellationToken)
    {
        await File.WriteAllTextAsync(RetentionMarkerFor(storedName), "retained", cancellationToken);
    }

    public Task<int> SweepOrphansAsync(IReadOnlySet<string> referencedNames, TimeSpan minimumAge, CancellationToken cancellationToken)
    {
        var removed = 0;
        var cutoff = DateTime.UtcNow - minimumAge;
        foreach (var path in Directory.EnumerateFiles(_root, "*", SearchOption.TopDirectoryOnly))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (path.EndsWith(".keep", StringComparison.OrdinalIgnoreCase))
            {
                var retainedFile = path[..^5];
                if (!File.Exists(retainedFile)) File.Delete(path);
                continue;
            }
            var name = Path.GetFileName(path);
            if (referencedNames.Contains(name) || File.Exists(RetentionMarkerFor(name))) continue;
            if (File.GetLastWriteTimeUtc(path) >= cutoff) continue;
            File.Delete(path);
            removed++;
        }
        return Task.FromResult(removed);
    }
}
