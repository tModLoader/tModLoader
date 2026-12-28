using ExampleMod.Content.Biomes;
using Terraria;
using Terraria.GameContent.FishDropRules;

namespace ExampleMod.Common
{
	public static class ExampleFishingConditions {
		public static AFishingCondition ExampleSurfaceBiome = new AFishDropRulePopulator.DelegateFishingCondition(context => context.Player.InModBiome<ExampleSurfaceBiome>());
		public static AFishingCondition ExampleUndergroundBiome = new AFishDropRulePopulator.DelegateFishingCondition(context => context.Player.InModBiome<ExampleUndergroundBiome>());
		public static AFishingCondition ExampleBiomeAny = new AFishDropRulePopulator.DelegateFishingCondition(context => context.Player.InModBiome<ExampleSurfaceBiome>() || context.Player.InModBiome<ExampleUndergroundBiome>());

		public static AFishingCondition PlayerUpsidedown = new AFishDropRulePopulator.DelegateFishingCondition(context => context.Player.gravDir == -1);
		public static AFishingCondition NotHoneyNorLava = new AFishDropRulePopulator.DelegateFishingCondition(context => !context.Fisher.inHoney || !context.Fisher.inLava);
	}
}
