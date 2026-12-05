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
	public class VanillaLifeOverlay : ModResourceOverlay
	{
		// These fields are used to cache the result of ModContent.Request<Texture2D>()
		private Asset<Texture2D> heartTexture, fancyPanelTexture, barsFillingTexture, barsPanelTexture;

		public override void PostDrawResource(ResourceOverlayDrawContext context) {
			int exampleFruits = Main.LocalPlayer.GetModPlayer<ExampleStatIncreasePlayer>().exampleLifeFruits;

			if (context.Type != ResourceType.Health)
				return;

			heartTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/ClassicLifeOverlay");
			barsFillingTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/BarsLifeOverlay_Fill");

			bool classic = context.DisplaySet is ClassicPlayerResourcesDisplaySet or FancyClassicPlayerResourcesDisplaySet;
			bool bars = context.DisplaySet is HorizontalBarsPlayerResourcesDisplaySet or ExampleReversedBarsDisplay;

			// Life resources are drawn over in groups of two
			if (context.ResourceIndex - context.ResourceStart >= 2 * exampleFruits)
				return;

			if (context.Filled && classic) {
				// Draw over the Classic & Fancy hearts
				context.Data.texture = heartTexture.Value;
				context.Draw();
			}
			else if (context.Filled && bars) {
				// Draw over the Bars hearts
				context.Data.texture = barsFillingTexture.Value;
				context.Draw();
			}
			else if (!context.Filled && classic) {
				// Draw over the Fancy heart panels
				DrawFancyPanelOverlay(context);
			}
			else if (!context.Filled && bars && context.Name is "HP_Panel_Middle") {
				// Draw over the Bars middle life panels
				DrawBarsPanelOverlay(context);
			}
		}

		// Drawing over the panel backgrounds is not required.
		// This example just showcases changing the "inner" part of the heart panels to more closely resemble the example life fruit.
		private void DrawFancyPanelOverlay(ResourceOverlayDrawContext context) {
			// The original position refers to the entire panel slice.
			// However, since this overlay only modifies the "inner" portion of the slice (aka the part behind the heart),
			// the position should be modified to compensate for the sprite size difference
			Vector2 positionOffset;

			if (context.ResourceIndex - context.ResourceStart == context.Snapshot.AmountOfLifeHearts - 1) {
				// Final panel to draw has a special "Fancy" variant.  Determine whether it has panels to the left of it
				if (context.Name is "Heart_Single_Fancy") {
					// First and only panel in this panel's row
					positionOffset = new Vector2(8, 8);
				}
				else {
					// Other panels existed in this panel's row
					// Vanilla texture is "Heart_Right_Fancy"
					positionOffset = new Vector2(8, 8);
				}
			}
			else if (context.Name is "Heart_Left") {
				// First panel in this row
				positionOffset = new Vector2(4, 4);
			}
			else if (context.Name is "Heart_Middle") {
				// Any panel that has a panel to its left AND right
				positionOffset = new Vector2(0, 4);
			}
			else {
				// Final panel in the first row
				// Vanilla texture is "Heart_Right"
				positionOffset = new Vector2(0, 4);
			}

			// "context" contains information used to draw the resource
			// If you want to draw directly on top of the vanilla hearts, just replace the texture and have the context draw the new texture
			fancyPanelTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/FancyLifeOverlay_Panel");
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
			barsPanelTexture ??= ModContent.Request<Texture2D>("ExampleMod/Common/UI/ResourceOverlay/BarsLifeOverlay_Panel");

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
