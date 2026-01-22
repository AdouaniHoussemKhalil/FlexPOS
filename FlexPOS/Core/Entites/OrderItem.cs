using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("OrderItems")]
    public class OrderItem: IEntity
    {
        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string? TaxRuleName { get; set; }
        public decimal? TaxRate { get; set; }  
        public decimal Total => Price * Quantity;
        public decimal TaxAmount => TaxRate.HasValue ? Total * TaxRate.Value : 0;
        public decimal TotalWithTax => Total + TaxAmount;

        public OrderItem(Guid orderId, Guid productId, string name, decimal price, int quantity, string? taxRuleName, decimal? taxRate)
        {
            Id = Guid.NewGuid();
            OrderId = orderId;
            ProductId = productId;
            Name = name;
            Price = price;
            Quantity = quantity;
            TaxRuleName = taxRuleName;
            TaxRate = taxRate;
        }
    }

}
