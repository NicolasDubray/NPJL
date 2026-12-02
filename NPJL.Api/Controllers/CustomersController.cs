
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPJL.Application.DTOs.Customers;
using NPJL.Application.Services;
using System.Security.Claims;

namespace NPJL.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CustomersController(CustomerService customerService) : ControllerBase
    {
        // Hämtar profilen för den inloggade kunden.
        [HttpGet("my")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<CustomerDto>> GetMyProfile()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(email))
            {
                return Unauthorized();
            }

            try
            {
                var customer = await customerService.GetProfileByEmailAsync(email);

                return Ok(customer);
            }
            catch (Exception)
            {
                return NotFound();
            }
        }

        [Authorize(Roles = "Employee,Administrator")]
        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyList<CustomerSearchResultDto>>> SearchCustomers([FromQuery] string query)
        {
            var matchingCustomers = await customerService.SearchCustomersAsync(query);

            return Ok(matchingCustomers);
        }
    }
}