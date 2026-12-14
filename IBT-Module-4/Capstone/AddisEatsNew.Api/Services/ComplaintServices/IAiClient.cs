using AddisEatsNew.Api.Common;
using AddisEatsNew.Api.Models.Complaints;
namespace AddisEatsNew.Api.Services.ComplaintServices;
public interface IAiClient
{
    Task<Result<Classification>> ClassifyComplaintAsync(string complaintText, CancellationToken cancellationToken);
}
