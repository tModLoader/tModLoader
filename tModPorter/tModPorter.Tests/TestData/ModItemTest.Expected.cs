using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

public class ModItemTest : ModItem
{
	public void IdentifierTest() {
		Console.Write(Mod);
		Item.SetDefaults(0);
		Console.Write(Item);
		Item.accessory = true;
		Console.Write(Item.accessory);
		Item.useTime += 2;

#if COMPILE_ERROR
		Console.WriteLine(Item.IsCandidateForReforge/* tModPorter Note: Removed. Use `Item.CanHavePrefixes()` to check whether an item is reforgeable */);
		Item.CloneWithModdedDataFrom(Item)/* tModPorter Note: Removed. Use Clone, ResetPrefix or Refresh */;
#endif

		Item.ResearchUnlockCount = 1;
	}

	public override void SetStaticDefaults()
	{
		/* Tooltip.SetDefault(
			"This tooltip\n" +
			"Has multiple lines"); */
		AmmoID.Sets.IsSpecialist[Type] = true;
		/* Not working when qualified
		ID.AmmoID.Sets.IsRocket[Type] = true;
		Terraria.ID.AmmoID.Sets.IsRocket[Type] = true;
		*/

		ArmorIDs.Head.Sets.HidesHead[Item.headSlot] = true;
	}

#if COMPILE_ERROR
	public override bool IgnoreDamageModifiers/* tModPorter Note: Removed. If you returned true, consider leaving Item.DamageType as DamageClass.Default, or make a custom DamageClass which returns StatInheritanceData.None in GetModifierInheritance */ => false;

	public override bool OnlyShootOnSwing/* tModPorter Note: Removed. If you returned true, set Item.useTime to a multiple of Item.useAnimation */ => false;
#endif

	protected override bool CloneNewInstances => false;

	public override ModItem Clone(Item newEntity) { return null; }

#if COMPILE_ERROR
	public override void PreReforge()/* tModPorter Note: Use CanReforge instead for logic determining if a reforge can happen. */ { return false; /* comment */ }
#endif

	public override bool? UseItem(Player player)/* tModPorter Suggestion: Return null instead of false */ { return true; /* comment */ }

	public override void HoldStyle(Player player, Rectangle heldItemFrame) { /* comment */ }

	public override void UseStyle(Player player, Rectangle heldItemFrame) { /* comment */ }

	public override bool CanEquipAccessory(Player player, int slot, bool modded)/* tModPorter Suggestion: Consider using new hook CanAccessoryBeEquippedWith */ { return true; /* comment */ }

	public override void NetReceive(BinaryReader reader) { /* Empty */ }

	public override void ModifyWeaponKnockback(Player player, ref StatModifier knockback) { /* Empty */ }

	public override void ModifyWeaponCrit(Player player, ref float crit) { /* Empty */ }

	public override void ModifyWeaponDamage(Player player, ref StatModifier damage) {
		// not-yet-implemented
		damage += 0.1f;
		damage *= 0.2f;
		damage.Flat += 4;
		// instead-expect
#if COMPILE_ERROR
		add += 0.1f;
		mult *= 0.2f;
		flat += 4;
#endif
	}

	public override void OnCreated(ItemCreationContext context) {
		if (context is RecipeItemCreationContext) { }
		else if (context is InitializationItemCreationContext) { }
	}

#if COMPILE_ERROR
	public override bool DrawHead()/* tModPorter Note: Removed. In SetStaticDefaults, use ArmorIDs.Head.Sets.HidesHead[Item.headSlot] = true if you returned false */ { return true; /* Empty */ }

	public override bool DrawBody()/* tModPorter Note: Removed. In SetStaticDefaults, use ArmorIDs.Body.Sets.HidesTopSkin[Item.bodySlot] = true if you returned false */ { return true; /* Empty */ }

	public override bool DrawLegs()/* tModPorter Note: Removed. In SetStaticDefaults, use ArmorIDs.Legs.Sets.HidesBottomSkin[Item.legSlot] = true if you returned false for an accessory of EquipType.Legs, and ArmorIDs.Shoe.Sets.OverridesLegs[Item.shoeSlot] = true if you returned false for an accessory of EquipType.Shoes */ { return true; /* Empty */ }

	public override void DrawHands(ref bool drawHands, ref bool drawArms)/* tModPorter Note: Removed. In SetStaticDefaults, use ArmorIDs.Body.Sets.HidesHands[Item.bodySlot] = false if you had drawHands set to true. If you had drawArms set to true, you don't need to do anything */ { /* Empty */ }

	public override void DrawHair(ref bool drawHair, ref bool drawAltHair)/* tModPorter Note: Removed. In SetStaticDefaults, use ArmorIDs.Head.Sets.DrawFullHair[Item.headSlot] = true if you had drawHair set to true, and ArmorIDs.Head.Sets.DrawHatHair[Item.headSlot] = true if you had drawAltHair set to true */ { /* Empty */ }

	public override bool? CanBurnInLava()/* tModPorter Note: Removed. Use ItemID.Sets.IsLavaImmuneRegardlessOfRarity or add a method hook to On_Item.CheckLavaDeath */ => null;
#endif

	public override void LoadData(TagCompound tag) { /* Empty */ }

#if COMPILE_ERROR
	public override void SaveData(TagCompound tag)/* tModPorter Suggestion: Edit tag parameter instead of returning new TagCompound */ => new TagCompound();
#endif

	public override void ExtractinatorUse(int extractinatorBlockType, ref int resultType, ref int resultStack) { /* Empty */ }

	public override void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers) { }
	public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) { }
	public override void ModifyHitPvp(Player player, Player target, ref Player.HurtModifiers modifiers) { }
	public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo) { }

#if COMPILE_ERROR
	public override void AutoLightSelect(ref bool dryTorch, ref bool wetTorch, ref bool glowstick)/* tModPorter Note: Removed. Use ItemID.Sets.Torches[Type], ItemID.Sets.WaterTorches[Type], and ItemID.Sets.Glowsticks[Type] in SetStaticDefaults */
	{
		dryTorch = true;
	}
#endif

#if COMPILE_ERROR
	public override bool IsQuestFish()/* tModPorter Note: Removed. Set with ItemID.Sets.IsQuestFish instead */ { }

	public override bool IsArmorSet()/* tModPorter Note: Removed. Armor sets are now declarative, use AddArmorSet */ { return false; }
#endif

	public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus) { }

	public override void GetHealLife(Player player, bool quickHeal, bool tooltip, ref int healValue) { }

	public override void GetHealMana(Player player, bool quickHeal, bool tooltip, ref int healValue) { }

	public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale, SpriteEffects spriteEffects) {
		return base.PreDrawInInventory(spriteBatch, position, frame, drawColor, itemColor, origin, scale * 0.5f, spriteEffects);
	}

	public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale, SpriteEffects spriteEffects) {
		spriteBatch.Draw(TextureAssets.MagicPixel.Value, position, frame, drawColor, 0f, origin, scale, SpriteEffects.None, 0f);
	}

	void DrawIcon(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale) {
#if COMPILE_ERROR
		if (ItemLoader.PreDrawInInventory(item, spriteBatch, position, frame, drawColor, itemColor, origin, scale)/* tModPorter Note: Supply the sprite effects used to draw the item, or SpriteEffects.None for intentionally unflipped drawing */) {
			spriteBatch.Draw(TextureAssets.Item[item.type].Value, position, frame, drawColor, 0f, origin, scale, SpriteEffects.None, 0f);
		}

		ItemLoader.PostDrawInInventory(item, spriteBatch, position, frame, drawColor, itemColor, origin, scale)/* tModPorter Note: Supply the sprite effects used to draw the item, or SpriteEffects.None for intentionally unflipped drawing */;
#endif
	}

	void DrawIconWithEffects(Item item, SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale, SpriteEffects spriteEffects) {
		_ = ItemLoader.PreDrawInInventory(item, spriteBatch, position, frame, drawColor, itemColor, origin, scale, spriteEffects);
		ItemLoader.PostDrawInInventory(item, spriteBatch, position, frame, drawColor, itemColor, origin, scale, spriteEffects: spriteEffects);
	}
}