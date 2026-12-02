using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Content.Items.Consumables
{
	// This example shows how CanOpen can prevent a loot item from opening while still allowing it to be right-clicked.
	public class ExampleCanOpenBag : ModItem
	{
		// Reuse an existing sprite to keep this example focused on the hook.
		public override string Texture => "ExampleMod/Content/Items/Consumables/ExampleCanStackItem";

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.rare = ItemRarityID.Blue;
		}

		public override bool CanRightClick() {
			// The bag can always be right-clicked; CanOpen decides whether it actually opens.
			return true;
		}

		public override bool CanOpen(Player player) {
			// Only open while the player has a Golden Key in their inventory or void bag.
			return player.HasItemInInventoryOrOpenVoidBag(ItemID.GoldenKey);
		}

		public override void OnConsumeItem(Player player) {
			// OnConsumeItem is only called after the bag is actually opened, so the key is not lost when CanOpen returns false.
			player.ConsumeItem(ItemID.GoldenKey, includeVoidBag: true);
		}

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(ItemID.GoldBar, 1, 1, 3));
		}

		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ExampleItem>(20)
				.AddTile(TileID.WorkBenches)
				.Register();
		}
	}
}
