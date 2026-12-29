using Terraria;
using Terraria.ID;

public class RemoveParameterTest
{
	void Method()
	{
		Item item = new Item();
		item.SetDefaults(1);
		item.SetDefaults(2, false);
		item.SetDefaults(3, true, null);
		item.SetDefaults(4, noMatCheck: false);
		item.SetDefaults(5, variant: null, noMatCheck: false);
		item.SetDefaults(6, Main.rand.NextBool() ? false : true);
		item.SetDefaults(7, variant: null, noMatCheck: Main.rand.NextBool() ? false : true);

		Player player = Main.LocalPlayer;
		player.GetItem(0, item, GetItemSettings.PickupItemFromWorld);
		player.GetItem(Main.myPlayer, item, GetItemSettings.PickupItemFromWorld);
		player.GetItem(plr: 0, newItem: item, settings: GetItemSettings.PickupItemFromWorld);

		player.AddBuff(BuffID.OnFire, 10, quiet: false, foodHack: true);
		player.AddBuff(BuffID.OnFire, 20, foodHack: false, quiet: true);
		player.AddBuff(BuffID.OnFire, 30, false, foodHack: false);
		player.AddBuff(BuffID.OnFire, 40, quiet: false);
		player.AddBuff(BuffID.OnFire, 50, foodHack: false);
		player.AddBuff(BuffID.OnFire, 60, true, false);
		player.AddBuff(BuffID.OnFire, 70, true);
	}

	void CheckMana(Player player, Item item, int amount, bool pay)
	{
		player.CheckMana(amount, pay, false);
		player.CheckMana(amount, blockQuickMana: false);
		player.CheckMana(amount, pay, default);
		player.CheckMana(item, amount, pay, false);
		player.CheckMana(item, blockQuickMana: false, pay: pay);
		player.CheckMana(item, amount, false);
		player.CheckMana(item, amount, true);
		player.CheckMana(amount, pay: pay);
	}

	void BlockQuickMana(Player player, Item item, int amount, bool pay, bool blockQuickMana)
	{
		player.CheckMana(amount, pay, true);
		player.CheckMana(item, blockQuickMana: blockQuickMana);
	}

	void CoinsCount(Item[] inventory, int firstSlot, int secondSlot, int[] ignoreSlots)
	{
		Utils.CoinsCount(out _, inventory, firstSlot, secondSlot);
		Utils.CoinsCount(out bool unused, inventory);
		Utils.CoinsCount(out var ignored, inventory, ignoreSlots);
		Utils.CoinsCount(inv: inventory, overFlowing: out _);
		Utils.CoinsCount(inventory);
	}

	void CoinsCombineStacks(long firstStack, long secondStack, long[] coinCounts)
	{
		Utils.CoinsCombineStacks(out var _, firstStack, secondStack);
		Utils.CoinsCombineStacks(out _, coinCounts);
		Utils.CoinsCombineStacks(firstStack, secondStack);
	}

	void UsedCoinOverflow(Item[] inventory, long[] coinCounts, bool overflow)
	{
		Utils.CoinsCount(out var used, inventory);
		_ = used;
		Utils.CoinsCombineStacks(out overflow, coinCounts);
		_ = overflow;
	}

	void NamedUnderscore(Item[] inventory, bool _)
	{
		Utils.CoinsCount(out _, inventory);
	}
}