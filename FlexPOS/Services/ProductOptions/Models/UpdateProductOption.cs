namespace FlexPOS.Services.ProductOptions.Models
{
    public class UpdateProductOption
    {
        public Guid ProductOptionId { get; set; }
        public string? Name { get; set; }
        public decimal? ExtraPrice { get; set; }
    }
}
