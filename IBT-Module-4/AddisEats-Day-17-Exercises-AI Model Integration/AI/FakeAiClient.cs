namespace AddisEats_Day_5_RestaurantService.AI;

public sealed class FakeAiClient : IAiClient
{
    public Task<Result<Classification>> ClassifyComplaintAsync(
        string complaintText,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            Result<Classification>.Ok(new Classification("Other", 0.0m)));
    }
}
