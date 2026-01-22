namespace FlexPOS.Services.Categories.Models
{
    namespace FlexPOS.Services.Categories.Models
    {
        public class UpdateCategory
        {
            public Guid CategoryId { get; set; }
            public Guid TenantId { get; set; }
            public string? Name { get; set; }
            public bool? IsActive { get; set; }
        }
    }
}
