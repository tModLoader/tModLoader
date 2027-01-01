using ExampleMod.Content.Tiles.Furniture;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Content.Items.Accessories
{
	// This is an example of an accessory that amplifies "damage over time" effects on NPCs, it works exactly like Catalyst Band.
	// The code for applying the effect is in the ModPlayer below and the ExampleCatalystBandBuff in another file
	// 1. First, the accessory sets an "equipped" flag on the player
	// 2. Then, every time the player damages an enemy with the flag set to true, it applies a debuff
	// 3. The debuff then sets an "affected" flag on the enemy via GlobalNPC
	// 4. Finally, the GlobalNPC modifies the "damage over time"

	// See CustomItemSets for a detailed explanation on custom sets
	[ReinitializeDuringResizeArrays]
	public static class CustomBuffSets
	{
		public const string AcceleratedByExampleCatalystBandSetKey = "AcceleratedByExampleCatalystBand";
		public static bool[] AcceleratedByExampleCatalystBand = BuffID.Sets.Factory.CreateNamedSet(AcceleratedByExampleCatalystBandSetKey)
			.Description("Damage over time debuffs in this set will be amplified while an NPC is affected by Example Accelerated Afflictions.")
			.RegisterBoolSet(false, BuffID.Poisoned, BuffID.CursedInferno, BuffID.ChlorophyteSpore);
	}

	// For simplifying the example, an EquipType is omitted
	public class ExampleCatalystBand : ModItem
	{
		public override void SetDefaults() {
			Item.value = Item.buyPrice(gold: 5);
			Item.rare = ItemRarityID.Green;
			Item.accessory = true;
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			player.GetModPlayer<ExampleCatalystBandPlayer>().accessoryEquipped = true;
		}

		// Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ExampleItem>()
				.AddTile<ExampleWorkbench>()
				.Register();
		}
	}

	public class ExampleCatalystBandPlayer : ModPlayer
	{
		public bool accessoryEquipped;

		public override void ResetEffects() {
			accessoryEquipped = false;
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) {
			if (accessoryEquipped) {
				target.AddBuff(ModContent.BuffType<ExampleCatalystBandBuff>(), 300);
			}
		}

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (accessoryEquipped && !proj.noEnchantments) {
				target.AddBuff(ModContent.BuffType<ExampleCatalystBandBuff>(), 300);
			}
		}
	}

	public class ExampleCatalystBandBuff : ModBuff
	{
		// Debuffs applied only to enemies usually don't have proper icons in vanilla. But it is good practice to include one anyway, so remove this line if you do
		public override string Texture => "ExampleMod/Content/Buffs/BuffTemplate";

		// The buff itself does not modify its own life regen, so a GlobalNPC is used where all buffs can be accessed
		public override void Update(NPC npc, ref int buffIndex) {
			npc.GetGlobalNPC<ExampleCatalystBandGlobalNPC>().affected = true;
		}
	}

	public class ExampleCatalystBandGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool affected = false;

		public override void ResetEffects(NPC npc) {
			affected = false;
		}

		public override void ModifyLifeRegenBuff(NPC npc, int buffType, ref NPC.LifeRegenBuffModifiers modifiers) {
			if (affected) {
				if (CustomBuffSets.AcceleratedByExampleCatalystBand[buffType]) {
					// Any buff in this set (which can be expanded on by other mods) will have its damage amplified by x2
					// This will stack with Catalyst Band if the buffs match. If you do not want that, additionally check
					// !BuffID.Sets.AcceleratedByCatalystBand[type] to exclude these buffs, or make the accessories unable to be equipped at once
					modifiers.ScaleFinalDamage(2f);
					// You can test this by equipping Example Catalyst Band and using Cursed Flames against a Armored Skeleton
				}
			}
		}
	}
}
