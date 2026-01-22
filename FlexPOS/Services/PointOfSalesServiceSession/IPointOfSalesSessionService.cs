using FlexPOS.Core.Entites;
using FlexPOS.Services.PointOfSalesServiceSession.Models;

namespace FlexPOS.Services.PointOfSalesServiceSession
{
    public interface IPOSSessionService
    {
        POSSession Create(CreatePOSSession createPOSSession);
        POSSession GetById(Guid id);
        IEnumerable<POSSession> GetAll();
        IEnumerable<POSSession> Filter(Func<POSSession, bool> predicate);
        POSSession Update(UpdatePOSSession updatePOSSession);
        void Delete(Guid id);

        // Retourne la session ouverte pour un POS (tenant-scoped) ou null si aucune
        POSSession? GetOpenSession(Guid posId, Guid tenantId);

        // Ouvre une session (définit cash start et openedAt)
        POSSession OpenSession(Guid sessionId, decimal cashStart, Guid tenantId);

        // Ferme une session (définit cash end, closedAt, calcule différence)
        POSSession CloseSession(Guid sessionId, decimal cashEnd, Guid tenantId);
    }
}
