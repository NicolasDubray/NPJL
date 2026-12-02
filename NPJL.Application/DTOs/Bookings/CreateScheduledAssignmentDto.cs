namespace NPJL.Application.DTOs.Bookings
{
    public sealed record CreateScheduledAssignmentDto
    {
        public DateOnly Date { get; set; }
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }
        public int EmployeeId { get; set; }
    }
}
