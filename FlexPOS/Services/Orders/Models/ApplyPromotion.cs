namespace FlexPOS.Services.Orders.Models
{
    public class ApplyPromotion
    {
        public Guid OrderId { get; set; }
        public Guid PromotionCodeId { get; set; }
        public decimal DiscountRate { get; set; }
    }
}
