using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("PromotionsCodes")]
    public class PromotionCode: IEntity
    {
        public PromotionCode()
        {
            
        }

        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Code { get; set; }
        public decimal DiscountRate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public PromotionCode(Guid tenantId,string code, decimal discountRate)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Code = code;
            DiscountRate = discountRate;
            CreatedAt = DateTime.Now;
        }
    }
}
