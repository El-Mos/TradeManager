namespace TradeManager.Domain.Entities.Companies
{
    public class CompanyContact : BaseEntity
    {
        public int CompanyId { get; set; }
        public Company Company { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? JobTitle { get; set; }
        public bool IsOwner { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Email { get; set; }
        public string? Notes { get; set; }
        public ICollection<CompanyContactPhone> Phones { get; set; }
            = new List<CompanyContactPhone>();
    }
}
