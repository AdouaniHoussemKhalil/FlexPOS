

using FlexPOS.Core.Entites;
using FlexPOS.Services.PromotionCodes.Models;

namespace FlexPOS.Services.PromotionCode
{
    public interface IPromotionCodeService
    {
        Core.Entites.PromotionCode Create(CreatePromotionCode createPromotion);
        Core.Entites.PromotionCode GetById(Guid id);
        Core.Entites.PromotionCode? GetByCode(string code, Guid tenantId);
        Core.Entites.PromotionCode ValidateAndGet(string code, Guid tenantId);
        Core.Entites.PromotionCode Update(UpdatePromotionCode updatePromotion);
        IEnumerable<Core.Entites.PromotionCode> Filter(Func<Core.Entites.PromotionCode, bool> predicate);
        void Delete(Guid id);
        Core.Entites.PromotionCode SetActivationStatus(bool isActive, Guid promotionId, Guid tenantId);
    }
}
