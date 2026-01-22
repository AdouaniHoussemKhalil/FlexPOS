namespace FlexPOS.Services.PointOfSalesServiceSession.Models
{
    public class UpdatePOSSession
    {
        public Guid SessionId { get; set; }
        public Guid? ServerId { get; set; }
        public decimal? CashStart { get; set; }
        public decimal? CashEnd { get; set; }
    }
}
