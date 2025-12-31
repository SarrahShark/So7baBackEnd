// AlSohba.Domain/Entities/CaseDonator.cs
namespace AlSohba.Domain.Entities
{
    public class CaseDonator
    {
        public int CaseId { get; set; }
        public Case Case { get; set; } = null!;

        public int DonatorId { get; set; }
        public Donator Donator { get; set; } = null!;
    }


}
