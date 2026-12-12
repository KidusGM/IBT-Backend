
using MicroFinance.Api.Authentication;
using MicroFinance.Api.Models.Records;
using MicroFinance.Api.Models.Types;

namespace MicroFinance.Api.Data
{
    public class DemoDataSeeder
    {
        public static void Seed(
            InMemoryDataStore database,
            PasswordHasher passwordHasher)
        {
            if (database.Users.Count > 0)
            {
                return;
            }

            database.Users.AddRange(new List<User>
            {
                new User
                {
                    Id = 1,
                    FullName = "System Administrator",
                    Email = "admin@microfinance.com",
                    PasswordHash = passwordHasher.HashPassword("Admin123!"),
                    Role = UserRole.Admin
                },

                new User
                {
                    Id = 2,
                    FullName = "Loan Officer",
                    Email = "officer@microfinance.com",
                    PasswordHash = passwordHasher.HashPassword("Officer123!"),
                    Role = UserRole.LoanOfficer
                },

                new User
                {
                    Id = 3,
                    FullName = "Demo Customer",
                    Email = "customer@microfinance.com",
                    PasswordHash = passwordHasher.HashPassword("Customer123!"),
                    Role = UserRole.Customer
                },
                new User
{
    Id = 4,
    FullName = "Abebe Kebede",
    Email = "abebe@microfinance.com",
    PasswordHash = passwordHasher.HashPassword("Abebe123!"),
    Role = UserRole.Customer
}
            });

            database.Customers.Add(new Customer
            {
                Id = 1,
                UserId = 3,
                FirstName = "Demo",
                LastName = "Customer",
                PhoneNumber = "0911000000",
                Address = "Addis Ababa",
                DateOfBirth = new DateTime(1998, 5, 15),
                Status = CustomerStatus.Active
            });
        }
    }
}
