using System.ComponentModel.DataAnnotations;
using NPJL.Application.DTOs.Bookings;
using NPJL.Application.Interfaces;
using NPJL.Domain.Entities;

namespace NPJL.Application.Services
{
    public class BookingService(IBookingRepository _bookingRepository, ICustomerRepository _customerRepository) : IBookingService
    {
        public async Task<BookingDto?> GetByIdAsync(int id)
        {
            var requestedBooking = await _bookingRepository.GetByIdWithScheduledAssignmentsAsync(id);

            if (requestedBooking is not null)
            {
                BookingDto requestedBookingDto = new()
                {
                    Id = requestedBooking.Id,
                    Title = requestedBooking.Title,
                    Status = requestedBooking.Status.ToString(),
                    CustomerId = requestedBooking.CustomerId,
                    ScheduledAssignments = requestedBooking.ScheduledAssignments.Select(a => new ScheduledAssignmentDto
                    {
                        Id = a.Id,
                        Date = a.Date,
                        Start = a.Start,
                        End = a.End,
                        EmployeeId = a.EmployeeId
                    }).ToList()
                };

                return requestedBookingDto;
            }

            return null;
        }
        public async Task<List<BookingDto>> GetByCustomerIdAsync(int customerId)
        {
            var bookings = await _bookingRepository.GetByCustomerIdAsync(customerId);

            return bookings.Select(b => new BookingDto
            {
                Id = b.Id,
                Title = b.Title,
                CustomerId = b.CustomerId,
                Status = b.Status.ToString(),
                ScheduledAssignments = b.ScheduledAssignments.Select(a => new ScheduledAssignmentDto
                {
                    Id = a.Id,
                    Date = a.Date,
                    Start = a.Start,
                    End = a.End,
                    EmployeeId = a.EmployeeId
                }).ToList()
            }).ToList();
        }

        public async Task<BookingDto?> CreateAsync(CreateBookingDto createBookingDto)
        {
            if (createBookingDto.ScheduledAssignments is not { Count: > 0 })
                throw new ValidationException("At least one scheduled assignment is required.");

            if (createBookingDto.CustomerId == null)
                return null;

            var specifiedCustomer = await _customerRepository.GetByIdAsync(createBookingDto.CustomerId.Value);

            if (specifiedCustomer is not null)
            {
                Booking booking = new()
                {
                    Title = createBookingDto.Title,
                    CustomerId = createBookingDto.CustomerId.Value,
                    ScheduledAssignments = createBookingDto.ScheduledAssignments.Select(a => new ScheduledAssignment
                    {
                        Date = a.Date,
                        Start = a.Start,
                        End = a.End,
                        EmployeeId = a.EmployeeId
                    }).ToList()
                };

                Booking createdBooking = await _bookingRepository.CreateAsync(booking);

                await _bookingRepository.SaveChangesAsync();

                BookingDto createdBookingDto = new()
                {
                    Id = createdBooking.Id,
                    Title = createdBooking.Title,
                    Status = createdBooking.Status.ToString(),
                    CustomerId = createdBooking.CustomerId
                };

                return createdBookingDto;
            }

            return null;
        }
    }
}
