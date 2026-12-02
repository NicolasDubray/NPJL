using NPJL.Application.DTOs.Bookings;

namespace NPJL.Application.Interfaces
{
    public interface IBookingService
    {
        Task<BookingDto?> CreateAsync(CreateBookingDto createBookingDto);
        Task<BookingDto?> GetByIdAsync(int id);        
        Task<List<BookingDto>> GetByCustomerIdAsync(int customerId);
    }
}
