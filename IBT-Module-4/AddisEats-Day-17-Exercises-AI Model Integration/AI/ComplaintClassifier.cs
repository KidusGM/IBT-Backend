using System.Security.Cryptography;
using System.Text;

namespace AddisEats_Day_5_RestaurantService.AI;

public sealed class ComplaintClassifier
{
    private readonly IAiClient _aiClient;
    private readonly ILogger<ComplaintClassifier> _logger;
    private readonly Dictionary<string, Result<Classification>> _cache = new();
    private readonly object _cacheLock = new();

    public ComplaintClassifier(
        IAiClient aiClient,
        ILogger<ComplaintClassifier> logger)
    {
        _aiClient = aiClient;
        _logger = logger;
    }

    public async Task<Result<Classification>> ClassifyAsync(
        string complaintText,
        CancellationToken cancellationToken = default)
    {
        var hash = Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(complaintText)));

        lock (_cacheLock)
        {
            if (_cache.TryGetValue(hash, out var cached))
            {
                _logger.LogInformation(
                    "Complaint classification cache hit for hash {Hash}", hash);
                return cached;
            }
        }

        var result = await _aiClient.ClassifyComplaintAsync(
            complaintText, cancellationToken);

        if (result.Success)
        {
            lock (_cacheLock)
                _cache[hash] = result;
        }

        return result;
    }
}
