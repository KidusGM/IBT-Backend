
using System.ComponentModel.DataAnnotations;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.DTOs.Loans
{
    public class CreateCollateralRequest
    {
        [Required]
        public int LoanApplicationId { get; set; }

        [Required]
        [EnumDataType(typeof(CollateralType))]
        public CollateralType Type { get; set; }

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000000000")]
        public decimal EstimatedValue { get; set; }
    }
}
