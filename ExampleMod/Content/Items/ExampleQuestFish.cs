using ExampleMod.Common;
using ExampleMod.Content.Biomes;
using Terraria;
using Terraria.GameContent.FishDropRules;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ExampleMod.Content.Items
{
	// This is an example of a quest fish. See ExampleBasicFish for the non-quest fish example.
	// Note that the catch conditions and logic is defined in ExampleMod/Common/Players/ExampleFishingPlayer.
	public class ExampleQuestFish : ModItem
	{
		public static LocalizedText DescriptionText { get; private set; }
		public static LocalizedText CatchLocationText { get; private set; }

		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 2;
			ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true; // All vanilla fish can be placed in a weapon rack.
			ItemID.Sets.IsQuestFish[Type] = true; // Denotes this item as a quest fish. Use IsBasicFish instead for non-quest fish.

			DescriptionText = this.GetLocalization("Description");
			CatchLocationText = this.GetLocalization("CatchLocation");
		}

		public override void SetDefaults() {
			// DefaultToQuestFish sets quest fish properties.
			// Of note, it sets rare to ItemRarityID.Quest, which is the special rarity for quest items.
			Item.DefaultToQuestFish();
		}

		public override bool IsAnglerQuestAvailable() => Main.hardMode; // Makes the quest only appear in hard mode. Adding a '!' before Main.hardMode makes it ONLY available in pre-hardmode.

		public override void AnglerQuestChat(ref string description, ref string catchLocation) {
			// How the angler describes the fish to the player.
			description = DescriptionText.Value;
			// What it says on the bottom of the angler's text box of how to catch the fish.
			catchLocation = CatchLocationText.Value;
		}

		public override void FishDrops(GameContentFishDropPopulator populator) {
			populator.AddQuestFish(
				tier: AFishDropRulePopulator.Rarity.Uncommon,
				chanceDenominator: 1,
				itemType: Type,
				ExampleFishingConditions.PlayerUpsidedown
			);
		}
	}
}
