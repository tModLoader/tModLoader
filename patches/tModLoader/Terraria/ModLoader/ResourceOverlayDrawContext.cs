using System.IO;
using Terraria.DataStructures;
using Terraria.GameContent.UI.ResourceSets;

namespace Terraria.ModLoader;

public struct ResourceOverlayDrawContext
{
	/// <summary>
	/// A snapshot of the player's health and mana stats
	/// </summary>
	public PlayerStatsSnapshot Snapshot { get; init; }

	/// <summary>
	/// The data that will be drawn
	/// </summary>
	public DrawData Data;

	/// <summary>
	/// Which resource is being drawn
	/// </summary>
	public ResourceType Type { get; init; }

	/// <summary>
	/// If the texture being drawn is a 'filled' texture, meaning it represents
	/// the actual health value is not a 'framing' texture
	/// </summary>
	public bool Filled;

	public int ResourceStart { get; init; }
	public int ResourceCount { get; init; }

	/// <summary>
	/// Which heart/star/bar/panel is being drawn<br/>
	/// <b>NOTE:</b> This value starts at <see cref="ResourceStart"/> (typically 0,)
	/// and has a max of <see cref="ResourceStart"/> + <see cref="ResourceCount"/>
	/// </summary>
	public int ResourceIndex { get; init; }

	/// <summary>
	/// The resource display set that this context is drawing from
	/// </summary>
	public IPlayerResourcesDisplaySet DisplaySet { get; init; }

	/// <summary>
	/// The original path of the texture
	/// </summary>
	public string FullName { get; init; }

	public string Name => Path.GetFileName(FullName);

	public void Draw()
	{
		Data.Draw(Main.spriteBatch);
	}
}
