using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ExampleMod.Content.Items.Weapons
{
	// This shotgun shows how to make a weapon use up more than one ammo item per shot.
	// It fires 3 bullets at once, and uses up 3 bullets from the ammo stack to do so.
	public class ExampleMultiAmmoShotgun : ModItem
	{
		// The total amount of ammo used up by each shot.
		public const int AmmoPerShot = 3;

		// How much ammo the current shot actually used up. Set in OnConsumeAmmo, and used in Shoot to decide how many bullets to fire.
		private int ammoUsedThisShot;

		// Fills in the {0} in the tooltip with AmmoPerShot, so the tooltip stays correct if the value is changed.
		public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(AmmoPerShot);

		public override void SetDefaults() {
			Item.DefaultToRangedWeapon(ProjectileID.PurificationPowder, AmmoID.Bullet, singleShotTime: 40, shotVelocity: 10f, hasAutoReuse: true);
			Item.damage = 8;
			Item.knockBack = 4f;
			Item.UseSound = SoundID.Item36;
			Item.rare = ItemRarityID.Green;
		}

		// OnConsumeAmmo is called right before the game removes 1 item from the ammo stack.
		// We remove the rest of the ammo cost here, so the shot uses AmmoPerShot ammo in total.
		// This is never called if the ammo is saved, for example by the Ammo Box, so those effects save the whole shot.
		public override void OnConsumeAmmo(Item ammo, Player player) {
			// Always leave at least 1 item in the stack. The game removes the last one itself, and turns the slot into air when the stack runs out.
			// If the stack has less ammo than AmmoPerShot, the shot simply uses up the rest of the stack.
			int extraAmmo = Math.Min(AmmoPerShot - 1, ammo.stack - 1);
			ammo.stack -= extraAmmo;

			ammoUsedThisShot = extraAmmo + 1; // + 1 for the item the game removes itself
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Fire one bullet for each ammo used up by this shot, so an almost empty stack can't fire more bullets than it had.
			// If the ammo was saved (for example by the Ammo Box), OnConsumeAmmo wasn't called, so the full amount of bullets is fired for free.
			int numBullets = ammoUsedThisShot > 0 ? ammoUsedThisShot : AmmoPerShot;
			ammoUsedThisShot = 0;

			// Spread the bullets evenly in a fan, so every bullet is easy to see. A single bullet flies straight.
			float spread = MathHelper.ToRadians(12);
			for (int i = 0; i < numBullets; i++) {
				float angle = numBullets > 1 ? MathHelper.Lerp(-spread / 2, spread / 2, i / (numBullets - 1f)) : 0f;
				Vector2 newVelocity = velocity.RotatedBy(angle);
				Projectile.NewProjectileDirect(source, position, newVelocity, type, damage, knockback, player.whoAmI);
			}

			return false; // Return false because we already shot the projectiles ourselves.
		}

		// Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ExampleItem>()
				.AddTile<Tiles.Furniture.ExampleWorkbench>()
				.Register();
		}

		public override Vector2? HoldoutOffset() {
			return new Vector2(-2f, -2f);
		}
	}
}
