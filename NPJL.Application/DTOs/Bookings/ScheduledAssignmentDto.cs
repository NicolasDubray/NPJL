namespace NPJL.Application.DTOs.Bookings
{
    public sealed record ScheduledAssignmentDto
    {
        public int Id { get; init; }
        public DateOnly Date { get; init; }
        public TimeOnly Start { get; init; }
        public TimeOnly End { get; init; }
        public int EmployeeId { get; init; }
    }
}
