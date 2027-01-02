using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Common.GlobalNPCs
{
	// This class showcases modifications one can do regarding NPC life regeneration, and how to retreive statistics about them.
	// To test them, use Hel-fire and Dark Lance on Paladin.
	// see ExampleDamageOverTimeGlobalBuff for details on adjusting it on the side of buffs, and ExampleLifeRegenDebuff for a basic ModBuff implementation.
	internal class DamageOverTimeGlobalNPC : GlobalNPC
	{
		// This example applies the modifications to the Paladin NPC only
		public override bool AppliesToEntity(NPC entity, bool lateInstantiation) {
			return entity.type == NPCID.Paladin;
		}

		public override void ModifyLifeRegenBuff(NPC npc, int buffType, ref NPC.LifeRegenBuffModifiers modifiers) {
			// You can use this hook to act on the modifiers of the provided buff. It is showcased in ExampleCatalystBand
		}

		public override void ModifyLifeRegenNPC(NPC npc, ref NPC.LifeRegenNPCModifiers modifiers) {
			// These modifications apply after buffs set life regeneration

			// We can make an NPC receive life regeneration that ignores "damage over time", similar to slimes carrying Life Crystal
			if (npc.life < npc.lifeMax / 2) {
				// If Paladin is below half health, receive 100 life regeneration, which translates into 50 life per second
				modifiers.AddBonusRegen(100);
			}

			// Paladin will never receive more than 50 negative life regeneration, which translates to 25 "damage over time" per second
			modifiers.SetLifeRegenLossCap(50);
			// You can also set it to 0, that will disable all "damage over time"

			// If Paladin has any natural life regeneration, this cancels it
			modifiers.PreventNaturalRegen();
		}

		public override void PostLifeRegen(NPC npc, NPC.LifeRegenStats stats) {
			// No negative value indicates there is no "damage over time" present (but does not say anything about bonus regen being present)
			if (stats.BeforeBonus >= 0) {
				return;
			}

			if (Main.GameUpdateCount % 60 == 0) {
				float damageFromShadowFlame = stats.GetContributionFromBuff(BuffID.ShadowFlame);
				if (damageFromShadowFlame < 0) {
					Main.NewText($"I am taking {-damageFromShadowFlame / 2} damage per second from 'Shadowflame'!");
				}

				float damageFromHellfire = stats.GetContributionFromBuff(BuffID.OnFire3);
				if (damageFromHellfire < 0) {
					Main.NewText($"I am taking {-damageFromHellfire / 2} damage per second from 'Hellfire'!");
				}
			}

			if (Main.GameUpdateCount % 60 == 0) {
				Main.NewText($"I am taking {-stats.BeforeBonus / 2} damage per second!");

				// If you apply both Shadowflame and Hellfire onto Paladin, you will notice the reported values don't add up.
				// That is because it has set SetLifeRegenLossCap(50), while both buffs add 30 each, which is 60 in total.
				// Same thing will happen if you apply only one of these buffs while having Catalyst Band equipped, as it's a x2 multiplier.
				// If you need to account for that, multiply the value by stats.GetLifeRegenCapPercent()
				float percent = stats.GetCapPercent();
				if (percent < 1) {
					Main.NewText($"Damage cap is reached! Currently only {percent} of the total damage is applied.");
				}

				// Alternatively, you can access the pre-cap and cap values directly
				int pre_cap = stats.FromBuffs;
				int cap = stats.LossCap;

				if (stats.IsCapped()) {
					Main.NewText($"Damage cap is reached! Total damage: {pre_cap}, actual damage applied: {cap}");
				}

				// Or values from buffs directly, use at your own discretion
				if (stats.Buffs.TryGetValue(BuffID.ShadowFlame, out NPC.LifeRegenBuffModifiers buffModifiers)) {
					int lossBase = buffModifiers.LossBase;
				}
			}
		}
	}
}
