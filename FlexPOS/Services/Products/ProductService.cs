using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.Products.Models;

namespace FlexPOS.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IRepo<Product> _productRepo;
        public ProductService(IRepo<Product> productRepo)
        {
            _productRepo = productRepo;
        }
        public Product Create(CreateProduct createProduct)
        {
            var product = new Product(
                createProduct.TenantId,
                createProduct.Name,
                createProduct.Price,
                createProduct.ImageUrl,
                createProduct.StockQuantity,
                createProduct.UnitType,
                true,
                createProduct.CategoryId,
                createProduct.TaxRuleId
             );

            _productRepo.Add(product);
            return product;
        }

        public void Delete(Guid id)
        {
            var product = GetById(id);
            _productRepo.Delete(product);
        }

        public IEnumerable<Product> Filter(Func<Product, bool> predicate)
        {
           return _productRepo.Filter(predicate);
        }

        public Product GetById(Guid id)
        {
            return _productRepo.GetFirstOrDefault(x => x.Id == id) ??
                      throw new ArgumentException("Product not found", nameof(id));
        }

        public Product SetActivationStatus(bool isActive, Guid productId, Guid tenantId)
        {
            var product = GetById(productId);
            if (product.TenantId != tenantId)
            {
                throw new UnauthorizedAccessException("You do not have permission to modify this product.");
            }
            product.SetActiveStatus(isActive);
            return product;
        }

        public Product Update(UpdateProduct updateProduct)
        {
            ArgumentNullException.ThrowIfNull(updateProduct);
            var product = GetById(updateProduct.ProductId);
            product.Name = updateProduct.Name ?? product.Name;
            product.Price = updateProduct.Price ?? product.Price;
            product.StockQuantity = updateProduct.StockQuantity ?? product.StockQuantity;
            product.UnitType = updateProduct.UnitType ?? product.UnitType;
            product.CategoryId = updateProduct.CategoryId ?? product.CategoryId;
            product.TaxRuleId = updateProduct.TaxRuleId ?? product.TaxRuleId;
            product.ImageUrl = updateProduct.ImageUrl ?? product.ImageUrl;
            _productRepo.Update(product);
            return product;
        }
    }
}
