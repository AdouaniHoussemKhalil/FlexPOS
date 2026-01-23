namespace FlexPOS.Features.Activation.Models
{
    public enum ActivationStage
    {
        NotStarted,
        AwaitingCode,
        Completed,
        Failed
    }

    public class ActivationState
    {
        public ActivationStage Stage { get; set; } = ActivationStage.NotStarted;
        public Guid? TenantId { get; set; }
        public string? GeneratedCode { get; set; }
        public string? Message { get; set; }
    }
}