using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.ProductOptions.Models;

namespace FlexPOS.Services.ProductOptions
{
    public class ProductOptionService : IProductOptionService
    {
        private readonly IRepo<ProductOption> _optionRepo;

        public ProductOptionService(IRepo<ProductOption> optionRepo)
        {
            _optionRepo = optionRepo ?? throw new ArgumentNullException(nameof(optionRepo));
        }

        public ProductOption Create(CreateProductOption createProductOption)
        {
            ArgumentNullException.ThrowIfNull(createProductOption);
            var option = new ProductOption(createProductOption.ProductId, createProductOption.Name, createProductOption.ExtraPrice);
            _optionRepo.Add(option);
            return option;
        }

        public ProductOption GetById(Guid id)
        {
            return _optionRepo.GetFirstOrDefault(x => x.Id == id) ??
                   throw new ArgumentException("Product option not found", nameof(id));
        }

        public IEnumerable<ProductOption> GetByProductId(Guid productId)
        {
            return _optionRepo.Filter(x => x.ProductId == productId);
        }

        public IEnumerable<ProductOption> GetAll()
        {
            return _optionRepo.GetAll();
        }

        public IEnumerable<ProductOption> Filter(Func<ProductOption, bool> predicate)
        {
            return _optionRepo.Filter(predicate);
        }

        public ProductOption Update(UpdateProductOption updateProductOption)
        {
            ArgumentNullException.ThrowIfNull(updateProductOption);
            var option = GetById(updateProductOption.ProductOptionId);
            option.Name = updateProductOption.Name ?? option.Name;
            option.ExtraPrice = updateProductOption.ExtraPrice ?? option.ExtraPrice;
            _optionRepo.Update(option);
            return option;
        }

        public void Delete(Guid id)
        {
            var option = GetById(id);
            _optionRepo.Delete(option);
        }
    }
}