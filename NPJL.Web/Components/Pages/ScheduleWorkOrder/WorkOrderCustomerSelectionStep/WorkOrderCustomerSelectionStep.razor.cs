using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using NPJL.Application.DTOs.Customers;
using NPJL.Web.Services;

namespace NPJL.Web.Components.Pages.ScheduleWorkOrder.WorkOrderCustomerSelectionStep
{
    public partial class WorkOrderCustomerSelectionStep : ComponentBase
    {
        [Inject]
        private IJSRuntime JSRuntime { get; set; } = default!;

        [Inject]
        private CustomerApiService CustomerApiService { get; set; } = default!;

        [Parameter]
        public int? CustomerId { get; set; }

        [Parameter]
        public EventCallback<int?> OnCustomerSelected { get; set; }

        public string SearchText { get; set; } = String.Empty;

        private CancellationTokenSource? _searchCancellationTokenSource = null;

        private List<CustomerSearchResultDto> _customerSearchResultDtos = new();

        private SelectedCustomer? _selectedCustomer = null;

        public async Task NotifyCustomerSelected(int? customerId)
        {
            await OnCustomerSelected.InvokeAsync(customerId);
        }

        private async Task OnSearchTextChangedAsync()
        {
            _searchCancellationTokenSource?.Cancel();
            _searchCancellationTokenSource = new CancellationTokenSource();
            CancellationToken searchCancellationToken = _searchCancellationTokenSource.Token;

            try
            {
                await Task.Delay(250, searchCancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (SearchText.Length < 2)
            {
                _customerSearchResultDtos.Clear();
                return;
            }

            try
            {
                _customerSearchResultDtos = await CustomerApiService.SearchCustomersAsync(SearchText, searchCancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (HttpRequestException)
            {
                _customerSearchResultDtos.Clear();
                return;
            }
        }

        private async Task OnCustomerInputChanged()
        {
            var customer = _customerSearchResultDtos.FirstOrDefault(c => 
                {
                    string customerDatalistEntry = c.Name;

                    if (c.Emails.Count > 0)
                        customerDatalistEntry = customerDatalistEntry + " • " + c.Emails[0];

                    return customerDatalistEntry.Equals(SearchText, StringComparison.Ordinal);
                });

            if (customer is not null)
            {
                _selectedCustomer = new SelectedCustomer
                {
                    Id = customer.Id,
                    Name = customer.Name,
                    Emails = customer.Emails.ToArray()
                };

                await NotifyCustomerSelected(customer.Id);

                SearchText = string.Empty;
            }
        }

        private async Task RemoveSelectedCustomer()
        {
            bool userWantsToUnsetCustomer = await JSRuntime.InvokeAsync<bool>("confirm", "Are you sure you want to unset this choice of customer?");

            if (userWantsToUnsetCustomer is false)
                return;

            _selectedCustomer = null;
            await NotifyCustomerSelected(null);
        }
    }
}
