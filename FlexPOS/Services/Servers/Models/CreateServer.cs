namespace FlexPOS.Services.Servers.Models
{
    public class CreateServer
    {
        public Guid TenantId { get; set; }
        public string Name { get; set; }
    }
}
