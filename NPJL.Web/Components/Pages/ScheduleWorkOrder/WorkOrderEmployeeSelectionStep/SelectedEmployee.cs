namespace NPJL.Web.Components.Pages.ScheduleWorkOrder.WorkOrderEmployeeSelectionStep
{
    public sealed record SelectedEmployee
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public IReadOnlyList<string> Emails { get; init; } = Array.Empty<string>();
    }
}
