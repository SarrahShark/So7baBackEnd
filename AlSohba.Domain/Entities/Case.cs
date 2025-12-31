// AlSohba.Domain/Entities/Case.cs
using System.Collections.Generic;

namespace AlSohba.Domain.Entities
{
    public class Case
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Location { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public ICollection<CaseDonator> CaseDonators { get; set; }
            = new List<CaseDonator>();
    }


}
