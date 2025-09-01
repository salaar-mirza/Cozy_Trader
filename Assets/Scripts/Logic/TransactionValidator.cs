// Scripts/Logic/TransactionValidator.cs
public sealed class TransactionValidator // this class can not be inherited
{
    public ValidationResult validatePurchase(PlayerInventory player, ShopInventory shop, ItemData item, int qty)
    {
        if (player == null || shop == null || item == null) return ValidationResult.fail("Invalid references.");
        if (qty <= 0) return ValidationResult.fail("Quantity must be at least 1.");
        if (!shop.hasStock(item, qty)) return ValidationResult.fail("Out of stock.");

        int totalCost = item.buyingPrice * qty;
        if (player.coins < totalCost) return ValidationResult.fail("Not enough coins.");

        if (!item.isPlayerStackable && player.hasItem(item))
            return ValidationResult.fail("You already own this item.");

        float addWeight = item.weight * qty;
        if (player.currentWeight + addWeight > player.maxWeight)
            return ValidationResult.fail("Inventory capacity exceeded.");

        if (item.isPlayerStackable && player.maxAddableByStack(item) < qty)
            return ValidationResult.fail("Stack limit reached.");

        return ValidationResult.ok();
    }

    public ValidationResult validateSell(PlayerInventory player, ItemData item, int qty)
    {
        if (player == null || item == null) return ValidationResult.fail("Invalid references.");
        if (qty <= 0) return ValidationResult.fail("Quantity must be at least 1.");
        if (player.getQuantity(item) < qty) return ValidationResult.fail("Not enough quantity to sell.");
        return ValidationResult.ok();
    }
}
