namespace NPJL.Web.Models
{
    public class CalendarEvent
    {
        public int Id { get; set; }
        public string Title { get; set; } = String.Empty;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
