
using FlexPOS.Core.Entites;
using FlexPOS.Data.Repos.Interfaces;
using FlexPOS.Services.PromotionCode;
using FlexPOS.Services.PromotionCodes.Models;

namespace FlexPOS.Services.PromotionCodes
{
    public class PromotionCodeService : IPromotionCodeService
    {
        private readonly IRepo<Core.Entites.PromotionCode> _promoRepo;
        private readonly Random _rng = new();

        public PromotionCodeService(IRepo<Core.Entites.PromotionCode> promoRepo)
        {
            _promoRepo = promoRepo ?? throw new ArgumentNullException(nameof(promoRepo));
        }

        public Core.Entites.PromotionCode Create(CreatePromotionCode createPromotion)
        {
            ArgumentNullException.ThrowIfNull(createPromotion);

            // Générer un code si nécessaire
            var code = string.IsNullOrWhiteSpace(createPromotion.Code)
                ? GenerateUniqueCode(8, createPromotion.TenantId)
                : createPromotion.Code!.Trim().ToUpperInvariant();

            // Vérifier collision au cas où un code fourni existe déjà pour le tenant
            var existing = _promoRepo.GetFirstOrDefault(x => x.TenantId == createPromotion.TenantId && x.Code == code);
            if (existing is not null)
            {
                throw new ArgumentException("A promotion with the same code already exists for this tenant.", nameof(createPromotion.Code));
            }

            var promo = new Core.Entites.PromotionCode(createPromotion.TenantId, code, createPromotion.DiscountRate)
            {
                IsActive = createPromotion.IsActive ?? true,
                StartDate = createPromotion.StartDate,
                EndDate = createPromotion.EndDate
            };

            _promoRepo.Add(promo);
            return promo;
        }

        public Core.Entites.PromotionCode GetById(Guid id)
        {
            return _promoRepo.GetFirstOrDefault(x => x.Id == id) ??
                   throw new ArgumentException("Promotion not found", nameof(id));
        }

        public Core.Entites.PromotionCode? GetByCode(string code, Guid tenantId)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            return _promoRepo.GetFirstOrDefault(x => x.TenantId == tenantId && x.Code == code.Trim().ToUpperInvariant());
        }

        public Core.Entites.PromotionCode ValidateAndGet(string code, Guid tenantId)
        {
            var promo = GetByCode(code, tenantId) ?? throw new ArgumentException("Promotion code not found", nameof(code));

            if (!promo.IsActive) throw new InvalidOperationException("Promotion code is not active.");

            var now = DateTime.Now;
            if (promo.StartDate.HasValue && promo.StartDate.Value > now) throw new InvalidOperationException("Promotion is not started yet.");
            if (promo.EndDate.HasValue && promo.EndDate.Value < now) throw new InvalidOperationException("Promotion is expired.");

            return promo;
        }

        public Core.Entites.PromotionCode Update(UpdatePromotionCode updatePromotion)
        {
            ArgumentNullException.ThrowIfNull(updatePromotion);
            var promo = GetById(updatePromotion.PromotionCodeId);

            if (!string.IsNullOrWhiteSpace(updatePromotion.Code))
            {
                var newCode = updatePromotion.Code!.Trim().ToUpperInvariant();
                // Vérifier collision
                var other = _promoRepo.GetFirstOrDefault(x => x.TenantId == promo.TenantId && x.Code == newCode && x.Id != promo.Id);
                if (other is not null) throw new ArgumentException("Another promotion with the same code exists.", nameof(updatePromotion.Code));
                promo.Code = newCode;
            }

            if (updatePromotion.DiscountRate.HasValue) promo.DiscountRate = updatePromotion.DiscountRate.Value;
            if (updatePromotion.IsActive.HasValue) promo.IsActive = updatePromotion.IsActive.Value;
            if (updatePromotion.StartDate is not null) promo.StartDate = updatePromotion.StartDate;
            if (updatePromotion.EndDate is not null) promo.EndDate = updatePromotion.EndDate;

            _promoRepo.Update(promo);
            return promo;
        }

        public IEnumerable<Core.Entites.PromotionCode> Filter(Func<Core.Entites.PromotionCode, bool> predicate)
        {
            return _promoRepo.Filter(predicate);
        }

        public void Delete(Guid id)
        {
            var promo = GetById(id);
            _promoRepo.Delete(promo);
        }

        public Core.Entites.PromotionCode SetActivationStatus(bool isActive, Guid promotionId, Guid tenantId)
        {
            var promo = GetById(promotionId);
            if (promo.TenantId != tenantId)
            {
                throw new UnauthorizedAccessException("You do not have permission to modify this promotion.");
            }
            promo.IsActive = isActive;
            _promoRepo.Update(promo);
            return promo;
        }

        // Génère un code alphanumérique unique pour le tenant
        private string GenerateUniqueCode(int length, Guid tenantId)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // exclure I,O,0,1 pour lisibilité
            for (int attempt = 0; attempt < 20; attempt++)
            {
                var code = new string(Enumerable.Range(0, length)
                    .Select(_ => chars[_rng.Next(chars.Length)])
                    .ToArray());

                var exists = _promoRepo.GetFirstOrDefault(x => x.TenantId == tenantId && x.Code == code);
                if (exists is null) return code;
            }
            // Si collision persistante, fallback avec GUID
            return Guid.NewGuid().ToString("N").Substring(0, Math.Max(8, length)).ToUpperInvariant();
        }
    }
}