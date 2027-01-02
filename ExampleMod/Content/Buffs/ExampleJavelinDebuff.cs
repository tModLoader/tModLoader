using ExampleMod.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Content.Buffs
{
	public class ExampleJavelinDebuff : ModBuff
	{
		public override void SetStaticDefaults() {
			// NPCs will automatically be immune to this buff if they are immune to BoneJavelin. SkeletronHead and SkeletronPrime are immune to BoneJavelin.
			BuffID.Sets.GrantImmunityWith[Type].Add(BuffID.BoneJavelin);
		}

		public override void ModifyLifeRegen(NPC npc, ref NPC.LifeRegenBuffModifiers modifiers) {
			// Apply 3 damage per second for each javelin sticking inside the NPC
			// It only works if ai[0] is 1 when sticking and ai[1] is the target npc index, which is what IsStickingToTarget and TargetWhoAmI correspond to.
			modifiers.AddStackedProjectile(ModContent.ProjectileType<ExampleJavelinProjectile>(), 3);
		}
	}
}
