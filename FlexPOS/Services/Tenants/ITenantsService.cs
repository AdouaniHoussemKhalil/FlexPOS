using FlexPOS.Core.Entites;
using FlexPOS.Services.Tenants.Models;

namespace FlexPOS.Services.Tenants
{
    public interface ITenantsService
    {
        Tenant Activate(ActivateTenant activateTenant);
        Tenant Update(UpdateTenant updateTenant);
        bool VerifyCode(string code);
        Tenant GetTenantById(Guid id);
        Tenant GetTenantByCode(string code);
    }
}
