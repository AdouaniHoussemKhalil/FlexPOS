using FlexPOS.Services.PointOfSalesService.Models;
using FlexPOS.Core.Entites;


namespace FlexPOS.Services.PointOfSalesService
{
    public interface IPointOfSalesService
    {
        POS Create(CreatePOS createPOS);
        POS GetById(Guid id);
        IEnumerable<POS> GetAll();
        IEnumerable<POS> Filter(Func<POS, bool> predicate);
        POS Update(UpdatePOS updatePOS);
        void Delete(Guid id);
    }
}
