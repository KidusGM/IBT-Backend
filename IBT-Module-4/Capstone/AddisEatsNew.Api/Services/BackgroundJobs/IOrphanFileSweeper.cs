namespace AddisEatsNew.Api.Services.BackgroundJobs;

public interface IOrphanFileSweeper
{
    Task<int> SweepAsync(CancellationToken cancellationToken);
}
