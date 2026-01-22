using FlexPOS.Core.Enums;
using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("Products")]
    public class Product: IEntity
    {
        public Product()
        {
            
        }

        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }  
        public Guid? TaxRuleId { get; set; }
        public string Name { get; set; }           
        public decimal Price { get; set; }  
        public int? StockQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public UnitType UnitType { get; set; }      
        public Guid? CategoryId { get; set; }     
        public bool IsActive { get; set; }         
        public DateTime CreatedAt { get; set; }

        public Product(Guid tenantId, string name, decimal price, string? imageUrl, int? quantity ,UnitType unitType,bool isActive ,Guid? categoryId, Guid? taxRuleId)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Name = name;
            Price = price;
            ImageUrl = imageUrl;
            UnitType = unitType;
            IsActive = isActive;
            CategoryId = categoryId;
            TaxRuleId = taxRuleId;
            StockQuantity = quantity;
        }

        public void SetActiveStatus(bool isActive)
        {
            IsActive = isActive;
        }

        public void UpdateStock(int quantity)
        {
            if (StockQuantity.HasValue)
            {
                StockQuantity += quantity;
            }
        }

        public void DecreaseStock(int quantity)
        {
            if (StockQuantity.HasValue && StockQuantity.Value >= quantity)
            {
                StockQuantity -= quantity;
            }
        }
    }
}
