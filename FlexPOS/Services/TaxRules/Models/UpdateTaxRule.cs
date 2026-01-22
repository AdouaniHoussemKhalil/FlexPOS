namespace FlexPOS.Services.TaxRules.Models
{
    public class UpdateTaxRule
    {
        public Guid TaxRuleId { get; set; }
        public string? Name { get; set; }
        public decimal? Rate { get; set; }
        public bool? AppliesToProducts { get; set; }
        public bool? IsActive { get; set; }
    }
}
