namespace AlSohba.Application.DTOs.Projects
{
    public class CreateProjectDto
    {
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Location { get; set; } = null!;
    }
}
