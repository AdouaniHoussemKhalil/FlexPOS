namespace FlexPOS.Services.PromotionCodes.Models
{
    public class UpdatePromotionCode
    {
        public Guid PromotionCodeId { get; set; }
        public string? Code { get; set; }
        public decimal? DiscountRate { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
