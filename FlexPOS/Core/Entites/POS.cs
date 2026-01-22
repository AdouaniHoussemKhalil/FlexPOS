using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("PointsOfSales")]
    public class POS: IEntity
    {
        public POS()
        {
            
        }

        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }

        public POS(Guid tenantId, string? name)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            Name = name ?? "Main POS";
            CreatedAt = DateTime.UtcNow;
        }
    }
}
