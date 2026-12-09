using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.ResourceSets;

namespace Terraria.ModLoader;

public static class ResourceDisplaySetLoader
{
	public static int DisplaySetCount => displaySets.Count;

	internal static readonly IList<ModResourceDisplaySet> displaySets = new List<ModResourceDisplaySet>();
	internal static readonly IList<ModResourceOverlay> overlays = new List<ModResourceOverlay>();

	internal static int Add(ModResourceDisplaySet displaySet)
	{
		displaySets.Add(displaySet);
		return DisplaySetCount - 1;
	}

	public static ModResourceDisplaySet GetDisplaySet(int type)
	{
		return type >= 0 && type < DisplaySetCount ? displaySets[type] : null;
	}

	internal static void Unload()
	{
		displaySets.Clear();
		overlays.Clear();

		Main.ResourceSetsManager.ResetToVanilla();
	}

	public static bool PreDrawResource(ref ResourceOverlayDrawContext context)
	{
		bool result = true;

		foreach (ModResourceOverlay overlay in overlays) {
			result &= overlay.PreDrawResource(ref context);
		}

		return result;
	}

	public static void PostDrawResource(ResourceOverlayDrawContext context)
	{
		foreach (ModResourceOverlay overlay in overlays) {
			overlay.PostDrawResource(context);
		}
	}

	/// <summary>
	/// Draws a resource, typically life or mana
	/// </summary>
	/// <param name="drawContext">The drawing context</param>
	public static void DrawResource(ResourceOverlayDrawContext drawContext)
	{
		if (PreDrawResource(ref drawContext))
			drawContext.Draw();
		PostDrawResource(drawContext);
	}

	public static bool PreDrawResourceDisplay(PlayerStatsSnapshot snapshot, IPlayerResourcesDisplaySet displaySet, bool drawingLife, ref Color textColor, out bool drawText)
	{
		bool result = true;
		drawText = true;

		foreach (ModResourceOverlay overlay in overlays) {
			result &= overlay.PreDrawResourceDisplay(snapshot, displaySet, drawingLife, ref textColor, out bool draw);
			drawText &= draw;
		}

		return result;
	}

	public static void PostDrawResourceDisplay(PlayerStatsSnapshot snapshot, IPlayerResourcesDisplaySet displaySet, bool drawingLife, Color textColor, bool drawText)
	{
		foreach (ModResourceOverlay overlay in overlays) {
			overlay.PostDrawResourceDisplay(snapshot, displaySet, drawingLife, textColor, drawText);
		}
	}

	public static bool DisplayHoverText(PlayerStatsSnapshot snapshot, IPlayerResourcesDisplaySet displaySet, bool drawingLife)
	{
		bool result = true;

		foreach (ModResourceOverlay overlay in overlays) {
			result &= overlay.DisplayHoverText(snapshot, displaySet, drawingLife);
		}

		return result;
	}
}
