namespace AlSohba.Application.DTOs.Cases
{
    public class CaseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int? ProjectId { get; set; }
        public List<int> DonatorIds { get; set; } = new();
    }
}
