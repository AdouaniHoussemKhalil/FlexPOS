using SQLite;

namespace FlexPOS.Core.Entites
{
    [Table("PointsOfSalesSessions")]
    public class POSSession: IEntity
    {
        public POSSession()
        {
            
        }

        [PrimaryKey]
        public Guid Id { get; set; }
        public Guid POSId { get; set; }
        public Guid TenantId { get; set; }
        public Guid ServerId { get; set; }
        public decimal CashTotal { get; set; }
        public DateTime OpenedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public decimal? CashStart { get; set; }
        public decimal? CashEnd { get; set; }


        public void OpenPOS(decimal cashStart)
        {
            CashStart = cashStart;
            OpenedAt = DateTime.UtcNow;
        }

        public void ClosePOS(decimal cashEnd)
        {
            CashEnd = cashEnd;
            ClosedAt = DateTime.UtcNow;
        }

        public POSSession(Guid tenantId, Guid posId, Guid serverId)
        {
            Id = Guid.NewGuid();
            TenantId = tenantId;
            POSId = posId;
            ServerId = serverId;
        }

        public void CalculateCashDifference()
        {
            if (CashStart.HasValue && CashEnd.HasValue)
            {
                CashTotal = CashEnd.Value - CashStart.Value;
            }
            else {
                CashTotal = 0;
            }
        }
    }
}
