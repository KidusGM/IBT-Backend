
using System.ComponentModel.DataAnnotations;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Repayments
{
    public class ReviewRepaymentRequest
    {
        [Required]
        [EnumDataType(typeof(RepaymentStatus))]
        public RepaymentStatus Status { get; set; }
    }
}
