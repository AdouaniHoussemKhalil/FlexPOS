namespace FlexPOS.Services.Categories.Models
{
    public class CreateCategory
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public bool? IsActive { get; set; }
    }
}