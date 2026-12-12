
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MicroFinance.Api.DTOs.Customers;
using MicroFinance.Api.Services;

namespace MicroFinance.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _customerService;

        public CustomerController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        // GET: api/v1/Customer?pageNumber=1&pageSize=10
        [HttpGet]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetAllCustomers(
            int pageNumber = 1,
            int pageSize = 10)
        {
            var customers = _customerService.GetAllCustomers();

            var response = customers.Select(c => new CustomerResponse
            {
                Id = c.Id,
                UserId = c.UserId,
                FirstName = c.FirstName,
                LastName = c.LastName,
                PhoneNumber = c.PhoneNumber,
                Address = c.Address,
                DateOfBirth = c.DateOfBirth,
                Status = c.Status,
                CreatedAt = c.CreatedAt
            });

            var pagedResponse = PaginationService.Paginate(
                response,
                pageNumber,
                pageSize);

            return Ok(pagedResponse);
        }

        // GET: api/v1/Customer/1
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult GetCustomerById(int id)
        {
            var customer = _customerService.GetCustomerById(id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Customer not found."
                });
            }

            var response = new CustomerResponse
            {
                Id = customer.Id,
                UserId = customer.UserId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                DateOfBirth = customer.DateOfBirth,
                Status = customer.Status,
                CreatedAt = customer.CreatedAt
            };

            return Ok(response);
        }

        // POST: api/v1/Customer
        [HttpPost]
        [Authorize(Roles = "Admin,LoanOfficer")]
        public IActionResult CreateCustomer(CreateCustomerRequest request)
        {
            var customer = _customerService.CreateCustomer(request);

            if (customer == null)
            {
                return BadRequest(new
                {
                    message = "Invalid user, inactive account, or customer profile already exists."
                });
            }

            var response = new CustomerResponse
            {
                Id = customer.Id,
                UserId = customer.UserId,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                DateOfBirth = customer.DateOfBirth,
                Status = customer.Status,
                CreatedAt = customer.CreatedAt
            };

            return CreatedAtAction(
                nameof(GetCustomerById),
                new { id = customer.Id },
                response
            );
        }
    }
}
