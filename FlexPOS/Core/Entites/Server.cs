using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("Servers")]
    public class Server: IEntity
    {
        public Server()
        {
            
        }
        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid TenantId { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public Server(Guid tenantId ,string name)
        {
            Id = Guid.NewGuid();
            Name = name;
            TenantId = tenantId;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
