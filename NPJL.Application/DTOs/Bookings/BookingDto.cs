namespace NPJL.Application.DTOs.Bookings
{
    public sealed record BookingDto
    {
        public int Id { get; init; }
        public string Title { get; init; } = String.Empty;
        public string Status { get; init; } = String.Empty;
        public int CustomerId { get; init; }
        public List<ScheduledAssignmentDto> ScheduledAssignments { get; init; } = new();
    }
}
