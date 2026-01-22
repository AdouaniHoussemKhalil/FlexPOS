using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("TaxRules")]
    public class TaxRule: IEntity
    {
        public TaxRule()
        {
            
        }
        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }       
        public decimal Rate { get; set; }         
        public bool AppliesToProducts { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } 

        public TaxRule(Guid tenantId, string name, decimal rate, bool appliesToProducts, bool isActive)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Name = name;
            Rate = rate;
            AppliesToProducts = appliesToProducts;
            IsActive = isActive;
            CreatedAt = DateTime.UtcNow;
        }

        public void SetActiveStatus(bool isActive)
        {
            IsActive = isActive;
        }   
    }
}


