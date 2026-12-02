using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using NPJL.Application.DTOs.Employees;
using NPJL.Web.Services;

namespace NPJL.Web.Components.Pages.ScheduleWorkOrder.WorkOrderEmployeeSelectionStep
{
    public partial class WorkOrderEmployeeSelectionStep : ComponentBase
    {
        [Inject]
        private IJSRuntime JSRuntime { get; set; } = default!;
        [Inject]
        private EmployeeApiService EmployeeApiService { get; set; } = default!;

        [Parameter]
        public EventCallback<List<SelectedEmployee>> OnEmployeesSelected { get; set; }

        public string SearchText { get; set; } = String.Empty;
        private CancellationTokenSource? _searchCancellationTokenSource = null;
        private List<EmployeeSearchResultDto> _employeeSearchResultDtos = new();

        private List<SelectedEmployee> _selectedEmployees = new();

        public async Task NotifyEmployeesSelected()
        {
            await OnEmployeesSelected.InvokeAsync(_selectedEmployees);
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
                _employeeSearchResultDtos.Clear();
                return;
            }

            try
            {
                _employeeSearchResultDtos = await EmployeeApiService.SearchEmployeesAsync(SearchText, searchCancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (HttpRequestException)
            {
                _employeeSearchResultDtos.Clear();
                return;
            }
        }

        private async Task OnEmployeeInputChanged()
        {
            var employee = _employeeSearchResultDtos.FirstOrDefault(c =>
            {
                string employeeDatalistEntry = c.Name;

                if (c.Emails.Count > 0)
                    employeeDatalistEntry = employeeDatalistEntry + " • " + c.Emails[0];

                return employeeDatalistEntry.Equals(SearchText, StringComparison.Ordinal);
            });

            if (employee is not null)
            {
                if (!_selectedEmployees.Any(e => e.Id == employee.Id))
                {
                    _selectedEmployees.Add(new SelectedEmployee
                    {
                        Id = employee.Id,
                        Name = employee.Name,
                        Emails = employee.Emails.ToArray()
                    });

                    await NotifyEmployeesSelected();
                }

                SearchText = string.Empty;
            }
        }

        private async Task RemoveSelectedEmployee(int employeeId)
        {
            bool userWantsToUnsetEmployee = await JSRuntime.InvokeAsync<bool>("confirm", "Are you sure you want to unset this choice of employee?");

            if (userWantsToUnsetEmployee is false)
                return;

            _selectedEmployees.RemoveAll(e => e.Id == employeeId);
            await NotifyEmployeesSelected();
        }
    }
}
