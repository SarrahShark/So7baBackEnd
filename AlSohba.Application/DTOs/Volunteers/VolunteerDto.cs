namespace AlSohba.Application.DTOs.Volunteers
{
    public class VolunteerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Skills { get; set; } = null!;
    }
}
