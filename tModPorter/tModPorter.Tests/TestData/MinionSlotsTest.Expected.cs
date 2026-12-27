using Terraria;
using Terraria.ID;

public class MinionSlotsTest
{
	void WholeSlots(Projectile projectile, int itemType) {
		projectile.minionSlots = 0;
		projectile.minionSlots = 1;
		ItemID.Sets.StaffMinionSlotsRequired[itemType] = 2;
	}

	void IntegerSlots(Projectile projectile, int itemType, int slots) {
		projectile.minionSlots = slots;
		ItemID.Sets.StaffMinionSlotsRequired[itemType] = slots;
	}

	void FractionalSlots(Projectile projectile, int itemType, float cost) {
#if COMPILE_ERROR
		projectile.minionSlots = 0.5f/* tModPorter Suggestion: If this minion is paired or multi-segmented, assign an integer minion cost to one and leave the rest as 0 */;
		ItemID.Sets.StaffMinionSlotsRequired[itemType] = cost/* tModPorter Suggestion: If this minion is paired or multi-segmented, assign an integer minion cost to one and leave the rest as 0 */;
		projectile.minionSlots /= 2f/* tModPorter Suggestion: If this minion is paired or multi-segmented, assign an integer minion cost to one and leave the rest as 0 */;
#endif
	}

	void Unrelated(float minionSlots, float[] StaffMinionSlotsRequired, int itemType) {
		minionSlots = 1f;
		StaffMinionSlotsRequired[itemType] = 1f;
	}

#if COMPILE_ERROR
	float UsedSlots(Player player) => player.slotsMinions/* tModPorter Note: Removed. Manually add owned projectiles' minionSlots */;
#endif
}
