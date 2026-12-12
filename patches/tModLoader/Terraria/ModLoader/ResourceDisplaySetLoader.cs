using System.Collections.Generic;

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
}
