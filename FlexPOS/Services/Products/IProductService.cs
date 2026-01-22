using FlexPOS.Core.Entites;
using FlexPOS.Services.Products.Models;

namespace FlexPOS.Services.Products
{
    public interface IProductService
    {
        Product Create(CreateProduct createProduct);
        Product SetActivationStatus(bool isActive, Guid productId, Guid tenantId);
        Product GetById(Guid id);
        Product Update(UpdateProduct updateProduct);
        IEnumerable<Product> Filter(Func<Product, bool> predicate);
        void Delete(Guid id);
    }
}
