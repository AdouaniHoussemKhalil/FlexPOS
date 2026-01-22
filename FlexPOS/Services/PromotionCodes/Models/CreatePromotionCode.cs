namespace FlexPOS.Services.PromotionCodes.Models
{
    public class CreatePromotionCode
    {
        public Guid TenantId { get; set; }
        public string? Code { get; set; }
        public decimal DiscountRate { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
