
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Models.Records
{
    public class Customer
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        public CustomerStatus Status { get; set; } = CustomerStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
