using NPJL.Application.DTOs.Bookings;

namespace NPJL.Web.Services;

public class BookingApiService(AuthService authService)
{
    public async Task<BookingDto?> GetByIdAsync(int id) // TODO: Make use of or remove?
    {
        var client = authService.CreateAuthenticatedClient();

        return await client.GetFromJsonAsync<BookingDto>(
            $"api/Bookings/{id}");

        // TODO: Handle 404 rather than return null?
    }

    public async Task<List<BookingDto>> GetMyBookingsAsync()
    {
        var client = authService.CreateAuthenticatedClient();

        var bookings = await client.GetFromJsonAsync<List<BookingDto>>(
            "api/Bookings/my");

        return bookings ?? [];
    }

    public async Task<BookingDto?> Create(CreateBookingDto createBookingDto)
    {
        var client = authService.CreateAuthenticatedClient();

        var response = await client.PostAsJsonAsync("api/Bookings", createBookingDto);

        if (response.IsSuccessStatusCode)
        {
            var bookingDto = await response.Content.ReadFromJsonAsync<BookingDto>();

            return bookingDto;
        }
        else
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(error, null, response.StatusCode);
        }
    }
}
