namespace AddisEats_Day_5_RestaurantService.Services;

/// <summary>Stores uploads outside the source/project directory.</summary>
public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(IWebHostEnvironment environment)
    {
        _root = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AddisEats", "uploads");
        Directory.CreateDirectory(_root);
    }

    public async Task SaveAsync(string fileName, Stream content, CancellationToken cancellationToken = default)
    {
        var path = GetPath(fileName);
        await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(output, cancellationToken);
    }

    public Stream? OpenRead(string fileName)
    {
        var path = GetPath(fileName);
        return File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;
    }

    public Task DeleteAsync(string? fileName, CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(fileName))
        {
            var path = GetPath(fileName);
            if (File.Exists(path)) File.Delete(path);
        }
        return Task.CompletedTask;
    }

    private string GetPath(string fileName)
    {
        // Only server-generated leaf filenames are accepted.
        if (string.IsNullOrWhiteSpace(fileName) ||
            fileName != Path.GetFileName(fileName) ||
            fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Invalid storage filename.", nameof(fileName));

        return Path.Combine(_root, fileName);
    }
}
