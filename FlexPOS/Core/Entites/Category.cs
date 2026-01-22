using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("Categories")]
    public class Category: IEntity
    {
        public Category()
        {
            
        }

        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }  
        public bool IsActive { get; set; }

        public Category(Guid tenantId, string name, bool isActive)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Name = name;
            IsActive = isActive;
        }
        public void SetActiveStatus(bool isActive)
        {
            IsActive = isActive;
        }
    }
}
