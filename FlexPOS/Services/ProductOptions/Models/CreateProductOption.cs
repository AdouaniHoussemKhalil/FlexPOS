namespace FlexPOS.Services.ProductOptions.Models
{
    public class CreateProductOption
    {
        public Guid ProductId { get; set; }
        public string Name { get; set; }
        public decimal ExtraPrice { get; set; }
    }
}
