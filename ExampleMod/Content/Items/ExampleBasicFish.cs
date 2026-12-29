using ExampleMod.Common;
using ExampleMod.Content.Biomes;
using Terraria;
using Terraria.GameContent.FishDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Content.Items
{
	// This is an example of a non-quest fish. See ExampleQuestFish for the quest fish example.
	// Note that the catch conditions and logic is defined in ExampleMod/Common/Players/ExampleFishingPlayer.
	public class ExampleBasicFish : ModItem
	{
		public override void SetStaticDefaults() {
			ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true; // All vanilla fish can be placed in a weapon rack.
			ItemID.Sets.IsBasicFish[Type] = true; // Denotes this item as a fish for inventory sorting. Use IsQuestFish instead for quest fish.
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 5);
		}

		public override void AddRecipes() {
			// Here is an example of creating a recipe for a different item and using this item as an ingredient.
			// See ExampleRecipes.cs for more information about recipes.
			Recipe.Create(ItemID.BlackenedFish)
				.AddIngredient(Type) // Type is the item ID of the this item. In this case, it is the same thing as doing .AddIngredient(ModContent.ItemType<ExampleBasicFish>()) or .AddIngredient<ExampleBasicFish>()
				.AddTile(TileID.Campfire)
				.Register();
			Recipe.Create(ItemID.CookedFish)
				.AddIngredient(Type)
				.AddTile(TileID.CookingPots)
				.Register();
		}

		public override void FishDrops(GameContentFishDropPopulator populator) {
			populator.AddFish(
				tier: AFishDropRulePopulator.Rarity.Common,
				chanceNumerator: 1,
				chanceDenominator: 2,
				itemType: Type,

				populator.Height1, ExampleFishingConditions.ExampleSurfaceBiome
			);
		}
	}
}
