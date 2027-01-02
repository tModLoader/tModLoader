using System.Collections.Generic;

namespace Terraria.ID;

public partial class BuffID
{
	public partial class Sets
	{
		/// <summary>
		/// An NPC will automatically become immune (<see cref="NPC.buffImmune"/>) to the indexed buff type if it is already immune to any buff in the corresponding List. <br/>
		/// For NPCs with <see cref="NPCID.Sets.ImmuneToWhipTags"/> or <see cref="NPCID.Sets.ImmuneToRegularBuffs"/> set to true, the reverse of that logic is used to automatically set the NPC as vulnerable: The NPC will automatically become vulnerable to the indexed buff type if it is specifically vulnerable to all of the buffs in the corresponding List.<br/><br/>
		/// This set helps standardize several buff immunity inheritance rules that are effectively present in Terraria while providing modders the ability to do the same. For example, all NPC with immunity to <see cref="OnFire"/> are also immune to <see cref="OnFire3"/> (aka, "On Fire!" and "Hellfire").<br/>
		/// Modders can use this set to create buffs that act as variants of existing buffs, and should inherit the immunity value of those existing buffs. NPC from Terraria and other mods will automatically have these immunity rules applied, regardless of mod load order.
		/// </summary>
		public static List<int>[] GrantImmunityWith = Factory.CreateCustomSet<List<int>>(null,
			OnFire3, new List<int>() { OnFire }, // 47
			OnFire, new List<int>() { OnFire3 },
			Frostburn2, new List<int>() { Frostburn }, // 28
			Frostburn, new List<int>() { Frostburn2 },
			// These are not fully reciprocal. If immune to Venom, then immune to Poisoned, but not necessarily the other way.
			Poisoned, new List<int>() { Venom },
			Bleeding, new List<int>() { Poisoned },
			Hemorrhage, new List<int>() { Poisoned },
			// Technically BrokenArmor<-Ichor is fully reciprocal, but is defined as unidirectional in the code, so kept as is
			BrokenArmor, new List<int>() { Ichor } // 5
		);

		// Values taken from matching flags in NPC.DOTTally_Vanilla turned to BuffIDs in NPC.DOTTally_TML
		/// <summary>
		/// If <see langword="true"/> for a given <see cref="BuffID"/>, then this buff's "damage over time" will be amplified, such as by <see cref="BuffID.Slimed"/> or when a slime is carrying wood.
		/// <br/> Contains buffs that involve fire or fire-like visuals.
		/// </summary>
		public static bool[] Flammable = Factory.CreateBoolSet(OnFire, OnFire3, Frostburn, Frostburn2, CursedInferno, ShadowFlame);

		// Values taken from matching flags in NPC.DOTTally_Vanilla turned to BuffIDs in NPC.DOTTally_TML
		/// <summary>
		/// If <see langword="true"/> for a given <see cref="BuffID"/>, then this buff's presence will trigger <see cref="BuffID.Oiled"/>'s "damage over time" effect.
		/// <br/> Contains buffs that involve fire or fire-like visuals.
		/// </summary>
		public static bool[] TriggersOiled = Factory.CreateBoolSet(OnFire, OnFire3, Frostburn, Frostburn2, CursedInferno, ShadowFlame);

		// Values taken from matching flags in NPC.DOTTally_Vanilla turned to BuffIDs in NPC.DOTTally_TML
		/// <summary>
		/// If <see langword="true"/> for a given <see cref="BuffID"/>, then this buff's "damage over time" will be amplified by <see cref="ItemID.CatalystBand"/>.
		/// <br/> Contains most generic "damage over time" buffs, excludes certain weapon-specific buffs.
		/// </summary>
		public static bool[] AcceleratedByCatalystBand = Factory.CreateBoolSet(Poisoned, Bleeding, Hemorrhage, OnFire, OnFire3, Frostburn, Frostburn2, CursedInferno, Venom, PotentAcid, ChlorophyteSpore, ShadowFlame);

		static Sets()
		{
			for (int i = 0; i < GrantImmunityWith.Length; i++) {
				GrantImmunityWith[i] ??= new List<int>(); // Done here instead of CreateCustomSet to not share List reference.
			}
		}
	}
}
