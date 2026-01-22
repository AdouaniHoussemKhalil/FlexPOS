using FlexPOS.Services.Categories;
using FlexPOS.Services.Orders;
using FlexPOS.Services.PointOfSalesService;
using FlexPOS.Services.PointOfSalesServiceSession;
using FlexPOS.Services.ProductOptions;
using FlexPOS.Services.Products;
using FlexPOS.Services.PromotionCode;
using FlexPOS.Services.PromotionCodes;
using FlexPOS.Services.Rules;
using FlexPOS.Services.Servers;
using FlexPOS.Services.TaxRules;
using FlexPOS.Services.Tenants;

namespace FlexPOS.Services
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddTransient<IOrderService, OrderService>();

            services.AddTransient<IProductService, ProductService>();
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<IPromotionCodeService, PromotionCodeService>();
            services.AddTransient<ITaxRuleService, TaxRuleService>();
            services.AddTransient<IServerService, ServerService>();
            services.AddTransient<IPointOfSalesService, PointOfSales.PointOfSalesService>();
            services.AddTransient<IPOSSessionService, POSSessions.POSSessionService>();
            services.AddTransient<IProductOptionService, ProductOptionService>();
            services.AddTransient<ITenantsService, TenantsService>();
            services.AddTransient<IRuleService, RuleService>();

            return services;
        }
    }
}