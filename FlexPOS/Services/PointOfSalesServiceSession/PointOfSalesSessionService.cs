using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.PointOfSalesServiceSession;
using FlexPOS.Services.PointOfSalesServiceSession.Models;

namespace FlexPOS.Services.POSSessions
{
    public class POSSessionService : IPOSSessionService
    {
        private readonly IRepo<POSSession> _sessionRepo;

        public POSSessionService(IRepo<POSSession> sessionRepo)
        {
            _sessionRepo = sessionRepo ?? throw new ArgumentNullException(nameof(sessionRepo));
        }

        public POSSession Create(CreatePOSSession createPOSSession)
        {
            ArgumentNullException.ThrowIfNull(createPOSSession);
            var session = new POSSession(createPOSSession.TenantId, createPOSSession.POSId, createPOSSession.ServerId);
            _sessionRepo.Add(session);
            return session;
        }

        public POSSession GetById(Guid id)
        {
            return _sessionRepo.GetFirstOrDefault(x => x.Id == id) ??
                   throw new ArgumentException("POS session not found", nameof(id));
        }

        public IEnumerable<POSSession> GetAll()
        {
            return _sessionRepo.GetAll();
        }

        public IEnumerable<POSSession> Filter(Func<POSSession, bool> predicate)
        {
            return _sessionRepo.Filter(predicate);
        }

        public POSSession Update(UpdatePOSSession updatePOSSession)
        {
            ArgumentNullException.ThrowIfNull(updatePOSSession);
            var session = GetById(updatePOSSession.SessionId);
            session.ServerId = updatePOSSession.ServerId ?? session.ServerId;
            if (updatePOSSession.CashStart.HasValue) session.CashStart = updatePOSSession.CashStart;
            if (updatePOSSession.CashEnd.HasValue) session.CashEnd = updatePOSSession.CashEnd;
            // Recalculer le total si les montants sont présents
            session.CalculateCashDifference();
            _sessionRepo.Update(session);
            return session;
        }

        public void Delete(Guid id)
        {
            var session = GetById(id);
            _sessionRepo.Delete(session);
        }

        public POSSession? GetOpenSession(Guid posId, Guid tenantId)
        {
            return _sessionRepo.GetFirstOrDefault(x => x.POSId == posId && x.TenantId == tenantId && x.ClosedAt == null);
        }

        public POSSession OpenSession(Guid sessionId, decimal cashStart, Guid tenantId)
        {
            var session = GetById(sessionId);
            if (session.TenantId != tenantId)
                throw new UnauthorizedAccessException("You do not have permission to open this session.");

            if (session.ClosedAt == null && session.OpenedAt != default && session.CashStart.HasValue)
                throw new InvalidOperationException("Session is already opened.");

            session.OpenPOS(cashStart);
            _sessionRepo.Update(session);
            return session;
        }

        public POSSession CloseSession(Guid sessionId, decimal cashEnd, Guid tenantId)
        {
            var session = GetById(sessionId);
            if (session.TenantId != tenantId)
                throw new UnauthorizedAccessException("You do not have permission to close this session.");

            if (session.ClosedAt != null)
                throw new InvalidOperationException("Session is already closed.");

            session.ClosePOS(cashEnd);
            session.CalculateCashDifference();
            _sessionRepo.Update(session);
            return session;
        }
    }
}