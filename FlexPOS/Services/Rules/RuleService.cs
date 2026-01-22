
using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;

namespace FlexPOS.Services.Rules
{
    public class RuleService : IRuleService
    {
        private readonly IRepo<Rule> _ruleRepo;
        public RuleService(IRepo<Rule> ruleRepo)
        {
            _ruleRepo = ruleRepo;
        }
        public void ConfirmRules(IEnumerable<string> codes)
        {
            var rules = _ruleRepo.Filter(x => codes.Contains(x.Code));
            if(rules.Any())
            {
                foreach(var rule in rules)
                {
                    rule.Value = true;
                    _ruleRepo.Update(rule);
                }
            }
        }

        public Rule GetByCode(string code, Guid tenantId)
        {
            var rule = _ruleRepo.GetFirstOrDefault(x => x.Code == code && x.TenantId == tenantId);
            if(rule == null)
            {
                throw new ArgumentException("Rule not found", nameof(code));
            }
            return rule;
        }

        public IEnumerable<Rule> GetRules()
        {
            return _ruleRepo.GetAll();
        }

        public void Save(Guid tenantId)
        {
            var rules = GetRules();
            if (rules.Any())
            {
                foreach (var rule in rules)
                {
                    rule.TenantId = tenantId;
                    _ruleRepo.Update(rule);
                }
            }
        }

        public bool IsEnabled(Guid tenantId, string ruleCode)
        {
            var rule = _ruleRepo.GetFirstOrDefault(x => x.Code == ruleCode && tenantId == x.TenantId);
            return rule != null && rule.Value == true;
        }
    }
}
