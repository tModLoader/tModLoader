using Terraria;
using Terraria.ID;

public class MinionSlotsTest
{
	void WholeSlots(Projectile projectile, int itemType) {
		projectile.minionSlots = 0f;
		projectile.minionSlots = 1f;
		ItemID.Sets.StaffMinionSlotsRequired[itemType] = 2.0F;
	}

	void IntegerSlots(Projectile projectile, int itemType, int slots) {
		projectile.minionSlots = slots;
		ItemID.Sets.StaffMinionSlotsRequired[itemType] = slots;
	}

	void FractionalSlots(Projectile projectile, int itemType, float cost) {
		projectile.minionSlots = 0.5f;
		ItemID.Sets.StaffMinionSlotsRequired[itemType] = cost;
		projectile.minionSlots /= 2f;
	}

	void Unrelated(float minionSlots, float[] StaffMinionSlotsRequired, int itemType) {
		minionSlots = 1f;
		StaffMinionSlotsRequired[itemType] = 1f;
	}

	float UsedSlots(Player player) => player.slotsMinions;
}
