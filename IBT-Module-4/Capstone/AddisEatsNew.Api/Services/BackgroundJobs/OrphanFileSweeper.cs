using AddisEatsNew.Api.Services.FileServices;
using AddisEatsNew.Api.Services.OrderServices;

namespace AddisEatsNew.Api.Services.BackgroundJobs;

public sealed class OrphanFileSweeper : IOrphanFileSweeper
{
    private readonly IFileStorage _storage;
    private readonly IOrderServices _orders;
    private readonly IConfiguration _configuration;

    public OrphanFileSweeper(IFileStorage storage, IOrderServices orders, IConfiguration configuration)
    {
        _storage = storage;
        _orders = orders;
        _configuration = configuration;
    }

    public Task<int> SweepAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var referenced = _orders.GetAll()
            .Where(order => !string.IsNullOrWhiteSpace(order.DeliveryConfirmationFile))
            .Select(order => order.DeliveryConfirmationFile!)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var minimumAgeDays = Math.Clamp(_configuration.GetValue<int?>("Jobs:OrphanFileMinimumAgeDays") ?? 7, 1, 365);
        return _storage.SweepOrphansAsync(referenced, TimeSpan.FromDays(minimumAgeDays), cancellationToken);
    }
}
