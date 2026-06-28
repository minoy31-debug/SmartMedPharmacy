using SmartMedPharmacy.Data;
using SmartMedPharmacy.Models;

namespace SmartMedPharmacy.Services;

/// <summary>
/// Works out whether a medicine currently has a promotion and what its discounted price is.
/// When created it loads all currently-valid promotions once (so the search screen does not
/// query the database for every medicine), and answers per-medicine questions from that snapshot.
/// </summary>
public class PromotionService
{
    private readonly List<Promotion> _activePromotions;

    public PromotionService(PromotionRepository? promotions = null)
    {
        var repository = promotions ?? new PromotionRepository();
        // Keep only promotions that are switched on and inside their date window right now.
        _activePromotions = repository.GetAll().Where(p => p.IsValidNow()).ToList();
    }

    /// <summary>
    /// Returns the best (largest) active promotion that applies to the medicine — either one
    /// targeting that exact medicine or its category — or null if none applies.
    /// </summary>
    public Promotion? GetActivePromotion(Medicine medicine)
    {
        return _activePromotions
            .Where(p => AppliesTo(p, medicine))
            .OrderByDescending(p => p.DiscountPercent)
            .FirstOrDefault();
    }

    /// <summary>The price the customer actually pays: discounted if a promotion applies, else normal.</summary>
    public decimal GetEffectivePrice(Medicine medicine)
    {
        return medicine.GetDiscountedPrice(GetActivePromotion(medicine));
    }

    /// <summary>True if this medicine currently has an offer.</summary>
    public bool HasOffer(Medicine medicine) => GetActivePromotion(medicine) is not null;

    private static bool AppliesTo(Promotion promotion, Medicine medicine) =>
        (promotion.MedicineId.HasValue && promotion.MedicineId.Value == medicine.Id) ||
        (promotion.CategoryId.HasValue && promotion.CategoryId.Value == medicine.CategoryId);
}
