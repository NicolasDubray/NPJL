
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NPJL.Application.DTOs.Employees;
using NPJL.Application.Services;
using NPJL.Infrastructure.Identity;
using System.Security.Claims;

namespace NPJL.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _employeeService;
        private readonly UserManager<ApplicationUser> _userManager;
        
        public EmployeesController(
            EmployeeService employeeService,
            UserManager<ApplicationUser> userManager)
        {
            _employeeService = employeeService;
            _userManager = userManager;
        }

        // Hämtar samtliga anställda.
        // Endast administratörer får använda denna metod.
        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _employeeService.GetAllDetailsAsync();

            return Ok(employees);
        }

        // Hämtar en anställd via ID.
        // Administratörer får hämta valfri anställd.
        // Övriga användare får endast hämta sina egna uppgifter.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            
            // Administratörer får tillgång till alla anställda.
            if (!User.IsInRole("Administrator"))
            {
                // Hämtar den inloggade användarens EmployeeId.
                var currentEmployeeId = await GetCurrentEmployeeIdAsync();

                // Användaren saknar koppling till en anställd.
                if (currentEmployeeId == null)
                {
                    return Forbid();
                }

                // Kontrollerar att användaren endast hämtar sina egna uppgifter.
                if (currentEmployeeId.Value != id)
                {
                    return Forbid();
                }
            }

            var employee = await _employeeService.GetDetailsByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }
        // Hämtar detaljerad information om en anställd,
        // inklusive tillhörande kontaktuppgifter, anställningar,
        // frånvaro, tidrapporter samt Team- och orderkopplingar.
        //
        // Administratörer får hämta valfri anställd.
        // Övriga användare får endast hämta sina egna uppgifter.
        [HttpGet("{id:int}/details")]
        public async Task<IActionResult> GetDetails(int id)
        {
            // Administratörer får tillgång till alla anställda.
            if (!User.IsInRole("Administrator"))
            {
                // Hämtar den inloggade användarens EmployeeId.
                var currentEmployeeId = await GetCurrentEmployeeIdAsync();

                // Användaren saknar koppling till en anställd.
                if (currentEmployeeId == null)
                {
                    return Forbid();
                }

                // Kontrollerar att användaren endast hämtar sina egna uppgifter.
                if (currentEmployeeId.Value != id)
                {
                    return Forbid();
                }
            }

            // Hämtar den anställdes information inklusive relationer.
            var employee = await _employeeService.GetDetailsWithRelationsByIdAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        // Hämtar detaljerad information om den inloggade anställda.
        // Användaren behöver inte ange sitt eget EmployeeId.
        [HttpGet("me/details")]
        public async Task<IActionResult> GetMyDetails()
        {
            var currentEmployeeId = await GetCurrentEmployeeIdAsync();

            // Användaren saknar koppling till en anställd.
            if (currentEmployeeId == null)
            {
                return Forbid();
            }

            var employee = await _employeeService.GetDetailsWithRelationsByIdAsync(
                currentEmployeeId.Value);

            if (employee == null)
            {
                return NotFound();
            }

            return Ok(employee);
        }

        // Hämtar EmployeeId för den inloggade användaren.
        private async Task<int?> GetCurrentEmployeeIdAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return null;
            }
            
            var user = await _userManager.FindByIdAsync(userId);
            
            return user?.EmployeeId;
        }
        // Hämtar samtliga aktiva anställda.
        // Endast administratörer får använda denna metod.
        [HttpGet("active")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> GetAllActive()
        {
            var employees = await _employeeService.GetAllActiveDetailsAsync();

            return Ok(employees);
        }

        // Updates an employee's active status.
        // Only administrators can use this endpoint.
        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateEmployeeStatus(
            int id,
            [FromBody] UpdateEmployeeStatusDto request)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid employee ID.");
            }

            try
            {
                var updated = await _employeeService.UpdateEmployeeStatusAsync(
                    id,
                    request);

                if (!updated)
                {
                    return NotFound("Employee not found.");
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Uppdaterar en anställds semesterdagar.
        // Endast administratörer får använda denna metod.
        [HttpPut("{id:int}/vacation-days")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> UpdateVacationDays(
            int id,
            [FromBody] UpdateVacationDaysDto request)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid employee ID.");
            }

            try
            {
                var updated = await _employeeService.UpdateVacationDaysAsync(
                    id,
                    request);

                if (!updated)
                {
                    return NotFound("Employee not found.");
                }
                
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Employee,Administrator")]
        [HttpGet("search")]
        public async Task<ActionResult<IReadOnlyList<EmployeeSearchResultDto>>> SearchEmployees([FromQuery] string query)
        {
            var matchingEmployees = await _employeeService.SearchEmployeesAsync(query);

            return Ok(matchingEmployees);
        }

    }
}
