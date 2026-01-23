using FlexPOS.Core.Constants;
using FlexPOS.Core.Entites;
using FlexPOS.Core.Enums;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.Tenants.Models;

namespace FlexPOS.Services.Tenants
{
    public class TenantsService : ITenantsService
    {
        private readonly IRepo<Tenant> _tenantRepo;
        public TenantsService(IRepo<Tenant> tenantRepo)
        {
            _tenantRepo = tenantRepo;
        }

        public Tenant Activate(ActivateTenant activateTenant)
        {
            var tenant = new Tenant(
                code: GenerateTenantCode(activateTenant.BusinessType),
                businessType: activateTenant.BusinessType,
                phoneNumber: activateTenant.Phone,
                logoUrl: activateTenant.LogoUrl,
                email: activateTenant.Email,
                currency: activateTenant.Currency,
                language: activateTenant.Language);

            _tenantRepo.Add(tenant);
            return tenant;
        }

        private static string GenerateTenantCode(BusinessType businessType)
        {
            var random = new Random();

            var letters = new string(Enumerable.Range(0, 6)
                .Select(_ => Constants.Letters[random.Next(Constants.Letters.Length)])
                .ToArray());

            return string.Format("{0}-{1}",
                businessType.ToString().Substring(0, 3).ToUpper(),
                letters);
        }

        public Tenant Update(UpdateTenant updateTenant)
        {
            ArgumentNullException.ThrowIfNull(updateTenant);

            var tenant = GetTenantById(updateTenant.TenantId);

            tenant.Email = updateTenant.Email ?? tenant.Email;
            tenant.Address = updateTenant.Address ?? tenant.Address;
            tenant.Phone = updateTenant.Phone ?? tenant.Phone;
            tenant.LogoUrl = updateTenant.LogoUrl ?? tenant.LogoUrl;
            tenant.Currency = updateTenant.Currency ?? tenant.Currency;
            tenant.Language = updateTenant.Language ?? tenant.Language;
            tenant.BusinessType = updateTenant.BusinessType ?? tenant.BusinessType;

            _tenantRepo.Update(tenant);

            return tenant;
        }

        public Tenant GetTenantById(Guid id)
        {
            return _tenantRepo.GetFirstOrDefault(x => x.Id == id) ??
                throw new ArgumentException("Tenant not found", nameof(id));
        }

        public bool VerifyCode(string code)
        {
            try
            {
                var tenant = GetTenantByCode(code);

                if(tenant != null)
                {
                    tenant.Complete();
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Console.Write("Error verifying tenant code: " + ex.Message);
                return false;
            }
        }

        public Tenant GetTenantByCode(string code)
        {
            return _tenantRepo.GetFirstOrDefault(x => x.Code == code) ??
                throw new ArgumentException("Tenant not found", nameof(code));
        }
    }
}
