namespace FlexPOS.Services.PointOfSalesServiceSession.Models
{
    public class CreatePOSSession
    {
        public Guid TenantId { get; set; }
        public Guid POSId { get; set; }
        public Guid ServerId { get; set; }
    }
}
