using ExampleMod.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Common.GlobalBuffs
{
	// Showcases how to work with life regeneration and "damage over time" buffs.
	// For a basic example ModBuff that does not modify anything, see ExampleLifeRegenDebuff
	public class ExampleDamageOverTimeGlobalBuff : GlobalBuff
	{
		public override void ModifyLifeRegen(int type, NPC npc, ref NPC.LifeRegenBuffModifiers modifiers) {
			// Important:
			// 1. When checking for if type is a "damage over time" buff, you don't check the NPC flags directly like NPC.poisoned, instead,
			// you should compare type against the BuffID of that buff directly, or use it to index a set.
			// 2. If the presence of "damage over time" buffs is needed instead, use NPC.HasLifeRegenBuff, only use it when referring to other buffs that the NPC has, and only when checking for type as mentioned above,
			// otherwise your code will run for every buff that is on the NPC, or wrongly attribute modifications to other buffs. For other buffs, checking the flag directly is fine
			// 3. Modifications done in this hook are all attributed to the buff matching the type parameter. This will be reflected in the stats reported in

			// Natural life regeneration example:
			if (type == BuffID.Bleeding && npc.type == NPCID.Drippler) {
				// Even though the Bleeding text says "Cannot regenerate life", that text is only visible to the player, so let's make an NPC regenerate life from it
				modifiers.AddNaturalRegen(30);
				// Since this is a "damage over time" debuff already, we have to explicitly allow natural regeneration, as by default it gets cancelled out
				modifiers.AllowNaturalRegen();
				// You can test this by using a Harpoon against a Drippler, its HP will slightly increase as it's bigger than the "damage over time"
			}

			// Catalyst Band/Accelerated Afflictions example:
			// Found in ExampleCatalystBand

			// Oiled/"damage over time" triggering when other buffs are present example:
			if (type == BuffID.Ichor && npc.HasLifeRegenBuff(BuffID.Sets.TriggersOiled)) {
				// Ichor will now add "damage over time" if any buff within TriggersOiled is present on the NPC
				modifiers.AddDamage(50, 50);
				// You can test this by using a Golden Shower and then a Flare Gun with Flare ammo against a Armored Skeleton (immune to neither)
				// For ease of seeing that it works, damageNumber is set to 50, which will be displayed as it's much higher than anything else in that set
			}

			// "damage over time" multipliers and flat increase example:
			if (type == BuffID.OnFire && npc.type == NPCID.ZombieRaincoat) {
				// On Fire! on a Raincoat Zombie will deal half the base damage. Applied before flat increases, as seen below with an example
				modifiers.ScaleBaseDamage(0.5f);
				// You can test this by using a Flare Gun with Flare ammo against a Raincoat Zombie

				if (npc.stinky) {
					// The NPC takes additional damage from On Fire!
					modifiers.AddFlatDamage(10);
					// You can test this by additionally using a Stink Potion

					// The resulting damage reported is calculated like this:
					// OnFire adds 8 to base damage, then it gets multipled by 0.5, then 10 is added, resulting in 14, which is 7 damage per second
					// This number will appear in the chat every second, implemented through RaincoatZombieGlobalNPC at the bottom of the file
					npc.GetGlobalNPC<RaincoatZombieGlobalNPC>().displayStat = true;
				}
			}

			if (npc.type == ModContent.NPCType<ExampleZombieThief>()) {
				// If you don't check for a particular buff type, this will apply to all buffs.
				// Make Example Zombie Thief take half damage from every "damage over time" debuff
				modifiers.ScaleFinalDamage(0.5f);
				// You can test this by applying any debuff against Example Zombie Thief and then against Armored Skeleton, the numbers will appear half as often for the former

				// Cancelling damage altogether is better done in GlobalNPC.ModifyLifeRegenNPC, see DamageOverTimeGlobalNPC
			}
		}
	}

	// See DamageOverTimeGlobalNPC for a more detailed breakdown of how PostLifeRegen works
	public class RaincoatZombieGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) {
			return entity.type == NPCID.ZombieRaincoat;
		}

		public bool displayStat = false;

		public override void ResetEffects(NPC npc) {
			displayStat = false;
		}

		public override void PostLifeRegen(NPC npc, NPC.LifeRegenStats stats) {
			if (displayStat && Main.GameUpdateCount % 60 == 0) {
				float dps = stats.GetContributionFromBuff(BuffID.OnFire) / 2;
				Main.NewText($"Raincoat Zombie is taking {-dps} damage per second from 'On Fire!'");
				Main.NewText($"Expected damage: 7. Current life: {npc.life}");
			}
		}
	}
}
