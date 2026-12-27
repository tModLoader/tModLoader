using System.Collections.Generic;
using Terraria.ModLoader;

namespace Terraria.ID;

public partial class LiquidID
{
#if !TMLANALYZER
	public static class Sets
	{
		public static SetFactory Factory = new SetFactory(LiquidLoader.LiquidCount, "LiquidID", Search);

		/// <summary> The item created when a bucket is used on a liquid selected. </summary>
		public static int[] FilledBucketItem = Factory.CreateIntSet(-1, Water, ItemID.WaterBucket, Lava, ItemID.LavaBucket, Honey, ItemID.HoneyBucket);

		/// <summary> What items a liquid can be absorbed by. Used for defining sponges. </summary>
		public static List<int>[] CanBeAbsorbedBy = Factory.CreateCustomSet<List<int>>(null,
			Water, new List<int>() { ItemID.SuperAbsorbantSponge, ItemID.UltraAbsorbantSponge },
			Shimmer, new List<int>() { ItemID.SuperAbsorbantSponge, ItemID.UltraAbsorbantSponge },
			Lava, new List<int>() { ItemID.LavaAbsorbantSponge, ItemID.UltraAbsorbantSponge },
			Honey, new List<int>() { ItemID.HoneyAbsorbantSponge, ItemID.UltraAbsorbantSponge }
		);

		static Sets()
		{
			for (int i = 0; i < CanBeAbsorbedBy.Length; i++) {
				CanBeAbsorbedBy[i] ??= new List<int>() { ItemID.UltraAbsorbantSponge }; // Done here instead of CreateCustomSet to not share List reference.
			}
		}
	}
#endif
}
