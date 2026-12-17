using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Content.Items.Tools;

internal class ExampleSharedHookItem : ModItem
{
	public override string Texture => $"Terraria/Images/Item_{ItemID.AmethystHook}";

	public override void SetDefaults() {
		Item.CloneDefaults(ItemID.AmethystHook);
		Item.shoot = ModContent.ProjectileType<ExampleSharedHookProjectile>();
	}

	public override void AddRecipes() {
		CreateRecipe()
			.AddIngredient<ExampleItem>()
			.AddTile<Tiles.Furniture.ExampleWorkbench>()
			.Register();
	}
}

internal class ExampleSharedHookProjectile : ModProjectile
{
	public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.GemHookAmethyst}";

	public override void SetStaticDefaults() {
		ProjectileID.Sets.GrappleLaunchBudget[Type] = 4;
		// ProjectileID.Sets.GrappleReplacementThreshold[Type] = 999;
	}
	public override void SetDefaults() {
		Projectile.CloneDefaults(ProjectileID.GemHookAmethyst);
	}

	public override void NumGrappleHooks(Player player, ref int numHooks) {
		numHooks = 2; // Attachment limits are separate from launch limits.
	}
}
