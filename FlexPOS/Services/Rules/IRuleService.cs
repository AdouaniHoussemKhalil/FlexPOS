using FlexPOS.Core.Entites;

namespace FlexPOS.Services.Rules
{
    public interface IRuleService
    {
        void ConfirmRules(IEnumerable<string> codes);
        void Save(Guid tenantId);
        IEnumerable<Rule> GetRules();
        Rule GetByCode(string code, Guid tenantId);
        bool IsEnabled(Guid tenantId, string ruleCode);
    }
}
