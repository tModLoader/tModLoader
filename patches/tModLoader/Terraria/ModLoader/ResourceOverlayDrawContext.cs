using Terraria.DataStructures;
using Terraria.GameContent.UI.ResourceSets;

namespace Terraria.ModLoader;

public struct ResourceOverlayDrawContext
{
	/// <summary>
	/// A snapshot of the player's health and mana stats
	/// </summary>
	public readonly PlayerStatsSnapshot Snapshot;

	/// <summary>
	/// The data that will be drawn
	/// </summary>
	public DrawData Data;

	/// <summary>
	/// Which resource is being drawn
	/// </summary>
	public ResourceType Type;

	/// <summary>
	/// If the texture being drawn is a 'filled' texture, meaning it represents
	/// the actual health value is not a 'framing' texture
	/// </summary>
	public bool Filled;

	public readonly int ResourceStart;
	public readonly int ResourceCount;

	/// <summary>
	/// Which heart/star/bar/panel is being drawn<br/>
	/// <b>NOTE:</b> This value starts at <see cref="ResourceStart"/> (typically 0,)
	/// and has a max of <see cref="ResourceStart"/> + <see cref="ResourceCount"/>
	/// </summary>
	public readonly int ResourceIndex;

	/// <summary>
	/// The resource display set that this context is drawing from
	/// </summary>
	public readonly IPlayerResourcesDisplaySet DisplaySet;

	/// <summary>
	/// Creates a context for drawing resources from a display set
	/// </summary>
	/// <param name="snapshot">A snapshot of a player's life and mana stats</param>
	/// <param name="displaySet">The display set that this context is for</param>
	/// <param name="index">The resource number within the resource set</param>
	/// <param name="start">The starting resource number (typically 0)</param>
	/// <param name="count">The number of resources in the set</param>
	/// <param name="data">The data being drawn</param>
	public ResourceOverlayDrawContext(PlayerStatsSnapshot snapshot, IPlayerResourcesDisplaySet displaySet, bool drawingLife, bool filled, int index, int start, int count, DrawData data)
	{
		Snapshot = snapshot;
		DisplaySet = displaySet;
		Type = drawingLife ? ResourceType.Health : ResourceType.Mana;
		Filled = filled;
		ResourceIndex = index;
		ResourceStart = start;
		ResourceCount = count;
		Data = data;
	}

	public void Draw()
	{
		Data.Draw(Main.spriteBatch);
	}
}
