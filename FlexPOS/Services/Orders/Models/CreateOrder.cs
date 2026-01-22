using FlexPOS.Core.Enums;

namespace FlexPOS.Services.Orders.Models
{
    public class CreateOrder
    {
        public Guid TenantId { get; set; }
        public Guid POSId { get; set; }
        public Guid ServerId { get; set; }
        public Guid? PromotionCodeId { get; set; }
        public OrderType orderType { get; set; }
        public PaymentMethod paymentMethod { get; set; }
    }
}
