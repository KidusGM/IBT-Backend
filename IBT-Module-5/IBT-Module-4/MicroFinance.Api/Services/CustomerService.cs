
using MicroFinance.Api.Data;
using MicroFinance.Api.DTOs.Customers;
using MicroFinance.Api.Models.Records;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Services
{
    public class CustomerService
    {
        private readonly InMemoryDataStore _database;

        public CustomerService(InMemoryDataStore database)
        {
            _database = database;
        }

        public Customer? CreateCustomer(CreateCustomerRequest request)
        {
            // Check whether the user exists and has the Customer role.
            var user = _database.Users.FirstOrDefault(
                u => u.Id == request.UserId &&
                     u.Role == UserRole.Customer &&
                     u.IsActive
            );

            if (user == null)
            {
                return null;
            }

            // Prevent one user from having multiple customer profiles.
            bool alreadyExists = _database.Customers.Any(
                c => c.UserId == request.UserId
            );

            if (alreadyExists)
            {
                return null;
            }

            var customer = new Customer
            {
                Id = _database.Customers.Count == 0
                    ? 1
                    : _database.Customers.Max(c => c.Id) + 1,

                UserId = request.UserId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                DateOfBirth = request.DateOfBirth,
                Status = CustomerStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            _database.Customers.Add(customer);

            return customer;
        }

        public List<Customer> GetAllCustomers()
        {
            return _database.Customers.ToList();
        }

        public Customer? GetCustomerById(int id)
        {
            return _database.Customers.FirstOrDefault(
                c => c.Id == id
            );
        }
    }
}
