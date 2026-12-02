namespace NPJL.Application.DTOs.Customers
{
    public sealed record CustomerSearchResultDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;
        public IReadOnlyList<string> Emails { get; set; } = new List<string>();
    }
}
