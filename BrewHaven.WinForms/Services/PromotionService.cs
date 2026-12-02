using System.Data;

namespace BrewHaven.WinForms.Services;

/// <summary>Manage Promotions, on top of <see cref="PromotionRepository"/>.</summary>
public sealed class PromotionService
{
    private readonly PromotionRepository promotions = new();
    private readonly BranchRepository branches = new();

    public DataTable GetList() => promotions.GetList();
    public Promotion? Get(int promotionId) => promotions.GetById(promotionId);
    public DataTable GetBranchOptions(int? currentBranchId) => branches.GetLookup(activeOnly: true, includeId: currentBranchId);
    public bool NameExists(string name, int excludePromotionId) => promotions.NameExists(name, excludePromotionId);

    /// <summary>Creates (PromotionId 0) or updates a promotion. Returns false when it no longer exists.</summary>
    public bool Save(Promotion promotion)
    {
        // DiscountPercent is kept filled for older screens: the % for percentage promos, 0 for fixed-amount ones.
        promotion.DiscountPercent = promotion.DiscountType == "Percentage" ? promotion.DiscountValue ?? 0 : 0;
        if (promotion.PromotionId == 0) { promotions.Insert(promotion); return true; }
        return promotions.Update(promotion);
    }
}
