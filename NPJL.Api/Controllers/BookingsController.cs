using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NPJL.Application.DTOs.Bookings;
using NPJL.Application.Interfaces;
using NPJL.Infrastructure.Identity;

namespace NPJL.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(
    IBookingService bookingService,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpGet("my")]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<List<BookingDto>>> GetMyBookings()
    {
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
        {
            return Unauthorized();
        }

        var user = await userManager.FindByIdAsync(userId);

        if (user?.CustomerId == null)
        {
            return NotFound("Customer account not found.");
        }

        var bookings = await bookingService.GetByCustomerIdAsync(
            user.CustomerId.Value);

        return Ok(bookings);
    }

    [HttpGet("{id:int}", Name = "GetBookingById")]
    public async Task<IActionResult> GetById(int id)
    {
        // Call the Application's booking service to get a booking by its id.

        var requestedBooking = await bookingService.GetByIdAsync(id);

        if (requestedBooking is not null)
            return Ok(requestedBooking);

        return NotFound();
    }

    [HttpPost]
    [Authorize(Roles = "Employee,Administrator")]
    public async Task<IActionResult> Create([FromBody] CreateBookingDto createBookingDto)
    {
        try
        {
            var bookingDto = await bookingService.CreateAsync(createBookingDto);

            if (bookingDto is not null)
            {
                return CreatedAtAction(nameof(GetById), new { id = bookingDto.Id }, bookingDto);
            }

            return NotFound(); // Customer not found.
        }
        catch (ValidationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
