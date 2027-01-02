using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Content.Buffs
{
	// This class serves as an example of a debuff that causes constant loss of life.
	// It's a buff that can be applied to both players and NPCs. They handle "damage over time" differently.
	// It is applied by Example Staff's SparklingBall projectile to both the player and NPC on NPC hit.
	// See ExampleLifeRegenDebuffPlayer.UpdateBadLifeRegen at the end of the file for more information
	public class ExampleLifeRegenDebuff : ModBuff
	{
		public override void SetStaticDefaults() {
			// Player-specific data
			Main.debuff[Type] = true;  // Is it a debuff?
			Main.pvpBuff[Type] = true; // Players can give other players buffs, which are listed as pvpBuff
			Main.buffNoSave[Type] = true; // Causes this buff not to persist when exiting and rejoining the world
			BuffID.Sets.BuffTimeIsExtendedWithGameDifficulty[Type] = true; // Makes higher game difficulties extend this buff's duration

			// NPC-specific data
			BuffID.Sets.AcceleratedByCatalystBand[Type] = true; // Makes it be accelerated by Catalyst Band's effect
			BuffID.Sets.Flammable[Type] = true; // Makes it count as flammable for misc effects like increasing "damage over time" on slimes carrying wood
			BuffID.Sets.TriggersOiled[Type] = true; // Makes it so Oiled buff applies "damage over time" if this buff is also present on the NPC
		}

		// Allows you to make this buff give certain effects to the given player
		public override void Update(Player player, ref int buffIndex) {
			player.GetModPlayer<ExampleLifeRegenDebuffPlayer>().lifeRegenDebuff = true;
		}

		// Allows you to make this buff give certain effects to the given NPC
		public override void Update(NPC npc, ref int buffIndex) {
			npc.GetGlobalNPC<ExampleLifeRegenDebuffGlobalNPC>().lifeRegenDebuff = true;

			// If you want to apply the effects of other "damage over time" debuffs, you have to explicitly mark them as such using SetLifeRegenBuff
			//npc.onFire3 = true; // Only applies the visual effects, can be omitted
			//npc.SetLifeRegenBuff(BuffID.OnFire3); // Adds an extra 30 regen loss, equal to 15 damage per second
		}

		public override void ModifyLifeRegen(NPC npc, ref NPC.LifeRegenBuffModifiers modifiers) {
			// The first value represents the amount of life lost every 2 seconds, the second value specifies the number displayed above the NPC as it takes damage.
			// A higher second value will make the numbers appear less often, and vice versa
			modifiers.AddDamage(16, 4);
		}
	}

	public class ExampleLifeRegenDebuffGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		// Flag checking when life regen debuff should be activated
		// Contrary to the player, it only controls the visuals, not the life regen changes, which are done in the ModBuff
		public bool lifeRegenDebuff;

		public override void ResetEffects(NPC npc) {
			lifeRegenDebuff = false;
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (!npc.canDisplayBuffs) {
				// Under certain conditions (mainly custom world generation seeds), some NPC's appearance is not modified by debuffs
				return;
			}

			if (lifeRegenDebuff) {
				if (!Main.rand.NextBool(4)) {
					Dust dust = Dust.NewDustDirect(npc.position - new Vector2(2f, 2f), npc.width + 4, npc.height + 4, DustID.InfernoFlame, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, Color.Blue, 2.1f);
					dust.noGravity = true;
					dust.velocity *= 1.8f;
					dust.velocity.Y -= 0.5f;
					dust.noLight = true;
					if (Main.rand.NextBool(4))
					{
						dust.noGravity = false;
						dust.scale *= 0.5f;
					}
				}

				Lighting.AddLight(npc.Center, 0.4f, 0.4f, 0.5f);
				drawColor = NPC.buffColor(drawColor, 0.8f, 0.8f, 1f, 1f);
			}
		}
	}

	public class ExampleLifeRegenDebuffPlayer : ModPlayer
	{
		// Flag checking when life regen debuff should be activated
		public bool lifeRegenDebuff;

		public override void ResetEffects() {
			lifeRegenDebuff = false;
		}

		// Allows you to give the player a negative life regeneration based on its state (for example, the "On Fire!" debuff makes the player take damage-over-time)
		// This is typically done by setting player.lifeRegen to 0 if it is positive, setting player.lifeRegenTime to 0, and subtracting a number from player.lifeRegen
		// The player will take damage at a rate of half the number you subtract per second
		public override void UpdateBadLifeRegen() {
			if (lifeRegenDebuff) {
				// These lines zero out any positive lifeRegen. This is expected for all bad life regeneration effects
				if (Player.lifeRegen > 0) {
					Player.lifeRegen = 0;
				}
				// Player.lifeRegenTime used to increase the speed at which the player reaches its maximum natural life regeneration
				// So we set it to 0, and while this debuff is active, it never reaches it
				Player.lifeRegenTime = 0;
				// lifeRegen is measured in 1/2 life per second. Therefore, this effect causes 8 life lost per second
				Player.lifeRegen -= 16;
			}
		}

		public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright) {
			if (lifeRegenDebuff) {
				if (drawInfo.shadow == 0f && !Player.dead && Main.rand.NextBool(4)) {
					Dust dust = Dust.NewDustDirect(new Vector2(drawInfo.Position.X - 2f, drawInfo.Position.Y - 2f), Player.width + 4, Player.height + 4, DustID.InfernoFlame, Player.velocity.X * 0.4f, Player.velocity.Y * 0.4f, 100, Color.Blue, 2.1f);
					dust.noGravity = true;
					dust.velocity *= 1.8f;
					dust.velocity.Y -= 0.5f;
					drawInfo.DustCache.Add(dust.dustIndex);
				}

				fullBright = true;
			}
		}
	}
}
