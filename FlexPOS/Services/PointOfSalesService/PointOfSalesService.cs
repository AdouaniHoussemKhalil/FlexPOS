using FlexPOS.Services.PointOfSalesService;
using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.PointOfSalesService.Models;

namespace FlexPOS.Services.PointOfSales
{
    public class PointOfSalesService : IPointOfSalesService
    {
        private readonly IRepo<POS> _posRepo;

        public PointOfSalesService(IRepo<POS> posRepo)
        {
            _posRepo = posRepo ?? throw new ArgumentNullException(nameof(posRepo));
        }

        public POS Create(CreatePOS createPOS)
        {
            ArgumentNullException.ThrowIfNull(createPOS);
            var pos = new POS(createPOS.TenantId, createPOS.Name);
            _posRepo.Add(pos);
            return pos;
        }

        public POS GetById(Guid id)
        {
            return _posRepo.GetFirstOrDefault(x => x.Id == id) ??
                   throw new ArgumentException("POS not found", nameof(id));
        }

        public IEnumerable<POS> GetAll()
        {
            return _posRepo.GetAll();
        }

        public IEnumerable<POS> Filter(Func<POS, bool> predicate)
        {
            return _posRepo.Filter(predicate);
        }

        public POS Update(UpdatePOS updatePOS)
        {
            ArgumentNullException.ThrowIfNull(updatePOS);
            var pos = GetById(updatePOS.POSId);
            pos.Name = updatePOS.Name ?? pos.Name;
            _posRepo.Update(pos);
            return pos;
        }

        public void Delete(Guid id)
        {
            var pos = GetById(id);
            _posRepo.Delete(pos);
        }
    }
}