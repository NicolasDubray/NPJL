using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using NPJL.Application.DTOs.Bookings;
using NPJL.Web.Services;

namespace NPJL.Web.Components.Pages.ScheduleWorkOrder
{
    public partial class ScheduleWorkOrder
    {
        [Inject]
        private BookingApiService BookingApiService { get; set; } = default!;
        private CreateBookingDto Model { get; set; } = new();
        private EditContext EditContext { get; set; } = default!;
        private string ErrorMessage { get; set; } = string.Empty;

        protected override void OnInitialized()
        {
            EditContext = new EditContext(Model);

            EditContext.OnFieldChanged += HandleFieldChanged;

            base.OnInitialized();
        }

        private void HandleFieldChanged(object? sender, FieldChangedEventArgs e)
        {
            if (e.FieldIdentifier.FieldName == "CustomerId")
            {
                ErrorMessage = String.Empty;
            }
        }
    }
 }
