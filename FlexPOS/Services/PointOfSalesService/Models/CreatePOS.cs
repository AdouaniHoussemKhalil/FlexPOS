namespace FlexPOS.Services.PointOfSalesService.Models
{
    public class CreatePOS
    {
        public Guid TenantId { get; set; }
        public string? Name { get; set; }
    }
}
