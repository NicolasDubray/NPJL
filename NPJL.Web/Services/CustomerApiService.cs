using NPJL.Application.DTOs.Bookings;
using NPJL.Application.DTOs.Customers;

namespace NPJL.Web.Services
{
    public class CustomerApiService(AuthService _authService)
    {
        public async Task<List<CustomerSearchResultDto>> SearchCustomersAsync(string query, CancellationToken cancellationToken)
        {
            var client = _authService.CreateAuthenticatedClient();

            var response = await client.GetAsync($"api/Customers/search?query={Uri.EscapeDataString(query)}", cancellationToken);

            response.EnsureSuccessStatusCode();

            var matchingCustomers = await response.Content.ReadFromJsonAsync<List<CustomerSearchResultDto>>(cancellationToken)
                ?? throw new InvalidOperationException("Customer search API returned a null response.");

            return matchingCustomers;
        }
    }
}
