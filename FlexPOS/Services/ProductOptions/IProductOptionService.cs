using FlexPOS.Core.Entites;
using FlexPOS.Services.ProductOptions.Models;

namespace FlexPOS.Services.ProductOptions
{
    public interface IProductOptionService
    {
        ProductOption Create(CreateProductOption createProductOption);
        ProductOption GetById(Guid id);
        IEnumerable<ProductOption> GetByProductId(Guid productId);
        IEnumerable<ProductOption> GetAll();
        IEnumerable<ProductOption> Filter(Func<ProductOption, bool> predicate);
        ProductOption Update(UpdateProductOption updateProductOption);
        void Delete(Guid id);
    }
}