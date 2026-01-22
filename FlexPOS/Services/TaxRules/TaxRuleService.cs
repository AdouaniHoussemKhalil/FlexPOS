using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.TaxRules.Models;

namespace FlexPOS.Services.TaxRules
{
    public class TaxRuleService : ITaxRuleService
    {
        private readonly IRepo<TaxRule> _taxRuleRepo;
        public TaxRuleService(IRepo<TaxRule> taxRuleRepo)
        {
            _taxRuleRepo = taxRuleRepo ?? throw new ArgumentNullException(nameof(taxRuleRepo));
        }

        public TaxRule Create(CreateTaxRule createTaxRule)
        {
            ArgumentNullException.ThrowIfNull(createTaxRule);
            var taxRule = new TaxRule(
                createTaxRule.TenantId,
                createTaxRule.Name,
                createTaxRule.Rate,
                createTaxRule.AppliesToProducts,
                createTaxRule.IsActive ?? true
            );

            _taxRuleRepo.Add(taxRule);
            return taxRule;
        }

        public TaxRule GetById(Guid id)
        {
            return _taxRuleRepo.GetFirstOrDefault(x => x.Id == id) ??
                   throw new ArgumentException("Tax rule not found", nameof(id));
        }

        public TaxRule Update(UpdateTaxRule updateTaxRule)
        {
            ArgumentNullException.ThrowIfNull(updateTaxRule);
            var taxRule = GetById(updateTaxRule.TaxRuleId);
            taxRule.Name = updateTaxRule.Name ?? taxRule.Name;
            taxRule.Rate = updateTaxRule.Rate ?? taxRule.Rate;
            taxRule.AppliesToProducts = updateTaxRule.AppliesToProducts ?? taxRule.AppliesToProducts;
            if (updateTaxRule.IsActive.HasValue)
            {
                taxRule.SetActiveStatus(updateTaxRule.IsActive.Value);
            }
            _taxRuleRepo.Update(taxRule);
            return taxRule;
        }

        public IEnumerable<TaxRule> Filter(Func<TaxRule, bool> predicate)
        {
            return _taxRuleRepo.Filter(predicate);
        }

        public void Delete(Guid id)
        {
            var taxRule = GetById(id);
            _taxRuleRepo.Delete(taxRule);
        }

        public TaxRule SetActivationStatus(bool isActive, Guid taxRuleId, Guid tenantId)
        {
            var taxRule = GetById(taxRuleId);
            if (taxRule.TenantId != tenantId)
            {
                throw new UnauthorizedAccessException("You do not have permission to modify this tax rule.");
            }
            taxRule.SetActiveStatus(isActive);
            _taxRuleRepo.Update(taxRule);
            return taxRule;
        }
    }
}