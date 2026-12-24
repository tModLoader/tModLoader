using System;
using Terraria;
using Terraria.ModLoader;

namespace ExampleMod.Common.Systems
{
	public class ExampleLuckSystem : ModSystem
	{
		public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts) {
			// Vanilla resets Player.SceneMetrics.HasGardenGnome during every SceneMetrics scan and keeps Player.HasGardenGnomeNearby synced with it, sending a luck update packet every time the two fields differ.
			// TileCountsAvailable runs at the end of each scan, after vanilla assigns HasGardenGnome, so setting the flag here keeps both fields in agreement. See ExampleLuckPlayer for the luck bonus itself.
			Main.LocalPlayer.SceneMetrics.HasGardenGnome = true;
		}
	}
}
