using FlexPOS.Core.Enums;
using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("Orders")]
    public class Order: IEntity
    {
        public Order()
        {
            
        }
        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid TenantId { get; set; } 
        public Guid ServerId { get; set; }
        public Guid POSId { get; set; }
        public Guid? PromotionCodeId { get; set; }

        public DateTime Date { get; set; }
        public OrderType Type { get; set; }           
        public PaymentMethod PaymentMethod { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DiscountAmount { get; set; } = 0;
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public string Status { get; set; }
        public Order(
            Guid tenantId,
            Guid serverId,
            Guid posId,
            OrderType type,
            string status = "pending",
            PaymentMethod paymentMethod = PaymentMethod.Cash
            )
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            ServerId = serverId;
            POSId = posId;
            Type = type;
            Status = status;
            PaymentMethod = paymentMethod;
            Date = DateTime.UtcNow;
        }
            
        public void CalculateTotals()
        {
            TotalAmount = OrderItems.Sum(x => x.TotalWithTax);
            PaidAmount = TotalAmount - DiscountAmount;
        }


        public void ApplyPromotion(Guid promotionCodeId, decimal discountAmount)
        {
            PromotionCodeId = promotionCodeId;
            DiscountAmount = discountAmount;
            PaidAmount -= discountAmount;
            if (PaidAmount < 0)
            {
                PaidAmount = 0;
            }
        }
    }
}
