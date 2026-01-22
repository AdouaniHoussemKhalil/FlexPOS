using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("ProductsOptions")]
    public class ProductOption: IEntity
    {
        public ProductOption()
        {
            
        }

        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Name { get; set; }           
        public decimal ExtraPrice { get; set; }

        public ProductOption(Guid productId, string name, decimal extraPrice)
        {
            Id = Guid.NewGuid();
            ProductId = productId;
            Name = name;
            ExtraPrice = extraPrice;
        }
    }
}
