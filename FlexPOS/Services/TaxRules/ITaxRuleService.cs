using FlexPOS.Services.TaxRules.Models;
using FlexPOS.Core.Entites;

namespace FlexPOS.Services.TaxRules
{
    public interface ITaxRuleService
    {
        TaxRule Create(CreateTaxRule createTaxRule);
        TaxRule GetById(Guid id);
        TaxRule Update(UpdateTaxRule updateTaxRule);
        IEnumerable<TaxRule> Filter(Func<TaxRule, bool> predicate);
        void Delete(Guid id);
        TaxRule SetActivationStatus(bool isActive, Guid taxRuleId, Guid tenantId);
    }
}