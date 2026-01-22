using FlexPOS.Core.Entites;
using FlexPOS.Core.Enums;
using FlexPOS.Services.Categories.Models;
using FlexPOS.Services.Categories.Models.FlexPOS.Services.Categories.Models;

namespace FlexPOS.Services.Categories
{
    public interface ICategoryService
    {
        Category Create(CreateCategory createCategory);
        Category SetActivationStatus(bool isActive, Guid categoryId, Guid tenantId);
        Category GetById(Guid id);
        Category Update(UpdateCategory updateCategory);
        IEnumerable<Category> Filter(Func<Category, bool> predicate);
        IEnumerable<string> SuggestCategoryNames(BusinessType businessType, Language language, int maxSuggestions = 5);
        void Delete(Guid id);
    }
}