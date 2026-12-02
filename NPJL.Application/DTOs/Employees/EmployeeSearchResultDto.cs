namespace NPJL.Application.DTOs.Employees
{
    public sealed record EmployeeSearchResultDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public IReadOnlyList<string> Emails { get; set; } = new List<string>();
    }
}
