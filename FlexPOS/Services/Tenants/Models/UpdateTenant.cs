using FlexPOS.Core.Enums;

namespace FlexPOS.Services.Tenants.Models
{
    public class UpdateTenant
    {
        public Guid TenantId { get; set; }
        public BusinessType? BusinessType { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Currency { get; set; }
        public Language? Language { get; set; }
        public string? LogoUrl { get; set; }
    }
}
