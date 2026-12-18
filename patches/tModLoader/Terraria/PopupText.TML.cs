using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Terraria;

public partial class PopupText
{
	/// <summary>
	/// The <see cref="ItemRarityID"/> this <see cref="PopupText"/> uses for its main color.
	/// </summary>
	public int rarity;

	public delegate void DelegateModifyPopupText(ref PopupText popupText, ref Color color, ref float shadowOffsetFactor, ref float alpha);
	public DelegateModifyPopupText ModifyPopupText = null;
}
