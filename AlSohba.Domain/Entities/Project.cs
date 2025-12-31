using AlSohba.Domain.Entities;
namespace AlSohba.Domain.Entities
{
    public class Project
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Location { get; set; } = null!;

        public ICollection<VolunteerProject> VolunteerProjects { get; set; }
            = new List<VolunteerProject>();

        public ICollection<Case> Cases { get; set; }
            = new List<Case>();
    }
}
