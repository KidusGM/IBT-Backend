namespace AddisEats_Day_5_RestaurantService.AI;

public interface IAiClient
{
    Task<Result<Classification>> ClassifyComplaintAsync(
        string complaintText,
        CancellationToken cancellationToken = default);
}
