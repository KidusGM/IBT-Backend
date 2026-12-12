
using System.ComponentModel.DataAnnotations;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Loans
{
    public class ReviewCollateralRequest
    {
        [Required]
        [EnumDataType(typeof(CollateralStatus))]
        public CollateralStatus Status { get; set; }
    }
}
