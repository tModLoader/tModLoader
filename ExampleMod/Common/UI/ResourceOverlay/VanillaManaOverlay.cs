using ExampleMod.Common.Players;
using ExampleMod.Common.UI.ExampleDisplaySets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.UI.ResourceSets;
using Terraria.ModLoader;

namespace ExampleMod.Common.UI.ResourceOverlay
{
	public class VanillaManaOverlay : ModResourceOverlay
	{
		// These fields are used to cache the result of ModContent.Request<Texture2D>()
		private Asset<Texture2D> starTexture, fancyPanelTexture, barsFillingTexture, barsPanelTexture;

		// Unlike VanillaLifeOverlay, every star is drawn over by this hook.
		public override void PostDrawResource(ResourceOverlayDrawContext context) {
			int exampleMana = Main.LocalPlayer.GetModPlayer<ExampleStatIncreasePlayer>().exampleManaCrystals;

			if (context.Type != ResourceType.Mana)
				return;

			starTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/ClassicManaOverlay");
			barsFillingTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/BarsManaOverlay_Fill");

			bool classic = context.DisplaySet is ClassicPlayerResourcesDisplaySet or FancyClassicPlayerResourcesDisplaySet;
			bool bars = context.DisplaySet is HorizontalBarsPlayerResourcesDisplaySet or ExampleReversedBarsDisplay;

			// Life resources are drawn over in groups of two
			if (context.ResourceIndex - context.ResourceStart >= 2 * exampleMana)
				return;

			if (context.Filled && classic) {
				// Draw over the Classic & Fancy stars
				context.Data.texture = starTexture.Value;
				context.Draw();
			}
			else if (context.Filled && bars) {
				// Draw over the Bars mana bars
				context.Data.texture = barsFillingTexture.Value;
				context.Draw();
			}
			else if (!context.Filled && classic) {
				// Draw over the Fancy star panels
				DrawFancyPanelOverlay(context);
			}
			else if (!context.Filled && bars && context.Name is "MP_Panel_Middle") {
				// Draw over the Bars middle mana panels
				DrawBarsPanelOverlay(context);
			}
		}

		// Drawing over the panel backgrounds is not required.
		// This example just showcases changing the "inner" part of the star panels to more closely resemble the example life fruit.
		private void DrawFancyPanelOverlay(ResourceOverlayDrawContext context) {
			// The original position refers to the entire panel slice.
			// However, since this overlay only modifies the "inner" portion of the slice (aka the part behind the star),
			// the position should be modified to compensate for the sprite size difference
			Vector2 positionOffset;

			if (context.ResourceIndex - context.ResourceStart == context.Snapshot.AmountOfManaStars - 1) {
				// Final panel in the column.  Determine whether it has panels above it
				if (context.Name is "Star_Single") {
					// First and only panel
					positionOffset = new Vector2(4, 4);
				}
				else {
					// Other panels existed above this panel
					// Vanilla texture is "Star_C"
					positionOffset = new Vector2(4, 0);
				}
			}
			else if (context.Name is "Star_A") {
				// First panel in the column
				positionOffset = new Vector2(4, 4);
			}
			else {
				// Any panel that has a panel above AND below it
				// Vanilla texture is "Star_B"
				positionOffset = new Vector2(4, 0);
			}

			// "context" contains information used to draw the resource
			// If you want to draw directly on top of the vanilla stars, just replace the texture and have the context draw the new texture
			fancyPanelTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/FancyManaOverlay_Panel");
			context.Data.texture = fancyPanelTexture.Value;
			// Due to the replacement texture and the vanilla texture having different dimensions, the source needs to also be modified
			context.Data.sourceRect = null;
			context.Data.position += positionOffset;
			context.Draw();
		}

		// Drawing over the panel backgrounds is not required.
		// This example just showcases changing the "inner" part of the bar panels to more closely resemble the example life fruit.
		private void DrawBarsPanelOverlay(ResourceOverlayDrawContext context) {
			// Draw over the Bars middle life panels
			// "context" contains information used to draw the resource
			// If you want to draw directly on top of the vanilla bar panels, just replace the texture and have the context draw the new texture
			barsPanelTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/BarsManaOverlay_Panel");
			context.Data.texture = barsPanelTexture.Value;
			// Due to the replacement texture and the vanilla texture having different heights, the source needs to also be modified
			context.Data.sourceRect = null;
			// The original position refers to the entire panel slice.
			// However, since this overlay only modifies the "inner" portion of the slice (aka the part behind the bar filling),
			// the position should be modified to compensate for the sprite size difference
			context.Data.position.Y += 6;
			context.Draw();
		}
	}
}
