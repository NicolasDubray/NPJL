namespace NPJL.Domain.Entities
{
    public class ScheduledAssignment
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Start { get; set; }
        public TimeOnly End { get; set; }

        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
    }
}
