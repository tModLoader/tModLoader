using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace ExampleMod.Content.Items
{
	// This file contains 4 classes: the abstract class handling the data, two implementations for the open and closed variant,
	// and a GlobalItem handling item pickup
	// It showcases how one can create an inventory attached to an item, handling items being picked up into it
	// The items can be retreived stack by stack via left clicking. A UI does not exist for the sake of keeping the example simple
	public abstract class ExampleInventoryItemBase : ModItem
	{
		public abstract int ConvertToItemType { get; }

		// All the code here assumes the length to be fixed, this simplifies saving/loading and netcode
		public static readonly int InvLength = 2; //TODO Debug, intended to be higher when finished debugging
		public Item[] Items;
		public Item[] NetStateClone;
		public BitArray UpdatedSlots;
		public static readonly Color CustomColor = new Color(200, 200, 200);

		protected ExampleInventoryItemBase() {
			Debug("ctor called");
			Items = new Item[InvLength];
			NetStateClone = new Item[InvLength];
			for (int i = 0; i < InvLength; i++) {
				Items[i] = new Item();
				NetStateClone[i] = new Item();
			}

			UpdatedSlots = new BitArray(InvLength);
		}

		public static LocalizedText ContentsText { get; private set; }
		public static LocalizedText ItemFormatText { get; private set; }

		public override void SetStaticDefaults() {
			// As both items use this text, we don't want both items to have duplicate localization entries, so we only register it to the open one
			var openModItem = ModContent.GetInstance<ExampleInventoryItem>();
			ContentsText ??= openModItem.GetLocalization("Contents");
			ItemFormatText ??= openModItem.GetLocalization("ItemFormat");
		}

		public override void SetDefaults() {
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Blue;
			Item.maxStack = 1; // This avoids having to deal with item stacking which is complicated with limited inventories

			// For this example, as there is no UI, the items are retreived through left click, this isn't needed otherwise
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useTime = 10;
			Item.useAnimation = 10;
		}

		public override bool CanUseItem(Player player) {
			return Items.Any(item => !item.IsAir);
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI != Main.myPlayer) {
				return true;
			}

			// Iterate in reverse, emulating a first-in-first-out inventory
			for (int i = Items.Length - 1; i >= 0; i--) {
				ref Item item = ref Items[i];
				if (!item.IsAir) {
					// If item does not fit the inventory or void bag, it will be picked up by the bag again.
					// If you don't want that, you could additionally check CanGoIntoInventoryOrVoidBagInstead before dropping it
					player.GetOrDropItem(item, GetItemSettings.PickupItemFromWorld);
					item = new Item();
					Main.NewText("net state changed of item inside bag");

					Item.NetStateChanged();
					Main.NewText("net state changed of bag");
					break;
				}
			}

			return true;
		}

		public override bool CanRightClick() {
			return true;
		}

		public override void RightClick(Player player) {
			// We need to preserve the inventory, so we simply store the reference and re-assign it, as SetDefaults otherwise destroys it
			var items = Items;

			Item.SetDefaults(ConvertToItemType);

			if (Item.ModItem is ExampleInventoryItemBase inventoryItem) {
				inventoryItem.Items = items;
			}
		}

		// Prevents the item stack change after right clicking
		public override bool ConsumeItem(Player player) {
			return false;
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			TooltipLine line = new TooltipLine(Mod, nameof(ContentsText), ContentsText.Value) {
				Color = CustomColor
			};
			tooltips.Add(line);

			for (int i = 0; i < Items.Length; i++) {
				Item item = Items[i];
				if (!item.IsAir) {
					// We display the name and stack of each item
					TooltipLine itemLine = new TooltipLine(Mod, "Item_" + i, ItemFormatText.Format(item.AffixName(), item.stack)) {
						Color = CustomColor
					};
					tooltips.Add(itemLine);
				}
			}
		}

		public override void UpdateInventory(Player player) {
			// if (Main.GameUpdateCount % 120 == 0) {
			// 	string s = "";
			// 	for (int i = 0; i < Items.Length; i++) {
			// 		if (!Items[i].IsAir) {
			// 			s += $"\n{Items[i].AffixName()} {Items[i].stack}";
			// 		}
			// 	}
			// 	Debug(s);
			// }
		}

		public override void SaveData(TagCompound tag) {
			tag["Items"] = Items.Select(ItemIO.Save).ToList();
		}

		public override void LoadData(TagCompound tag) {
			var list = tag.GetList<TagCompound>("Items").Select(ItemIO.Load).ToList();
			for (int i = 0; i < Math.Max(list.Count, Items.Length); i++) { //TODO Debug: when loading just after IO was implemented, the loaded list was empty (even though it shouldn't have been saved (or this hook being ran) in the first place?)
				Items[i] = i < list.Count ? list[i] : new Item();
			}
		}

		public override ModItem Clone(Item newEntity) {
			//Debug($"clone");
			var clone = (ExampleInventoryItemBase)base.Clone(newEntity);
			clone.Items = Items.Select(item => item.Clone()).ToArray();
			clone.NetStateClone = new Item[InvLength];
			for (int i = 0; i < InvLength; i++) {
				clone.NetStateClone[i] = new Item();
			}
			return clone;
		}

		public override void NetSend(BinaryWriter writer) {
			//What works:
			//* inventory movement (mouse etc)
			//* bag dropping
			//* picking up or giving back items from bag

			//What doesn't work
			//Opening a chest -> server does not send any ItemIO.Sends
			//Placing into an item frame -> client does not send any ItemIO.Sends
			//More stuff probably
			//What would fix it: "full" bool parameter in NetSend/Receive so the modder knows that the entire data needs to be handled
			Debug($"NetSend start: {string.Join(",", Items)}");
			BitArray bitArray = new BitArray(Items.Length);
			for (int i = 0; i < Items.Length; i++) {
				bitArray[i] = Items[i].IsNetStateDifferent(NetStateClone[i]);
				if (bitArray[i])
				{
					string PrintState(Item it) => $"[T{it.type} S{it.stack} P{it.prefix} N{it.NetStateVersion}]";
					Debug($"Items[{i}] {PrintState(Items[i])} different from NetStateClone[{i}] {PrintState(NetStateClone[i])}");
				}
				Items[i].CopyNetStateTo(NetStateClone[i]);
			}

			Utils.SendBitArray(bitArray, writer);

			for (int i = 0; i < Items.Length; i++) {
				if (bitArray[i]) {
					Debug($"send slot {i} {Items[i].AffixName()}");
					ItemIO.Send(Items[i], writer, true);
				}
			}
		}

		public override void NetReceive(BinaryReader reader) {
			BitArray bitArray = new BitArray(Items.Length);
			bitArray = Utils.ReceiveBitArray(Items.Length, reader);
			for (int i = 0; i < Items.Length; i++) {
				if (bitArray[i]) {
					Items[i] = ItemIO.Receive(reader, true);
					Debug($"recv slot {i} {Items[i].AffixName()}");
				}
			}
			Debug($"NetReceive end: {string.Join(",", Items)}");
		}

		public static void Debug(string msg) {
			if (Main.netMode == NetmodeID.Server)
				Console.WriteLine(msg);
			else
				Main.NewText(msg);

			ModContent.GetInstance<ExampleMod>().Logger.Info($"{(Main.netMode == NetmodeID.Server ? "server" : "client")} {msg}");
		}
	}

	public class ExampleInventoryItemGlobalItem : GlobalItem
	{
		private static readonly SoundStyle? PickupSound = SoundID.Tink.WithPitchOffset(-0.3f);

		private static void ModifyText(ref PopupText popupText, ref Color color, ref float shadowOffsetFactor, ref float alpha) {
			color = ExampleInventoryItemBase.CustomColor * 0.8f;
			alpha = 0.8f;
			shadowOffsetFactor *= 0.5f;
		}

		private static void PostInsertItem(Item item) {
			item.NetStateChanged();
			ExampleInventoryItemBase.Debug("net state changed of item inside bag");
		}

		private static readonly GetItemSettings Settings = new GetItemSettings(StepAfterHandlingSlotNormally: PostInsertItem);

		// To make sure the item can even be picked up, we need to return true if there's any space for the incoming item
		public override bool ItemSpace(Item item, Player player) {
			// Guards against items that shouldn't get picked up into extra inventories, like quest items or Etherian Mana
			if (!player.CanCustomInventoryAccept(item)) {
				return false;
			}

			if (!MatchesCustomItemFilter(item)) {
				return false;
			}

			// Go through every open bag in the player's inventory and check if there's space
			for (int i = 0; i < Main.InventorySlotsTotal; i++) {
				Item invItem = player.inventory[i];
				if (!invItem.IsAir && invItem.ModItem is ExampleInventoryItem openBag) {
					Item[] customInventory = openBag.Items;
					for (int j = 0; j < customInventory.Length; j++) {
						Item slot = customInventory[j];
						if (player.CanItemSlotAcceptPickup(slot, item)) {
							return true;
						}
					}
				}
			}

			return false;
		}

		public override bool OnPickup(WorldItem item, Player player) {
			// These checks should always be here, they ignore items not intended for inventory (or external inventories)
			if (ItemID.Sets.IsAPickup[item.type] || !player.CanCustomInventoryAccept(item.inner)) {
				return true;
			}

			// Here you can do your own checks, such as restricting certain item categories.
			// For the example, we ignore all items that don't match our custom item filter
			if (!MatchesCustomItemFilter(item.inner)) {
				return true;
			}

			// Here go checks that change the priority of which inventory the item will enter. By default (no checks here),
			// items will prioritize this bag over the player inventory or Void Bag as this hook runs before any vanilla code does.
			// For the example, we want it so the bag gets prioritized, meaning no code runs here
			// If you instead have a generic inventory, you may want it to be the last inventory that gets checked, hence why you
			// would need to check for if the item has space in the player inventory or Void Bag
			/*
			if (CanGoIntoInventoryOrVoidBagInstead(player, item.inner)) {
				return true;
			}
			*/

			return TryPickupItem(item, player);
		}

		// Helper method called during OnPickup (and optionally UseItem of the open bag)
		// If you want picked up items to always go into your bag first, remove this method
		public static bool CanGoIntoInventoryOrVoidBagInstead(Player player, Item item) {
			for (int j = 0; j < Main.InventorySlotsTotal; j++) {
				if (player.CanItemSlotAcceptPickup(player.inventory[j], item)) {
					// If there is space in the player inventory
					return true;
				}
			}

			if (player.ItemSpaceForCofveve(item)) {
				// If Void Bag is open and there is space in it
				return true;
			}

			return false;
		}

		// Helper method called during OnPickup and ItemSpace, needs to be the same check in both
		public static bool MatchesCustomItemFilter(Item item) {
			// Only accept items that place ores. If you want all items to go through, just keep the
			// "item.ModItem is not ExampleInventoryItemBase" as that prevents infinitely stacking bags into eachother
			return item.ModItem is not ExampleInventoryItemBase &&
				item.createTile > -1 && TileID.Sets.Ore[item.createTile];
		}

		private static bool TryPickupItem(WorldItem item, Player player) {
			// Go through every open bag in the player's inventory and attempt to insert the picked up item into it
			// This logic could be improved by prioritizing bags that already partially contain the item, it is left as an exercise for the reader
			for (int i = 0; i < Main.InventorySlotsTotal; i++) {
				Item invItem = player.inventory[i];
				if (!invItem.IsAir && invItem.ModItem is ExampleInventoryItem openBag) {
					int oldStack = item.stack;
					Item[] customInventory = openBag.Items;
					Main.NewText($"try placing {item}. {customInventory.Length}");
					Item leftoverItem = player.GetItem_CustomInventory(customInventory, item.inner, Settings, PickupSound, ModifyText);
					item.ReplaceWith(leftoverItem);

					if (oldStack != item.stack) {
						Main.NewText("net state changed of bag");
						openBag.Item.NetStateChanged();
					}

					if (item.IsAir) {
						return false; // Item has been fully added to the player's inventory, no need to continue
					}
				}
			}

			// Item has not been picked up entirely
			return true;
		}
	}

	// The item picks up items into its inventory (handled in ExampleInventoryItemGlobalItem), referred as "bag" in comments and code
	public class ExampleInventoryItem : ExampleInventoryItemBase
	{
		public override int ConvertToItemType => ModContent.ItemType<ExampleInventoryItemClosed>();

		// Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
		public override void AddRecipes() {
			CreateRecipe()
				.AddIngredient<ExampleItem>()
				.AddTile<Tiles.Furniture.ExampleWorkbench>()
				.Register();
		}
	}

	public class ExampleInventoryItemClosed : ExampleInventoryItemBase
	{
		public override int ConvertToItemType => ModContent.ItemType<ExampleInventoryItem>();
	}
}
