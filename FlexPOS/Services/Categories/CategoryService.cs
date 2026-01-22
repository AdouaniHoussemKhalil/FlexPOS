using System.Linq;
using FlexPOS.Core.Entites;
using FlexPOS.Core.Enums;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.Categories.Models;
using FlexPOS.Services.Categories.Models.FlexPOS.Services.Categories.Models;

namespace FlexPOS.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly IRepo<Category> _categoryRepo;

        // Cartographie simple : pour chaque BusinessType on fournit des listes AR/EN/FR.
        private static readonly Dictionary<BusinessType, (string[] AR, string[] EN, string[] FR)> _suggestions
            = new()
        {
            { BusinessType.Restaurant, (new[] { "مقبلات", "أطباق رئيسية", "حلويات", "مشروبات", "مقبلات باردة" },
                                        new[] { "Starters", "Main Courses", "Desserts", "Drinks", "Cold Starters" },
                                        new[] { "Entrées", "Plats principaux", "Desserts", "Boissons", "Entrées froides" }) },

            { BusinessType.Patisserie, (new[] { "كعك", "معجنات", "حلوى مغطاة", "حلويات صغيرة", "مقبلات حلوة" },
                                        new[] { "Cakes", "Pastries", "Covered Sweets", "Small Desserts", "Sweet Starters" },
                                        new[] { "Gâteaux", "Pâtisseries", "Confiseries", "Petits desserts", "Entrées sucrées" }) },

            { BusinessType.Retail, (new[] { "أزياء", "إكسسوارات", "إلكترونيات", "مستلزمات منزلية", "عروض" },
                                    new[] { "Clothing", "Accessories", "Electronics", "Home Goods", "Promotions" },
                                    new[] { "Vêtements", "Accessoires", "Électronique", "Articles pour la maison", "Promotions" }) },

            { BusinessType.Service, (new[] { "استشارات", "صيانة", "تنظيف", "دعم فني", "خدمات عامة" },
                                     new[] { "Consulting", "Maintenance", "Cleaning", "Tech Support", "General Services" },
                                     new[] { "Conseil", "Maintenance", "Nettoyage", "Support technique", "Services généraux" }) },

            { BusinessType.Grocery, (new[] { "خضروات", "فاكهة", "منتجات ألبان", "لحوم", "معلبات" },
                                     new[] { "Vegetables", "Fruits", "Dairy", "Meat", "Canned Goods" },
                                     new[] { "Légumes", "Fruits", "Produits laitiers", "Viandes", "Conserves" }) },

            { BusinessType.Cafe, (new[] { "قهوة", "مشروبات باردة", "حلويات", "ساندويتشات", "إفطار" },
                                  new[] { "Coffee", "Cold Drinks", "Pastries", "Sandwiches", "Breakfast" },
                                  new[] { "Café", "Boissons froides", "Pâtisseries", "Sandwichs", "Petit-déjeuner" }) },

            { BusinessType.Salon, (new[] { "قص شعر", "تلوين", "عناية بالأظافر", "علاجات الوجه", "عروض" },
                                   new[] { "Haircuts", "Coloring", "Nail Care", "Facial Treatments", "Promotions" },
                                   new[] { "Coupe de cheveux", "Coloration", "Soin des ongles", "Soins du visage", "Promotions" }) },

            { BusinessType.Fitness, (new[] { "تمارين", "عضوية", "تدريب شخصي", "فصول", "مكملات" },
                                     new[] { "Workouts", "Membership", "Personal Training", "Classes", "Supplements" },
                                     new[] { "Entraînements", "Abonnement", "Coaching", "Cours", "Compléments" }) },

            { BusinessType.Hotel, (new[] { "غرف", "مطعم", "خدمات الغرف", "عروض", "سبا" },
                                  new[] { "Rooms", "Restaurant", "Room Service", "Offers", "Spa" },
                                  new[] { "Chambres", "Restaurant", "Service en chambre", "Offres", "Spa" }) },

            { BusinessType.Other, (new[] { "عام", "عروض", "مخصص", "خدمات", "منتجات" },
                                  new[] { "General", "Promotions", "Custom", "Services", "Products" },
                                  new[] { "Général", "Promotions", "Personnalisé", "Services", "Produits" }) },
        };

        public CategoryService(IRepo<Category> categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public Category Create(CreateCategory createCategory)
        {
            var category = new Category(
                createCategory.TenantId,
                createCategory.Name,
                createCategory.IsActive ?? true
            );

            _categoryRepo.Add(category);
            return category;
        }

        public void Delete(Guid id)
        {
            var category = GetById(id);
            _categoryRepo.Delete(category);
        }

        public IEnumerable<Category> Filter(Func<Category, bool> predicate)
        {
            return _categoryRepo.Filter(predicate);
        }

        public Category GetById(Guid id)
        {
            return _categoryRepo.GetFirstOrDefault(x => x.Id == id) ??
                   throw new ArgumentException("Category not found", nameof(id));
        }

        public Category SetActivationStatus(bool isActive, Guid categoryId, Guid tenantId)
        {
            var category = GetById(categoryId);
            if (category.TenantId != tenantId)
            {
                throw new UnauthorizedAccessException("You do not have permission to modify this category.");
            }
            category.SetActiveStatus(isActive);
            return category;
        }

        public Category Update(UpdateCategory updateCategory)
        {
            ArgumentNullException.ThrowIfNull(updateCategory);
            var category = GetById(updateCategory.CategoryId);
            category.Name = updateCategory.Name ?? category.Name;
            if (updateCategory.IsActive.HasValue)
            {
                category.SetActiveStatus(updateCategory.IsActive.Value);
            }
            _categoryRepo.Update(category);
            return category;
        }

        public IEnumerable<string> SuggestCategoryNames(BusinessType businessType, Language language, int maxSuggestions = 5)
        {
            if (maxSuggestions <= 0) return Enumerable.Empty<string>();

            if (!_suggestions.TryGetValue(businessType, out var sets))
            {
                sets = _suggestions[BusinessType.Other];
            }

            string[] selected = language switch
            {
                Language.AR => sets.AR,
                Language.FR => sets.FR,
                Language.EN => sets.EN,
                _ => sets.EN
            };

            return selected.Take(maxSuggestions);
        }
    }
}