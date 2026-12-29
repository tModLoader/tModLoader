using Terraria;
using Terraria.ID;

public class RemoveParameterTest
{
	void Method()
	{
		Item item = new Item();
		item.SetDefaults(1);
		item.SetDefaults(2);
		item.SetDefaults(3, null);
		item.SetDefaults(4);
		item.SetDefaults(5, variant: null);
		item.SetDefaults(6);
		item.SetDefaults(7, variant: null);

		Player player = Main.LocalPlayer;
		player.GetItem(item, GetItemSettings.PickupItemFromWorld);
		player.GetItem(item, GetItemSettings.PickupItemFromWorld);
		player.GetItem(newItem: item, settings: GetItemSettings.PickupItemFromWorld);

		player.AddBuff(BuffID.OnFire, 10);
		player.AddBuff(BuffID.OnFire, 20);
		player.AddBuff(BuffID.OnFire, 30);
		player.AddBuff(BuffID.OnFire, 40);
		player.AddBuff(BuffID.OnFire, 50);
		player.AddBuff(BuffID.OnFire, 60);
		player.AddBuff(BuffID.OnFire, 70);
	}

	void CheckMana(Player player, Item item, int amount, bool pay)
	{
		player.CheckMana(amount, pay);
		player.CheckMana(amount);
		player.CheckMana(amount, pay);
		player.CheckMana(item, amount, pay);
		player.CheckMana(item, pay: pay);
		player.CheckMana(item, amount, false);
		player.CheckMana(item, amount, true);
		player.CheckMana(amount, pay: pay);
	}

	void BlockQuickMana(Player player, Item item, int amount, bool pay, bool blockQuickMana)
	{
#if COMPILE_ERROR
		player.CheckMana(amount, pay, true)/* tModPorter Note: blockQuickMana was removed, CheckMana may use quick mana. */;
		player.CheckMana(item, blockQuickMana: blockQuickMana)/* tModPorter Note: blockQuickMana was removed, CheckMana may use quick mana. */;
#endif
	}

	void CoinsCount(Item[] inventory, int firstSlot, int secondSlot, int[] ignoreSlots)
	{
		Utils.CoinsCount(inventory, firstSlot, secondSlot);
		Utils.CoinsCount(inventory);
		Utils.CoinsCount(inventory, ignoreSlots);
		Utils.CoinsCount(inv: inventory);
		Utils.CoinsCount(inventory);
	}

	void CoinsCombineStacks(long firstStack, long secondStack, long[] coinCounts)
	{
		Utils.CoinsCombineStacks(firstStack, secondStack);
		Utils.CoinsCombineStacks(coinCounts);
		Utils.CoinsCombineStacks(firstStack, secondStack);
	}

	void UsedCoinOverflow(Item[] inventory, long[] coinCounts, bool overflow)
	{
#if COMPILE_ERROR
		Utils.CoinsCount(out var used, inventory)/* tModPorter Note: overFlowing was removed as it generally went unused, please check your own caps. */;
		_ = used;
		Utils.CoinsCombineStacks(out overflow, coinCounts)/* tModPorter Note: overFlowing was removed as it generally went unused, please check your own caps. */;
		_ = overflow;
#endif
	}

	void NamedUnderscore(Item[] inventory, bool _)
	{
#if COMPILE_ERROR
		Utils.CoinsCount(out _, inventory)/* tModPorter Note: overFlowing was removed as it generally went unused, please check your own caps. */;
#endif
	}
}
