using FlexPOS.Core.Enums;
using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("Tenants")]
    public class Tenant: IEntity
    {
        public Tenant()
        {
            
        }
        [PrimaryKey]
        public Guid Id { get; set; }
        public string Code { get; set; }
        public BusinessType BusinessType { get; set; }
        public string? Address { get; set; }        
        public string? Phone { get; set; }        
        public string Email { get; set; }        
        public string Currency { get; set; }  = "DT";
        public Language Language { get; set; } = Language.AR;
        public string ? LogoUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }   

        public Tenant(string code,string email ,BusinessType businessType, string? phoneNumber, string? logoUrl, string? currency, Language? language)
        {
            Id = Guid.NewGuid();
            Code = code;
            BusinessType = businessType;
            Email = email;
            Currency = currency ?? "DT";
            Language = language ?? Language.AR;
            Phone = phoneNumber;
            LogoUrl = logoUrl;  
            IsActive = false;
            CreatedAt = DateTime.UtcNow;
        }

        public void Complete()
        {
            IsActive = true;
        }
    }
}
