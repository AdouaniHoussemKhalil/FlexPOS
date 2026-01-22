using FlexPOS.Core.Enums;

namespace FlexPOS.Services.Products.Models
{
    public class UpdateProduct
    {
        public Guid ProductId { get; set; }
        public Guid TenantId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? StockQuantity { get; set; }
        public UnitType? UnitType { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? TaxRuleId { get; set; }
        public string? ImageUrl { get; set; }
    }
}
