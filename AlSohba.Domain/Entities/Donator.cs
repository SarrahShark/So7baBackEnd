// AlSohba.Domain/Entities/Donator.cs
using System.Collections.Generic;

namespace AlSohba.Domain.Entities
{
    public class Donator
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;
        public string Code { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;

        public ICollection<CaseDonator> CaseDonators { get; set; }
            = new List<CaseDonator>();
    }


}
