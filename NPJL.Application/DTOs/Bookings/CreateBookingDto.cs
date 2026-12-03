using System.ComponentModel.DataAnnotations;

namespace NPJL.Application.DTOs.Bookings
{
    public sealed record CreateBookingDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;
        [Required]
        public int? CustomerId { get; set; }
        [MinLength(1, ErrorMessage = "At least one scheduled assignment is required.")]
        public List<CreateScheduledAssignmentDto> ScheduledAssignments { get; set; } = new();
    }
}
