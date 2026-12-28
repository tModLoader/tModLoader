using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Golf;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader.Core;
using Terraria.ModLoader.IO;
using Terraria.Utilities;

namespace Terraria.ModLoader;

/// <summary>
/// This class serves as a place for you to place all your properties and hooks for each item.
/// <br/> To use it, simply create a new class deriving from this one. Implementations will be registered automatically.
/// <para/> The <see href="https://github.com/tModLoader/tModLoader/wiki/Basic-Item">Basic Item Guide</see> teaches the basics of making a modded item.
/// </summary>
public abstract class ModItem : ModType<Item, ModItem>, ILocalizedModType
{
	/// <summary>
	/// The item object that this ModItem controls.
	/// </summary>
	public Item Item => Entity;

	/// <summary>
	/// Shorthand for <c>Item.type</c>.
	/// </summary>
	public int Type => Item.type;

	public virtual string LocalizationCategory => "Items";

	/// <summary>
	/// The translations for the display name of this item.
	/// </summary>
	public virtual LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), PrettyPrintName);

	/// <summary>
	/// The translations for the tooltip of this item.
	/// </summary>
	public virtual LocalizedText Tooltip => this.GetLocalization(nameof(Tooltip), () => "");

	/// <summary>
	/// The file name of this type's texture file in the mod loader's file space. <br/>
	/// The resulting  Asset&lt;Texture2D&gt; can be retrieved using <see cref="TextureAssets.Item"/> indexed by <see cref="Type"/> if needed. <br/>
	/// You can use a vanilla texture by returning <c>$"Terraria/Images/Item_{ItemID.ItemNameHere}"</c> <br/>
	/// </summary>
	public virtual string Texture => (GetType().Namespace + "." + Name).Replace('.', '/');//GetType().FullName.Replace('.', '/');

	// Helper methods that automatically link up UpdateArmorSet and automatically assign SetBonus localization key.

	/// <summary>
	/// Creates and registers a typical armor set consisting of the provided <paramref name="Head"/>, <paramref name="Body"/>, and <paramref name="Legs"/> armor items. <see cref="ItemID.None"/> can be used for any armor slot that is irrelevant to the armor set.
	/// <para/> When a player is wearing these items, <paramref name="Effect"/> will run. <paramref name="Effect"/> can be used to apply stat changes to the player. The <see cref="UpdateArmorSet(Player, ArmorSetBonus)"/> method will also run for all items involved in the armor set and would be necessary if the effects depend on instanced item data. Use whichever approach you prefer.
	/// <para/> <paramref name="LocalizedText"/> is the tooltip text for the armor set. If unassigned, the automatically derived "Mods.{ModName}.Items.{ItemName}.SetBonus" key will be created and used.
	/// <para/> <paramref name="PrimaryPart"/> indicates which equipment slot is responsible differentiating this set bonus from other similar set bonuses that share the remaining equipment items. This affects the tooltip of equipment items that are in the inventory instead of equipped. Rather than displaying the set bonus tooltip, they will display "Changes with (head/torso/leg) piece" since it is unknown which <paramref name="PrimaryPart"/> the item will be paired with. If unassigned, the items will all display the set bonus tooltip as usual.
	/// <para/> <paramref name="Identifier"/> can be used to differentiate between multiple <see cref="ArmorSetBonus"/>. If unassigned, the default values will be <see cref="ModType.FullName"/> ("ModName/ModItemName"). To avoid name collisions, we recommend prepending "ModName/" to the identifier in most cases.
	/// <para/> For armor sets with multiple options and sharing the same tooltip text, use <see cref="CreateArmorSet(LocalizedText, string, ArmorSetBonus.ArmorSetEffect, ArmorSetBonus.PartType)"/> instead. For armor sets with multiple options but different tooltip text, use this method multiple times alongside setting <paramref name="PrimaryPart"/>.
	/// </summary>
	public void AddArmorSet(int Head, int Body, int Legs, LocalizedText LocalizedText = null, string Identifier = null, ArmorSetBonus.ArmorSetEffect Effect = null, ArmorSetBonus.PartType PrimaryPart = ArmorSetBonus.PartType.None)
	{
		ArmorSetBonuses.Add(Head, Body, Legs, Identifier ?? this.FullName, LocalizedText ?? this.GetLocalization("SetBonus"), Effect, PrimaryPart);
	}

	/// <inheritdoc cref="AddArmorSet(int, int, int, LocalizedText, string, ArmorSetBonus.ArmorSetEffect, ArmorSetBonus.PartType)"/>
	public void AddArmorSet<THead, TBody, TLegs>(LocalizedText LocalizedText = null, string Identifier = null, ArmorSetBonus.ArmorSetEffect Effect = null, ArmorSetBonus.PartType PrimaryPart = ArmorSetBonus.PartType.None)
		where THead : ModItem
		where TBody : ModItem
		where TLegs : ModItem
	{
		AddArmorSet(ModContent.ItemType<THead>(), ModContent.ItemType<TBody>(), ModContent.ItemType<TLegs>(), LocalizedText, Identifier, Effect, PrimaryPart);
	}

	/// <summary>
	/// Similar to <see cref="AddArmorSet(int, int, int, LocalizedText, string, ArmorSetBonus.ArmorSetEffect, ArmorSetBonus.PartType)"/>, except this method is used to create multiple armor set options at once, all sharing the same identifier, armor set bonuses, tooltips, and primary part value. Follow-up this method with one or more calls to the <see cref="ArmorSetBonus.Builder.Set(int, int, int)"/> method, then finalize the armor sets by calling <see cref="ArmorSetBonus.Builder.Add"/>.
	/// <para/> For example, <c>CreateArmorSet().Set(head, body, legs).Set(alternateHead, alternateBody, alternateLegs).Add();</c> adds 2 armor sets. The items are not interchangeable.
	/// <para/> Use <see cref="ArmorSetBonus.Builder.Set(int[], int[], int[])"/> instead to make every option interchangeable.
	/// </summary>
	public ArmorSetBonus.Builder CreateArmorSet(LocalizedText LocalizedText = null, string Identifier = null, ArmorSetBonus.ArmorSetEffect Effect = null, ArmorSetBonus.PartType PrimaryPart = ArmorSetBonus.PartType.None)
	{
		return new ArmorSetBonus.Builder(Identifier ?? this.FullName, LocalizedText ?? this.GetLocalization("SetBonus"), Effect, PrimaryPart);
	}

	protected override Item CreateTemplateEntity() => new() { ModItem = this };

	protected override void ValidateType()
	{
		base.ValidateType();

		if (!IsCloneable)
			Cloning.WarnNotCloneable(GetType());
	}

	protected sealed override void Register()
	{
		ModTypeLookup<ModItem>.Register(this);

		Item.ResetStats(ItemLoader.Register(this));
		Item.ModItem = this;

		var autoloadEquip = GetType().GetAttribute<AutoloadEquip>();
		if (autoloadEquip != null) {
			foreach (var equip in autoloadEquip.equipTypes) {
				if (equip == EquipType.Voice)
					EquipLoader.AddVoiceSlot(Mod, this);
				else
					EquipLoader.AddEquipTexture(Mod, $"{Texture}_{equip}", equip, this);
			}
		}

		OnCreated(new InitializationItemCreationContext());
	}

	public sealed override void SetupContent()
	{
		ItemLoader.SetDefaults(Item, createModItem: false);
		AutoStaticDefaults();
		SetStaticDefaults();
		ItemID.Search.Add(FullName, Type);
	}

	/// <summary>
	/// This is where you set all your item's properties, such as width, damage, shootSpeed, defense, etc. There are many properties that must be set for an item to do anything at all so it is best to consult examples, <see href="https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod/Content/Items">such as those in ExampleMod</see>, to get an idea of what is required for the type of item you are making.
	/// <para/> There are many useful methods such as <see cref="Item.DefaultToPlaceableTile(int, int)"/> and <see cref="Item.DefaultToRangedWeapon(int, int, int, float, bool)"/> to easily set the variables needed for that type of item all at once.
	/// <para/> The <see cref="Item.CloneDefaults(int)"/> method can be used to clone the item defaults of an item.
	/// </summary>
	public virtual void SetDefaults()
	{
	}

	/// <summary>
	/// Gets called when your item spawns in world.
	/// <para/> Called on the local client or the server where Item.NewItem is called.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="source"></param>
	public virtual void OnSpawn(WorldItem item, IEntitySource source)
	{
	}

	/// <summary>
	/// Called when this item is created. The <paramref name="context"/> parameter indicates the context of the item creation and can be used in logic for the desired effect.
	/// <para/> Called on the local client only, except during mod loading on clients and the server where it is called once for every ModItem.
	/// <para/> Known <see cref="ItemCreationContext"/> include: <see cref="InitializationItemCreationContext"/>, <see cref="BuyItemCreationContext"/>, <see cref="JourneyDuplicationItemCreationContext"/>, and <see cref="RecipeItemCreationContext"/>. Some of these provide additional context such as how <see cref="RecipeItemCreationContext"/> includes the items consumed to craft this created item.
	/// </summary>
	public virtual void OnCreated(ItemCreationContext context)
	{
	}

	/// <summary>
	/// Automatically sets certain defaults. Override this if you do not want the properties to be set for you.
	/// </summary>
	public virtual void AutoDefaults()
	{
		EquipLoader.SetSlot(Item);
	}

	/// <summary>
	/// Automatically sets certain static defaults. Override this if you do not want the properties to be set for you.
	/// </summary>
	public virtual void AutoStaticDefaults()
	{
		TextureAssets.Item[Item.type] = ModContent.Request<Texture2D>(Texture);

		if (ModContent.RequestIfExists<Texture2D>(Texture + "_Flame", out var flameTexture)) {
			TextureAssets.ItemFlame[Item.type] = flameTexture;
		}

		Item.ResearchUnlockCount = 1;
	}

	/// <summary>
	/// Allows you to manually choose what prefix an item will get.
	/// </summary>
	/// <returns>The ID of the prefix to give the item, -1 to use default vanilla behavior</returns>
	public virtual int ChoosePrefix(UnifiedRandom rand) => -1;

	/// <summary>
	/// Allows you to change whether or not a weapon receives melee prefixes. Return true if the item should receive melee prefixes and false if it should not.
	/// </summary>
	public virtual bool MeleePrefix()
		=> Item.DamageType.GetsPrefixesFor(DamageClass.Melee) && !Item.noUseGraphic;

	/// <summary>
	/// Allows you to change whether or not a weapon receives generic prefixes. Return true if the item should receive generic prefixes and false if it should only receive them from another category.
	/// </summary>
	public virtual bool WeaponPrefix()
		=> (Item.DamageType.GetsPrefixesFor(DamageClass.Melee) && Item.noUseGraphic) || Item.DamageType.GetsPrefixesFor(DamageClass.Generic);

	/// <summary>
	/// Allows you to change whether or not a weapon receives ranged prefixes. Return true if the item should receive ranged prefixes and false if it should not.
	/// </summary>
	public virtual bool RangedPrefix()
		=> Item.DamageType.GetsPrefixesFor(DamageClass.Ranged);

	/// <summary>
	/// Allows you to change whether or not a weapon receives magic prefixes. Return true if the item should receive magic prefixes and false if it should not.
	/// </summary>
	public virtual bool MagicPrefix()
		=> Item.DamageType.GetsPrefixesFor(DamageClass.Magic);

	/// <summary>
	/// Allows you to change whether or not a weapon receives summon prefixes. Return true if the item should receive summon prefixes and false if it should not
	/// </summary>
	public virtual bool SummonPrefix()
		=> Item.DamageType.GetsPrefixesFor(DamageClass.Summon);

	/// <summary>
	/// To prevent putting the item in the tinkerer slot, return false when pre is -3.
	/// To prevent rolling of a prefix on spawn, return false when pre is -1.
	/// To force rolling of a prefix on spawn, return true when pre is -1.
	///
	/// To reduce the probability of a prefix on spawn (pre == -1) to X%, return false 100-4X % of the time.
	/// To increase the probability of a prefix on spawn (pre == -1) to X%, return true (4X-100)/3 % of the time.
	///
	/// To delete a prefix from an item when the item is loaded, return false when pre is the prefix you want to delete.
	/// Use AllowPrefix to prevent rolling of a certain prefix.
	/// </summary>
	/// <param name="pre">The prefix being applied to the item, or the roll mode. -1 is when the item is naturally generated in a chest, crafted, purchased from an NPC, looted from a grab bag (excluding presents), or dropped by a slain enemy (if it's spawned with prefixGiven: -1). -2 is when the item is rolled in the tinkerer. -3 determines if the item can be placed in the tinkerer slot.</param>
	/// <param name="rand">The random number generator class to be used in random choices</param>
	/// <returns></returns>
	public virtual bool? PrefixChance(int pre, UnifiedRandom rand) => null;

	/// <summary>
	/// Force a re-roll of a prefix by returning false.
	/// </summary>
	public virtual bool AllowPrefix(int pre) => true;

	/// <summary>
	/// Called immediately after prefix stat changes are applied (as well as <see cref="ModPrefix.Apply(Item)"/>), facilitating item-specific tweaks to prefix effects.
	/// </summary>
	public virtual void ApplyPrefix(int pre) { }

	/// <summary>
	/// Returns whether or not this item can be used. By default returns true.
	/// <para/> Called on local, server, and remote clients.
	/// <br/><br/> The item may or not be used after this method is called, so logic in this method should have no side effects such as consuming items or resources.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	public virtual bool CanUseItem(Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows you to modify the autoswing (auto-reuse) behavior of this item without having to mess with Item.autoReuse.
	/// <para/> Useful to create effects like the Feral Claws which makes melee weapons and whips auto-reusable.
	/// <para/> Return true to enable autoswing (if not already enabled through autoReuse), return false to prevent autoswing. Returns null by default, which applies vanilla behavior.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player"> The player. </param>
	public virtual bool? CanAutoReuseItem(Player player) => null;

	/// <summary>
	/// Allows you to modify the location and rotation of this item in its use animation.
	/// <para/> Use <see cref="Player.isDisplayDollOrInanimate"/> to check if the player is a Mannequin for logic that shouldn't run on Mannequins.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player"> The player. </param>
	/// <param name="heldItemFrame"> The source rectangle for the held item's texture. </param>
	public virtual void UseStyle(Player player, Rectangle heldItemFrame) { }

	/// <summary>
	/// Allows you to modify the location and rotation of this item when the player is holding it.
	/// <para/> Use <see cref="Player.isDisplayDollOrInanimate"/> to check if the player is a Mannequin for logic that shouldn't run on Mannequins.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player"> The player. </param>
	/// <param name="heldItemFrame"> The source rectangle for the held item's texture. </param>
	public virtual void HoldStyle(Player player, Rectangle heldItemFrame) { }

	/// <summary>
	/// Allows you to make things happen when the player is holding this item (for example, torches make light and water candles increase spawn rate).
	/// <para/> Use <see cref="Player.isDisplayDollOrInanimate"/> to check if the player is a Mannequin for logic that shouldn't run on Mannequins.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void HoldItem(Player player)
	{
	}

	/// <summary>
	/// Allows you to change the effective useTime of an item.
	/// <para/> Note that this hook may cause items' actions to run less or more times than they should per a single use.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <returns> The multiplier on the usage time. 1f by default. Values greater than 1 increase the item use's length. </returns>
	public virtual float UseTimeMultiplier(Player player) => 1f;

	/// <summary>
	/// Allows you to change the effective useAnimation of an item.
	/// <para/> Note that this hook may cause items' actions to run less or more times than they should per a single use.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <returns>The multiplier on the animation time. 1f by default. Values greater than 1 increase the item animation's length. </returns>
	public virtual float UseAnimationMultiplier(Player player) => 1f;

	/// <summary>
	/// Allows you to safely change both useTime and useAnimation while keeping the values relative to each other.
	/// <para/> Useful for status effects.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <returns> The multiplier on the use speed. 1f by default. Values greater than 1 increase the overall item speed. </returns>
	public virtual float UseSpeedMultiplier(Player player) => 1f;

	/// <summary>
	/// Allows you to temporarily modify the amount of life a life healing item will heal for, based on player buffs, accessories, etc. This is only called for items with a <see cref="Item.healLife"/> value.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="quickHeal">Whether the item is being used through quick heal or not.</param>
	/// <param name="tooltip">Whether the item is being viewed for its tooltip or not.</param>
	/// <param name="healValue">The amount of life being healed.</param>
	public virtual void GetHealLife(Player player, bool quickHeal, bool tooltip, ref int healValue)
	{
	}

	/// <summary>
	/// Allows you to temporarily modify the amount of mana a mana healing item will heal for, based on player buffs, accessories, etc. This is only called for items with a <see cref="Item.healMana"/> value.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="quickHeal">Whether the item is being used through quick heal or not.</param>
	/// <param name="tooltip">Whether the item is being viewed for its tooltip or not.</param>
	/// <param name="healValue">The amount of mana being healed.</param>
	public virtual void GetHealMana(Player player, bool quickHeal, bool tooltip, ref int healValue)
	{
	}

	/// <summary>
	/// Allows you to temporarily modify the amount of mana this item will consume on use, based on player buffs, accessories, etc. This is only called for items with a mana value.
	/// <para/> <b>Do not</b> modify <see cref="Item.mana"/>, modify the <paramref name="reduce"/> and <paramref name="mult"/> parameters.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="reduce">Used for decreasingly stacking buffs (most common). Only ever use -= on this field.</param>
	/// <param name="mult">Use to directly multiply the item's effective mana cost. Good for debuffs, or things which should stack separately (eg meteor armor set bonus).</param>
	public virtual void ModifyManaCost(Player player, ref float reduce, ref float mult)
	{
	}

	/// <summary>
	/// Allows you to make stuff happen when a player doesn't have enough mana for the item they are trying to use.
	/// If the player has high enough mana after this hook runs, mana consumption will happen normally.
	/// Only runs once per item use.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="neededMana">The mana needed to use the item.</param>
	public virtual void OnMissingMana(Player player, int neededMana)
	{
	}

	/// <summary>
	/// Allows you to make stuff happen when a player consumes mana on use of this item.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="manaConsumed">The mana consumed from the player.</param>
	public virtual void OnConsumeMana(Player player, int manaConsumed)
	{
	}

	/// <summary>
	/// Allows you to dynamically modify the potion delay applied by a specific healing potion. <paramref name="baseDelay"/> and <see cref="Player.PotionDelayModifier"/> will be used to calculate a final potion delay, provided in <see cref="ApplyPotionDelay"/>.
	/// <br/><br/> Modders can modify <see cref="Player.PotionDelayModifier"/> directly in hooks like <see cref="ModItem.UpdateAccessory(Player, bool)"/> rather than use this hook to adjust potion delay times for all items.
	/// </summary>
	/// <param name="player">The player consuming the item.</param>
	/// <param name="baseDelay">The base potion delay length, in ticks.</param>
	public virtual void ModifyPotionDelay(Player player, ref int baseDelay)
	{
	}

	/// <summary>
	/// Called before the potion delay is applied to the player after consuming a healing potion.
	/// <br/><br/> Return false to prevent application of the <see cref="BuffID.PotionSickness"/> buff and setting <see cref="Player.potionDelay"/>.
	/// </summary>
	/// <param name="player">The player consuming the item.</param>
	/// <param name="potionDelay">The calculated potion delay.</param>
	public virtual bool ApplyPotionDelay(Player player, int potionDelay)
	{
		return true;
	}

	/// <summary>
	/// Allows you to dynamically modify a weapon's damage based on player and item conditions.
	/// Can be utilized to modify damage beyond the tools that DamageClass has to offer.
	/// <para/> <b>Do not</b> modify <see cref="Item.damage"/>, modify the <paramref name="damage"/> parameter.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="damage">The StatModifier object representing the totality of the various modifiers to be applied to the item's base damage.</param>
	public virtual void ModifyWeaponDamage(Player player, ref StatModifier damage)
	{
	}

	/// <summary>
	/// Allows you to set an item's sorting group in Journey Mode's duplication menu. This is useful for setting custom item types that group well together, or whenever the default vanilla sorting doesn't sort the way you want it.
	/// <para/> Note that this affects the order of the item in the listing, not which filters the item satisfies.
	/// </summary>
	/// <param name="itemGroup">The item group this item is being assigned to</param>
	public virtual void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
	{
	}

	/// <summary>
	/// Allows you to specify the <see cref="GolfHelper.ClubProperties"/> for a custom golf club item.<br/>
	/// This hook is only called if <see cref="ItemID.Sets.IsAGolfClub"/> is set to <see langword="true"/> for this item's type.
	/// Return <see langword="null"/> by default, which will result in a club that can't launch a ball.<br/>
	/// This method is not instanced.
	/// <para/><b><see cref="GolfHelper.ClubProperties"/> documentation:</b>
	/// <br/><inheritdoc cref="GolfHelper.ClubProperties" />
	/// </summary>
	public virtual GolfHelper.ClubProperties? GetGolfClubProperties()
	{
		return null;
	}

	/// <summary>
	/// Choose if this item will be consumed or not when used as bait. return null for vanilla behavior.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The Player that owns the bait</param>
	public virtual bool? CanConsumeBait(Player player)
	{
		return null;
	}

	/// <summary>
	/// Allows you to prevent an item from being researched by returning false. True is the default behavior.
	/// <para/> Called on the local client only.
	/// </summary>
	public virtual bool CanResearch()
	{
		return true;
	}

	/// <summary>
	/// Allows you to create custom behavior when an item is accepted by the Research function
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="fullyResearched">True if the item was completely researched, and is ready to be duplicated, false if only partially researched.</param>
	public virtual void OnResearched(bool fullyResearched)
	{
	}

	/// <summary>
	/// Allows you to dynamically modify a weapon's knockback based on player and item conditions.
	/// Can be utilized to modify damage beyond the tools that DamageClass has to offer.
	/// <para/> <b>Do not</b> modify <see cref="Item.knockBack"/>, modify the <paramref name="knockback"/> parameter.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="knockback">The StatModifier object representing the totality of the various modifiers to be applied to the item's base knockback.</param>
	public virtual void ModifyWeaponKnockback(Player player, ref StatModifier knockback)
	{
	}

	/// <summary>
	/// Allows you to dynamically modify a weapon's crit chance based on player and item conditions.
	/// Can be utilized to modify damage beyond the tools that DamageClass has to offer.
	/// <para/> <b>Do not</b> modify <see cref="Item.crit"/>, modify the <paramref name="crit"/> parameter.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player using the item.</param>
	/// <param name="crit">The total crit chance of the item after all normal crit chance calculations.</param>
	public virtual void ModifyWeaponCrit(Player player, ref float crit)
	{
	}

	/// <summary>
	/// Whether or not having no ammo prevents an item that uses ammo from shooting.
	/// Return false to allow shooting with no ammo in the inventory, in which case this item will act as if the default ammo for it is being used.
	/// Returns true by default.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	public virtual bool NeedsAmmo(Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows you to modify various properties of the projectile created by a weapon based on the ammo it is using. This hook is called on the ammo.
	/// <para/> The projectile's damage will be the sum of weapon and ammo damage. To scale the total, modify both <paramref name="weaponDamage"/> and <paramref name="ammoDamage"/>.
	/// <br/> <see cref="StatModifier.Flat"/> and <see cref="StatModifier.Base"/> damage bonuses from the player should be applied to one or the other, not both.
	/// <br/> For example, weapons shooting <see cref="ProjectileID.NanoBullet"/> multiplicatively increase both (<c>weaponDamage *= 1.25f; ammoDamage *= 1.25f</c>), while weapons shooting <see cref="ProjectileID.SandBallGun"/> and some arrow accessories add to <paramref name="ammoDamage"/>.Base (<c>ammoDamage.Base += 2</c>).
	/// <para/> Called on local and remote clients when a player is picking ammo but only on the local client when held projectiles are picking ammo.
	/// </summary>
	/// <param name="weapon">The item that is using this ammo.</param>
	/// <param name="player">The player using the item.</param>
	/// <param name="type">The ID of the fired projectile.</param>
	/// <param name="speed">The speed of the fired projectile.</param>
	/// <param name="weaponDamage">The damage modifier for the weapon, applied to <paramref name="weapon"/>'s <see cref="Item.damage"/>. See <see cref="Player.GetWeaponDamageModifier"/></param>
	/// <param name="ammoDamage">The damage modifier for the ammo, applied to this item's <see cref="Item.damage"/>.</param>
	/// <param name="knockback">The knockback of the fired projectile.</param>
	public virtual void PickAmmo(Item weapon, Player player, ref int type, ref float speed, ref StatModifier weaponDamage, ref StatModifier ammoDamage, ref float knockback)
	{
	}

	/// <summary>
	/// Whether or not the given ammo item is valid for this weapon. If this, or <see cref="CanBeChosenAsAmmo"/> on the ammo, returns false, then the ammo will not be valid for this weapon.
	/// <para/> By default, returns null and allows <see cref="Item.useAmmo"/> and <see cref="Item.ammo"/> to decide. Return true to make the ammo valid regardless of these fields, and return false to make it invalid.
	/// <para/> If false is returned, the <see cref="CanConsumeAmmo"/>, <see cref="CanBeConsumedAsAmmo"/>, <see cref="OnConsumeAmmo"/>, and <see cref="OnConsumedAsAmmo"/> hooks are never called.
	/// <para/> Called on local and remote clients.
	/// </summary>
	/// <param name="ammo">The ammo that the weapon is attempting to select.</param>
	/// <param name="player">The player which this weapon and the potential ammo belong to.</param>
	/// <returns></returns>
	public virtual bool? CanChooseAmmo(Item ammo, Player player)
	{
		return null;
	}

	/// <summary>
	/// Whether or not this ammo item is valid for the given weapon. If this, or <see cref="CanChooseAmmo"/> on the weapon, returns false, then the ammo will not be valid for this weapon.
	/// <para/> By default, returns null and allows <see cref="Item.useAmmo"/> and <see cref="Item.ammo"/> to decide. Return true to make the ammo valid regardless of these fields, and return false to make it invalid.
	/// <para/> If false is returned, the <see cref="CanConsumeAmmo"/>, <see cref="CanBeConsumedAsAmmo"/>, <see cref="OnConsumeAmmo"/>, and <see cref="OnConsumedAsAmmo"/> hooks are never called.
	/// <para/> Called on local and remote clients.
	/// </summary>
	/// <param name="weapon">The weapon attempting to select the ammo.</param>
	/// <param name="player">The player which the weapon and this potential ammo belong to.</param>
	/// <returns></returns>
	public virtual bool? CanBeChosenAsAmmo(Item weapon, Player player)
	{
		return null;
	}

	/// <summary>
	/// Whether or not the given ammo item will be consumed by this weapon.
	/// <para/> By default, returns true; return false to prevent ammo consumption.
	/// <para/> If false is returned, the <see cref="OnConsumeAmmo"/> and <see cref="OnConsumedAsAmmo"/> hooks are never called.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="ammo">The ammo that the weapon is attempting to consume.</param>
	/// <param name="player">The player which this weapon and the ammo belong to.</param>
	/// <returns></returns>
	public virtual bool CanConsumeAmmo(Item ammo, Player player)
	{
		return true;
	}

	/// <summary>
	/// Whether or not this ammo item will be consumed by the given weapon.
	/// <para/> By default, returns true; return false to prevent ammo consumption.
	/// <para/> If false is returned, the <see cref="OnConsumeAmmo"/> and <see cref="OnConsumedAsAmmo"/> hooks are never called.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="weapon">The weapon attempting to consume the ammo.</param>
	/// <param name="player">The player which the weapon and this ammo belong to.</param>
	/// <returns></returns>
	public virtual bool CanBeConsumedAsAmmo(Item weapon, Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows you to make things happen when the given ammo is consumed by this weapon.
	/// <para/> Called before the ammo stack is reduced, and is never called if the ammo isn't consumed in the first place.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="ammo">The ammo that this weapon is currently using.</param>
	/// <param name="player">The player which this weapon and the ammo belong to.</param>
	public virtual void OnConsumeAmmo(Item ammo, Player player)
	{
	}

	/// <summary>
	/// Allows you to make things happen when this ammo is consumed by the given weapon.
	/// <para/> Called before the ammo stack is reduced, and is never called if the ammo isn't consumed in the first place.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="weapon">The weapon that is currently using this ammo.</param>
	/// <param name="player">The player which the weapon and this ammo belong to.</param>
	public virtual void OnConsumedAsAmmo(Item weapon, Player player)
	{
	}

	/// <summary>
	/// Allows you to prevent this item from shooting a projectile on use. Returns true by default.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player"> The player using the item. </param>
	/// <returns></returns>
	public virtual bool CanShoot(Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows you to modify the position, velocity, type, damage and/or knockback of a projectile being shot by this item.
	/// <para/> These parameters will be provided to <see cref="Shoot(Player, EntitySource_ItemUse_WithAmmo, Vector2, Vector2, int, int, float)"/> where the projectile will actually be spawned.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player"> The player using the item. </param>
	/// <param name="position"> The center position of the projectile. </param>
	/// <param name="velocity"> The velocity of the projectile. </param>
	/// <param name="type"> The ID of the projectile. </param>
	/// <param name="damage"> The damage of the projectile. </param>
	/// <param name="knockback"> The knockback of the projectile. </param>
	public virtual void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
	}

	/// <summary>
	/// Allows you to modify this item's shooting mechanism. Return false to prevent vanilla's shooting code from running. Returns true by default.
	/// <para/> This method is called after the <see cref="ModifyShootStats"/> hook has had a chance to adjust the spawn parameters.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player"> The player using the item. </param>
	/// <param name="source"> The projectile source's information. </param>
	/// <param name="position"> The center position of the projectile. </param>
	/// <param name="velocity"> The velocity of the projectile. </param>
	/// <param name="type"> The ID of the projectile. </param>
	/// <param name="damage"> The damage of the projectile. </param>
	/// <param name="knockback"> The knockback of the projectile. </param>
	/// <returns></returns>
	public virtual bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		return true;
	}

	/// <summary>
	/// Changes the hitbox of this melee weapon when it is used.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="hitbox">The hitbox.</param>
	/// <param name="noHitbox">if set to <c>true</c> [no hitbox].</param>
	public virtual void UseItemHitbox(Player player, ref Rectangle hitbox, ref bool noHitbox)
	{
	}

	/// <summary>
	/// Allows you to give this melee weapon special effects, such as creating light or dust.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="hitbox">The hitbox.</param>
	public virtual void MeleeEffects(Player player, Rectangle hitbox)
	{
	}

	/// <summary>
	/// Allows you to determine whether this item can catch the given NPC.
	/// <para/> Return true or false to say the given NPC can or cannot be caught, respectively, regardless of vanilla rules.
	/// <para/> Returns null by default, which allows vanilla's NPC catching rules to decide the target's fate.
	/// <para/> If this returns false, <see cref="CombinedHooks.OnCatchNPC"/> is never called.
	/// <para/> NOTE: this does not classify the given item as an NPC-catching tool, which is necessary for catching NPCs in the first place. To do that, you will need to use <see cref="ItemID.Sets.CatchingTool"/>.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="target">The NPC the player is trying to catch.</param>
	/// <param name="player">The player attempting to catch the NPC.</param>
	/// <returns></returns>
	public virtual bool? CanCatchNPC(NPC target, Player player)
	{
		return null;
	}

	/// <summary>
	/// Allows you to make things happen when this item attempts to catch the given NPC.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="npc">The NPC which the player attempted to catch.</param>
	/// <param name="player">The player attempting to catch the given NPC.</param>
	/// <param name="failed">Whether or not the given NPC has been successfully caught.</param>
	public virtual void OnCatchNPC(NPC npc, Player player, bool failed)
	{
	}

	/// <summary>
	/// Allows you to dynamically modify this item's size for the given player, similarly to the effect of the Titan Glove.
	/// <para/> <b>Do not</b> modify <see cref="Item.scale"/>, modify the <paramref name="scale"/> parameter.
	/// <para/> Called on local and remote clients
	/// </summary>
	/// <param name="player">The player wielding this item.</param>
	/// <param name="scale">
	/// The scale multiplier to be applied to this item.<br></br>
	/// Will be 1.1 if the Titan Glove is equipped, and 1 otherwise.
	/// </param>
	public virtual void ModifyItemScale(Player player, ref float scale)
	{
	}

	/// <summary>
	/// Allows you to determine whether this melee weapon can hit the given NPC when swung. Return true to allow hitting the target, return false to block this weapon from hitting the target, and return null to use the vanilla code for whether the target can be hit. Returns null by default.
	/// <para/> Called on the client hitting the target.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="target">The target.</param>
	/// <returns></returns>
	public virtual bool? CanHitNPC(Player player, NPC target)
	{
		return null;
	}

	/// <summary>
	/// Allows you to determine whether a melee weapon can collide with the given NPC when swung.
	/// <para/> Use <see cref="CanHitNPC(Player, NPC)"/> instead for Flymeal-type effects.
	/// <para/> Called on the client hitting the target.
	/// </summary>
	/// <param name="meleeAttackHitbox">Hitbox of melee attack.</param>
	/// <param name="player">The player wielding this item.</param>
	/// <param name="target">The target npc.</param>
	/// <returns>
	/// Return true to allow colliding with target, return false to block the weapon from colliding with target, and return null to use the vanilla code for whether the target can be colliding. Returns null by default.
	/// </returns>
	public virtual bool? CanMeleeAttackCollideWithNPC(Rectangle meleeAttackHitbox, Player player, NPC target)
	{
		return null;
	}

	/// <summary>
	/// Allows you to modify the damage, knockback, etc., that this melee weapon does to an NPC.
	/// <para/> Called on the client hitting the target.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="target">The target.</param>
	/// <param name="modifiers">The strike.</param>
	public virtual void ModifyHitNPC(Player player, NPC target, ref NPC.HitModifiers modifiers)
	{
	}

	/// <summary>
	/// Allows you to create special effects when this melee weapon hits an NPC (for example how the Pumpkin Sword creates pumpkin heads).
	/// <para/> Called on the client hitting the target.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="target">The target.</param>
	/// <param name="hit">The strike.</param>
	/// <param name="damageDone">The actual damage dealt to/taken by the NPC.</param>
	public virtual void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
	{
	}

	/// <summary>
	/// Allows you to determine whether this melee weapon can hit the given opponent player when swung. Return false to block this weapon from hitting the target. Returns true by default.
	/// <para/> Called on the client hitting the target.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="target">The target.</param>
	/// <returns>
	///   <c>true</c> if this instance [can hit PVP] the specified player; otherwise, <c>false</c>.
	/// </returns>
	public virtual bool CanHitPvp(Player player, Player target)
	{
		return true;
	}

	/// <summary>
	/// Allows you to modify the damage, etc., that this melee weapon does to a player.
	/// <para/> Called on the client taking damage.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="target">The target.</param>
	/// <param name="modifiers"></param>
	public virtual void ModifyHitPvp(Player player, Player target, ref Player.HurtModifiers modifiers)
	{
	}

	/// <summary>
	/// Allows you to create special effects when this melee weapon hits a player.
	/// <para/> Called on the client taking damage.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="target">The target.</param>
	/// <param name="hurtInfo"></param>
	public virtual void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
	{
	}

	/// <summary>
	/// Allows you to make things happen when this item is used. The return value controls whether or not ApplyItemTime will be called for the player.
	/// <para/> Return true if the item actually did something, to force itemTime.
	/// <para/> Return false to keep itemTime at 0.
	/// <para/> Return null for vanilla behavior.
	/// <para/> Called on local, server, and remote clients.
	/// <br/><br/> Note the for right-click actions, this is currently only called on the local client.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <returns></returns>
	public virtual bool? UseItem(Player player) => null;

	/// <summary>
	/// Allows you to make things happen when this item's use animation starts.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player"> The player. </param>
	public virtual void UseAnimation(Player player) { }

	/// <summary>
	/// If this item is consumable and this returns true, then this item will be consumed upon usage. Returns true by default.
	/// If false is returned, the OnConsumeItem hook is never called.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <returns></returns>
	public virtual bool ConsumeItem(Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows you to make things happen when this item is consumed.
	/// Called before the item stack is reduced.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void OnConsumeItem(Player player)
	{
	}

	/// <summary>
	/// Allows you to modify the player's animation when this item is being used.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void UseItemFrame(Player player) { }

	/// <summary>
	/// Allows you to modify the player's animation when the player is holding this item.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void HoldItemFrame(Player player) { }

	/// <summary>
	/// Allows you to make this item usable by right-clicking. When this item is used by right-clicking, <see cref="Player.altFunctionUse"/> will be set to 2. Check the value of altFunctionUse in <see cref="UseItem(Player)"/> to apply right-click specific logic. For auto-reusing through right clicking, see also <see cref="ItemID.Sets.ItemsThatAllowRepeatedRightClick"/>.
	/// <para/> Returns false by default.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <returns></returns>
	public virtual bool AltFunctionUse(Player player)
	{
		return false;
	}

	/// <summary>
	/// Allows you to make things happen when this item is in the player's inventory. This should NOT be used for information accessories;
	/// use <seealso cref="UpdateInfoAccessory"/> for those instead.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void UpdateInventory(Player player)
	{
	}

	/// <summary>
	/// Allows you to set information accessory fields with the passed in player argument. This hook should only be used for information
	/// accessory fields such as the Radar, Lifeform Analyzer, and others. Using it for other fields will likely cause weird side-effects.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player"> The player to be affected the information accessory. </param>
	public virtual void UpdateInfoAccessory(Player player) { }

	/// <summary>
	/// Allows you to give effects to this armor or accessory, such as increased damage.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void UpdateEquip(Player player)
	{
	}

	/// <summary>
	/// Allows you to give effects to this accessory. The hideVisual parameter is whether the player has marked the accessory slot to be hidden from being drawn on the player.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="hideVisual">if set to <c>true</c> the accessory is hidden.</param>
	public virtual void UpdateAccessory(Player player, bool hideVisual)
	{
	}

	/// <summary>
	/// Allows you to give effects to this accessory when equipped in a vanity slot. Vanilla uses this for boot effects, wings and merman/werewolf visual flags
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void UpdateVanity(Player player)
	{
	}

	/// <summary>
	/// Allows you to set custom draw flags for this accessory that can be checked in a <see cref="PlayerDrawLayer"/> or other drawcode. Not required if using pre-existing layers (e.g. face, back).
	/// <para/> <paramref name="hideVisual"/> indicates if the accessory is hidden (in a non-vanity accessory slot that is set to hidden). It sounds counterintuitive for this method to be called on hidden accessories, but this can be used for effects where the visuals of an accessory should be forced despite the player hiding the accessory. For example, wings will always show while in the air and the Shield of Cthulhu will always show while its dash is active even while hidden.
	/// </summary>
	public virtual void UpdateVisibleAccessory(Player player, bool hideVisual)
	{
	}

	/// <summary>
	/// Allows tracking custom shader values corresponding to specific items or custom player layers for equipped accessories. <paramref name="dye"/> is the <see cref="Item.dye"/> of the item in the dye slot. <paramref name="hideVisual"/> indicates if this item is in a non-vanity accessory slot that is set to hidden. Most implementations will not assign shaders if the accessory is hidden, but there are rare cases where it is desired to assign the shader regardless of accessory visibility. One example is Hand Of Creation, the player can disable visibility of the accessory to prevent the backpack visuals from showing, but the stool will still be properly dyed by the corresponding dye item when visible.
	/// </summary>
	/// <param name="player"></param>
	/// <param name="dye"></param>
	/// <param name="hideVisual"></param>
	public virtual void UpdateItemDye(Player player, int dye, bool hideVisual)
	{
	}

	/// <summary>
	/// Allows you to create special effects (such as dust) when this item's equipment texture of the given equipment type is displayed on the player. Note that this hook is only ever called through this item's associated equipment texture.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="type">The type.</param>
	public virtual void EquipFrameEffects(Player player, EquipType type)
	{
	}

	/// <summary>
	/// Allows you to give set bonuses to the armor set that this armor is in.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="armorSetBonus">The armor set bonus.</param>
	public virtual void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
	{
	}

	/// <summary>
	/// Returns whether or not the head armor, body armor, and leg armor textures make up a set. This hook is used for the <see cref="PreUpdateVanitySet(Player)"/>, <see cref="UpdateVanitySet(Player)"/>, and <see cref="ArmorSetShadows(Player)"/> hooks.
	/// By default, this will return the <see cref="ArmorSetBonus"/> of any complete armor set that is found using the equipment textures' associated items as parameters, so you will not have to use this hook unless you want vanity effects to be entirely separate from armor sets. Note that this hook is only ever called through this item's associated equipment texture.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="head">The visible head equipment slot (<see cref="Player.head"/>).</param>
	/// <param name="body">The visible body equipment slot (<see cref="Player.body"/>).</param>
	/// <param name="legs">The visible legs equipment slot (<see cref="Player.legs"/>).</param>
	public virtual bool IsVanitySet(int head, int body, int legs)
	{
		int headItemType = 0;
		if (head >= 0)
			headItemType = Item.headType[head];

		Item headItem = ContentSamples.ItemsByType[headItemType];

		int bodyItemType = 0;
		if (body >= 0)
			bodyItemType = Item.bodyType[body];

		Item bodyItem = ContentSamples.ItemsByType[bodyItemType];

		int legsItemType = 0;
		if (legs >= 0)
			legsItemType = Item.legType[legs];

		Item legItem = ContentSamples.ItemsByType[legsItemType];

		ArmorSetBonus armorSetBonus = ArmorSetBonuses.GetCompleteSet(new ArmorSetBonus.QueryContext() { HeadItem = headItemType, BodyItem = bodyItemType, LegItem = legsItemType });
		return armorSetBonus != null;
	}

	/// <summary>
	/// Allows you to create special effects (such as the necro armor's hurt noise) when the player wears this item's vanity set. This hook is called regardless of whether the player is frozen in any way. Note that this hook is only ever called through this item's associated equipment texture.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void PreUpdateVanitySet(Player player)
	{
	}

	/// <summary>
	/// Allows you to create special effects (such as dust) when the player wears this item's vanity set. This hook will only be called if the player is not frozen in any way. Note that this hook is only ever called through this item's associated equipment texture.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void UpdateVanitySet(Player player)
	{
	}

	/// <summary>
	/// Allows you to determine special visual effects this vanity set has on the player without having to code them yourself. Note that this hook is only ever called through this item's associated equipment texture. Use the <c>player.armorEffectDrawX</c> bools to activate the desired effects.
	/// <para/> Called on local, server, and remote clients.
	/// <example><code>player.armorEffectDrawShadow = true;</code></example>
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void ArmorSetShadows(Player player)
	{
	}

	/// <summary>
	/// Allows you to modify the equipment that the player appears to be wearing. This is most commonly used to add legs to robes and for swapping to female variant textures if <paramref name="male"/> is false for head and leg armor. This hook will only be called for head armor, body armor, and leg armor. Note that equipSlot is not the same as the item type of the armor the player will appear to be wearing. Worn equipment has a separate set of IDs. You can find the vanilla equipment IDs by looking at the <see cref="Item.headSlot"/>, <see cref="Item.bodySlot"/>, and <see cref="Item.legSlot"/> fields for items, and modded equipment IDs by looking at EquipLoader.
	/// <para/> If this hook is called on body armor, equipSlot allows you to modify the leg armor the player appears to be wearing. If you modify it, make sure to set robes to true. If this hook is called on leg armor, equipSlot allows you to modify the leg armor the player appears to be wearing, and the robes parameter is useless. The same is true for head armor.
	/// <para/> Note that this hook is only ever called through this item's associated equipment texture.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="male">if set to <c>true</c> [male].</param>
	/// <param name="equipSlot">The equip slot.</param>
	/// <param name="robes">if set to <c>true</c> [robes].</param>
	public virtual void SetMatch(bool male, ref int equipSlot, ref bool robes)
	{
	}

	/// <summary>
	/// Returns whether or not this item does something when it is right-clicked in the inventory. Returns false by default.
	/// <para/> Called on the local client only.
	/// </summary>
	public virtual bool CanRightClick()
	{
		return false;
	}

	/// <summary>
	/// Allows you to make things happen when this item is right-clicked in the inventory. By default this will consume the item by 1 stack, so return false in <see cref="ConsumeItem(Player)"/> if that behavior is undesired.
	/// <para/> This is only called if the item can be right-clicked, meaning <see cref="ItemID.Sets.OpenableBag"/> is true for the item type or either <see cref="ModItem.CanRightClick"/> or <see cref="GlobalItem.CanRightClick"/> return true.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="player">The player.</param>
	public virtual void RightClick(Player player)
	{
	}

	/// <summary>
	/// Allows you to add and modify the loot items that spawn from bag items when opened.
	/// The <see href="https://github.com/tModLoader/tModLoader/wiki/Basic-NPC-Drops-and-Loot-1.4">Basic NPC Drops and Loot 1.4 Guide</see> explains how to use the <see cref="ModNPC.ModifyNPCLoot(NPCLoot)"/> hook to modify NPC loot as well as this hook. A common usage is to use this hook and <see cref="ModNPC.ModifyNPCLoot(NPCLoot)"/> to edit non-expert exclusive drops for bosses.
	/// <br/> This hook only runs once during mod loading, any dynamic behavior must be contained in the rules themselves.
	/// </summary>
	/// <param name="itemLoot">A reference to the item drop database for this item type</param>
	public virtual void ModifyItemLoot(ItemLoot itemLoot)
	{
	}

	/// <summary>
	/// Allows you to decide if this item is allowed to stack with another of its type.
	/// <para/> This is only called when attempting to stack with an item of the same type.
	/// <para/> This is not called for coins in inventory/UI.
	/// <para/> This covers all scenarios, if you just need to change in-world stacking behavior, use <see cref="CanStackInWorld"/>.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="source">The item instance being stacked onto this item</param>
	/// <returns>Whether or not the item is allowed to stack</returns>
	public virtual bool CanStack(Item source)
	{
		return true;
	}

	/// <summary>
	/// Allows you to decide if this item is allowed to stack with another of its type in the world.
	/// <para/> This is only called when attempting to stack with an item of the same type.
	/// <para/> Called on the server and the owning client.
	/// </summary>
	/// <param name="destination">The WorldItem for this item</param>
	/// <param name="source">The WorldItem instance being stacked onto this item</param>
	/// <returns>Whether or not the item is allowed to stack</returns>
	public virtual bool CanStackInWorld(WorldItem destination, WorldItem source)
	{
		return true;
	}

	/// <summary>
	/// Allows you to make things happen when items stack together.
	/// <para/> This hook is called on the item being stacked onto before the items are transferred from <paramref name="source"/>. This will be called both for in-world and in-inventory stacking.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="source">The item instance being stacked onto this item</param>
	/// <param name="numToTransfer">The quantity of <paramref name="source"/> that will be transferred to this item</param>
	public virtual void OnStack(Item source, int numToTransfer)
	{
	}

	/// <summary>
	/// Allows you to make things happen when an item stack is split. This hook is called before the stack values are modified.
	/// <para/> This item is the item clone being stacked onto from <paramref name="source"/> and always has a stack of zero.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="source">The original item that will have it's stack reduced.</param>
	/// <param name="numToTransfer">The quantity of <paramref name="source"/> that will be transferred to this item</param>
	public virtual void SplitStack(Item source, int numToTransfer)
	{
	}

	/// <summary>
	/// Returns if the normal reforge pricing is applied.
	/// If true or false is returned and the price is altered, the price will equal the altered price.
	/// The passed reforge price equals the Item.value. Vanilla pricing will apply 20% discount if applicable and then price the reforge at a third of that value.
	/// <para/> Called on the local client only.
	/// </summary>
	public virtual bool ReforgePrice(ref long reforgePrice, ref bool canApplyDiscount)
	{
		return true;
	}

	/// <summary>
	/// This hook gets called when the player clicks on the reforge button and can afford the reforge.
	/// Returns whether the reforge will take place. If false is returned by this or any GlobalItem, the item will not be reforged, the cost to reforge will not be paid, and PreReforge and PostReforge hooks will not be called.
	/// Reforging preserves modded data on the item.
	/// <para/> Called on the local client only.
	/// </summary>
	public virtual bool CanReforge()
	{
		return true;
	}

	/// <summary>
	/// This hook gets called immediately before an item gets reforged by the Goblin Tinkerer.
	/// <para/> Called on the local client only.
	/// </summary>
	public virtual void PreReforge()
	{
	}

	/// <summary>
	/// This hook gets called immediately after an item gets reforged by the Goblin Tinkerer.
	/// Useful for modifying modded data based on the reforge result.
	/// <para/> Called on the local client only.
	/// </summary>
	public virtual void PostReforge()
	{
	}

	/// <summary>
	/// Allows you to modify the colors in which this armor and surrounding accessories are drawn, in addition to which glow mask and in what color is drawn. Note that this hook is only ever called through this item's associated equipment texture.
	/// <br/><br/> Note that the <paramref name="glowMask"/> parameter will only work with existing glowmask textures (<see cref="GlowMaskID"/> until custom glowmask support is added. You can use <see cref="ModifyEquipTextureDraw"/> and manually add a DrawData for the glowmask instead.
	/// <para/> Called on local and remote clients.
	/// </summary>
	/// <param name="drawPlayer">The draw player.</param>
	/// <param name="shadow">The shadow.</param>
	/// <param name="color">The color.</param>
	/// <param name="glowMask">The glow mask.</param>
	/// <param name="glowMaskColor">Color of the glow mask.</param>
	public virtual void DrawArmorColor(Player drawPlayer, float shadow, ref Color color, ref int glowMask, ref Color glowMaskColor)
	{
	}

	/// <summary>
	/// Allows you to modify which glow mask and in what color is drawn on the player's arms. Note that this is only called for body armor. Also note that this hook is only ever called through this item's associated equipment texture.
	/// <para/> Called on local and remote clients.
	/// </summary>
	/// <param name="drawPlayer">The draw player.</param>
	/// <param name="shadow">The shadow.</param>
	/// <param name="glowMask">The glow mask.</param>
	/// <param name="color">The color.</param>
	public virtual void ArmorArmGlowMask(Player drawPlayer, float shadow, ref int glowMask, ref Color color)
	{
	}

	/// <summary>
	/// Allows you to modify the speeds at which you rise and fall when these wings are equipped.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="ascentWhenFalling">The ascent when falling.</param>
	/// <param name="ascentWhenRising">The ascent when rising.</param>
	/// <param name="maxCanAscendMultiplier">The maximum can ascend multiplier.</param>
	/// <param name="maxAscentMultiplier">The maximum ascent multiplier.</param>
	/// <param name="constantAscend">The constant ascend.</param>
	public virtual void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising,
ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
	{
	}

	/// <summary>
	/// Allows you to modify the speed at which you fall when gliding with these wings are equipped.
	/// <para/> Called on local, server, and remote clients.
	/// <para/> Return false to prevent vanilla gliding behavior.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="gravityMultiplier">The multiplier applied to <see cref="Player.gravity"/>.</param>
	/// <param name="maxSpeedMultiplier">The multiplier applied to <see cref="Player.maxFallSpeed"/>.</param>
	public virtual bool WingGlidingSpeeds(Player player, ref float gravityMultiplier, ref float maxSpeedMultiplier)
	{
		return true;
	}

	/// <summary>
	/// Allows you to modify these wing's horizontal flight speed and acceleration.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="speed">The speed.</param>
	/// <param name="acceleration">The acceleration.</param>
	public virtual void HorizontalWingSpeeds(Player player, ref float speed, ref float acceleration)
	{
	}

	/// <summary>
	/// Allows for Wings to do various things while in use. <paramref name="inUse"/> is whether or not the jump button is currently pressed and there is remaining <see cref="Player.wingTime"/>, meaning the wings are actively flying. If <paramref name="inUse"/> is false but <see cref="Player.controlJump"/> is true, the player is gliding. Called when these wings visually appear on the player. Use to animate wings, create dusts, invoke sounds, and create lights. Note that this hook is only ever called through this item's associated equipment texture. False will keep everything the same. True, you need to handle all animations in your own code.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="inUse">If <c>true</c>, the wings are actively flying.</param>
	/// <returns></returns>
	public virtual bool WingUpdate(Player player, bool inUse)
	{
		return false;
	}

	/// <summary>
	/// Allows you to customize this item's movement when lying in the world. Note that this will not be called if this item is currently being grabbed by a player.
	/// <para/> Called on all clients and the server.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="gravity">The gravity.</param>
	/// <param name="maxFallSpeed">The maximum fall speed.</param>
	public virtual void Update(WorldItem item, ref float gravity, ref float maxFallSpeed)
	{
	}

	/// <summary>
	/// Allows you to make things happen when this item is lying in the world. This will always be called, even when it is being grabbed by a player. This hook should be used for adding light, or for increasing the age of less valuable items.
	/// <para/> Called on all clients and the server.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	public virtual void PostUpdate(WorldItem item)
	{
	}

	/// <summary>
	/// Allows you to modify how close this item must be to the player in order to move towards the player.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="player">The player.</param>
	/// <param name="grabRange">The grab range.</param>
	public virtual void GrabRange(WorldItem item, Player player, ref int grabRange)
	{
	}

	/// <summary>
	/// Allows you to modify the way this item moves towards the player. Return true if you override this hook; returning false will allow the vanilla grab style to take place. Returns false by default.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="player">The player.</param>
	/// <returns></returns>
	public virtual bool GrabStyle(WorldItem item, Player player)
	{
		return false;
	}

	/// <summary>
	/// Allows you to determine whether or not the item can be picked up
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="player">The player.</param>
	public virtual bool CanPickup(WorldItem item, Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows you to make special things happen when the player picks up this item. This is typically used for resource pickups, such as <see cref="ItemID.Heart"/>, <see cref="ItemID.Star"/>, or <see cref="ItemID.NebulaPickup1"/>.
	/// <para/> Return false to stop the item from being added to the player's inventory. The world item will still be despawned.
	/// <para/> Called on the local client only.
	/// <para/> Returns true by default.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="player">The local player.</param>
	/// <returns></returns>
	public virtual bool OnPickup(WorldItem item, Player player)
	{
		return true;
	}

	/// <summary>
	/// Return true to specify that the item can be picked up despite not having enough room in inventory. Useful for something like hearts or experience items. Use in conjunction with OnPickup to actually consume the item and handle it.
	/// <para/> Called on local, server, and remote clients.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <returns></returns>
	public virtual bool ItemSpace(Player player)
	{
		return false;
	}

	/// <summary>
	/// Allows you to determine the color and transparency in which this item is drawn. Return null to use the default color (normally light color). Returns null by default.
	/// <para/> Called on all clients.
	/// </summary>
	/// <param name="lightColor">Color of the light.</param>
	/// <returns></returns>
	public virtual Color? GetAlpha(Color lightColor)
	{
		return null;
	}

	/// <summary>
	/// Allows you to draw things behind this item, or to modify the way this item is drawn in the world. Return false to stop the game from drawing the item (useful if you're manually drawing the item).
	/// <para/> Note that items in the world are drawn centered horizontally sitting at the bottom of the item hitbox, not in the center of the hitbox. To replicate the normal drawing calculations, use the following and then use the <paramref name="spriteBatch"/>:
	/// <para/> Called on all clients.
	/// <code>
	/// Main.GetItemDrawFrame(Item.type, out var itemTexture, out var itemFrame);
	/// Vector2 drawOrigin = itemFrame.Size() / 2f;
	/// Vector2 drawPosition = Item.Bottom - Main.screenPosition - new Vector2(0, drawOrigin.Y);
	/// </code>
	/// <br/><br/> See <c>PreDrawInInventory</c> and <c>PostDrawInInventory</c> for modifying the inventory visuals and <c>ModifyItemDraw</c> for modifying the held item visuals.
	/// <para/> Returns true by default.
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="spriteBatch">The sprite batch.</param>
	/// <param name="lightColor">The lighting color at the item's center.</param>
	/// <param name="alphaColor">The final color used to draw the item, mixing its alpha and lighting.</param>
	/// <param name="rotation">The item rotation. Items rotate slightly as they are thrown.</param>
	/// <param name="scale">The draw scale. Items are usually drawn in the world at a scale of 1f but some effects like pulsing Soul items change this.</param>
	/// <param name="whoAmI">The <see cref="Entity.whoAmI"/>.</param>
	/// <returns></returns>
	public virtual bool PreDrawInWorld(WorldItem item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		return true;
	}

	/// <summary>
	/// Allows you to draw things in front of this item. This method is called even if PreDrawInWorld returns false.
	/// <para/> Note that items in the world are drawn centered horizontally sitting at the bottom of the item hitbox, not in the center of the hitbox. To replicate the normal drawing calculations, use the following and then use the <paramref name="spriteBatch"/>:
	/// <br/><br/> See <c>PreDrawInInventory</c> and <c>PostDrawInInventory</c> for modifying the inventory visuals and <c>ModifyItemDraw</c> for modifying the held item visuals.
	/// <para/> Called on all clients.
	/// <code>
	/// Main.GetItemDrawFrame(Item.type, out var itemTexture, out var itemFrame);
	/// Vector2 drawOrigin = itemFrame.Size() / 2f;
	/// Vector2 drawPosition = Item.Bottom - Main.screenPosition - new Vector2(0, drawOrigin.Y);
	/// </code>
	/// </summary>
	/// <param name="item">The WorldItem instance of this item.</param>
	/// <param name="spriteBatch">The sprite batch.</param>
	/// <param name="lightColor">The lighting color at the item's center.</param>
	/// <param name="alphaColor">The final color used to draw the item, mixing its alpha and lighting.</param>
	/// <param name="rotation">The item rotation. Items rotate slightly as they are thrown.</param>
	/// <param name="scale">The draw scale. Items are usually drawn in the world at a scale of 1f but some effects like pulsing Soul items change this.</param>
	/// <param name="whoAmI">The <see cref="Entity.whoAmI"/>.</param>
	public virtual void PostDrawInWorld(WorldItem item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
	}

	/// <summary>
	/// Allows you to draw things behind this item in the inventory. Return false to stop the game from drawing the item (useful if you're manually drawing the item).
	/// <para/> Note that <paramref name="position"/> is the center of the inventory slot and <paramref name="origin"/> is the center of the texture <paramref name="frame"/> to be drawn, so the provided parameters can be passed into the <paramref name="spriteBatch"/> to draw a texture in the typical manner.
	/// <br/><br/> See <c>PreDrawInWorld</c> and <c>PostDrawInWorld</c> for modifying the in-world visuals and <c>ModifyItemDraw</c> for modifying the held item visuals.
	/// <para/> Called on the local client only.
	/// <para/> Returns true by default.
	/// </summary>
	/// <param name="spriteBatch">The sprite batch.</param>
	/// <param name="position">The screen position of the center of the inventory slot.</param>
	/// <param name="frame">The frame of the item texture to be drawn.</param>
	/// <param name="drawColor">The primary color used to draw the item icon.</param>
	/// <param name="itemColor">The item color usually used for tinting the item with a secondary draw call.</param>
	/// <param name="origin">The draw origin, the center of the frame to be drawn.</param>
	/// <param name="scale">The scale the item has been calculated to draw in to fit in the inventory slot.</param>
	/// <param name="spriteEffects">The sprite effects used for the vanilla item draw, such as <see cref="SpriteEffects.FlipHorizontally"/> on a Weapon Rack.</param>
	/// <returns></returns>
	public virtual bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor,
		Color itemColor, Vector2 origin, float scale, SpriteEffects spriteEffects)
	{
		return true;
	}

	/// <summary>
	/// Allows you to draw things in front of this item in the inventory. This method is called even if PreDrawInInventory returns false.
	/// <para/> Note that <paramref name="position"/> is the center of the inventory slot and <paramref name="origin"/> is the center of the texture <paramref name="frame"/> to be drawn, so the provided parameters can be passed into the <paramref name="spriteBatch"/> to draw a texture in the typical manner.
	/// <br/><br/> See <c>PreDrawInWorld</c> and <c>PostDrawInWorld</c> for modifying the in-world visuals and <c>ModifyItemDraw</c> for modifying the held item visuals.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="spriteBatch">The sprite batch.</param>
	/// <param name="position">The screen position of the center of the inventory slot.</param>
	/// <param name="frame">The frame of the item texture to be drawn.</param>
	/// <param name="drawColor">The primary color used to draw the item icon.</param>
	/// <param name="itemColor">The item color usually used for tinting the item with a secondary draw call.</param>
	/// <param name="origin">The draw origin, the center of the frame to be drawn.</param>
	/// <param name="scale">The scale of the item drawing to to fit in the inventory slot.</param>
	/// <param name="spriteEffects">The sprite effects used for the vanilla item draw, such as <see cref="SpriteEffects.FlipHorizontally"/> on a Weapon Rack.</param>
	public virtual void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor,
		Color itemColor, Vector2 origin, float scale, SpriteEffects spriteEffects)
	{
	}

	/// <summary>
	/// Allows customization of the <see cref="DrawData"/> responsible for drawing the held item. Held items are drawn as part of the player drawing process. Additional <see cref="DrawData"/> can be added to <paramref name="drawInfo"/> for more advanced drawing if needed. (Add DrawData objects to <see cref="PlayerDrawSet.DrawDataCache"/>)
	/// <br/><br/> <paramref name="drawData"/> is the DrawData for the normal drawing. <paramref name="coloredDrawData"/> is an additional drawing if <see cref="Item.color"/> was set, overlaid over the normal drawing to tint it. <paramref name="glowMaskDrawData"/> is a separate glow mask texture, if <see cref="Item.glowMask"/> was set.
	/// <br/><br/> Return false to stop the game from adding the <paramref name="drawData"/> (and <paramref name="coloredDrawData"/> and <paramref name="glowMaskDrawData"/> if they are not null) to the player drawing. This is useful if manually adding <paramref name="drawInfo"/> and an additional custom DrawData to properly order the custom DrawData after the normal DrawData.
	/// <br/><br/> See <c>PreDrawInInventory</c> and <c>PostDrawInInventory</c> for modifying the inventory visuals and <c>PreDrawInWorld</c> and <c>PostDrawInWorld</c> for modifying the in-world visuals.
	/// <br/><br/> Returns true by default.
	/// </summary>
	public virtual bool ModifyItemDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, ref DrawData? coloredDrawData, ref DrawData? glowMaskDrawData)
	{
		return true;
	}

	/// <summary>
	/// Allows you to determine the offset of this item's sprite when used by the player. This is only used for items with a useStyle of 5 that aren't staves. Return null to use the vanilla holdout offset; returns null by default.
	/// <para/> Called on local and remote clients.
	/// </summary>
	/// <returns></returns>
	public virtual Vector2? HoldoutOffset()
	{
		return null;
	}

	/// <summary>
	/// Allows you to determine the point on this item's sprite that the player holds onto when using this item. The origin is from the bottom left corner of the sprite. This is only used for staves with a useStyle of 5. Return null to use the vanilla holdout origin (zero); returns null by default.
	/// <para/> Called on local and remote clients.
	/// </summary>
	/// <returns></returns>
	public virtual Vector2? HoldoutOrigin()
	{
		return null;
	}

	/// <summary>
	/// Allows you to disallow the player from equipping this accessory. Return false to disallow equipping this accessory.
	/// <para/> Do not use this to check for mutually exclusive accessories being equipped, that check is only possible via <see cref="CanAccessoryBeEquippedWith(Item, Item, Player)"/>
	/// <para/> Returns <see langword="true"/> by default.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="slot">The inventory slot that the item is attempting to occupy.</param>
	/// <param name="modded">If the inventory slot index is for modded slots.</param>
	public virtual bool CanEquipAccessory(Player player, int slot, bool modded)
	{
		return true;
	}

	/// <summary>
	/// Allows you to prevent similar accessories from being equipped multiple times. For example, vanilla Wings.
	/// Return false to have the currently equipped item swapped with the incoming item - ie both can't be equipped at same time.
	/// <para/> This method exists because manually checking <see cref="Player.armor"/> in <see cref="CanEquipAccessory(Player, int, bool)"/> will not correctly account for modded accessory slots.
	/// </summary>
	public virtual bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player)
	{
		return true;
	}

	/// <summary>
	/// Allows you to modify what item, and in what quantity, is obtained when any item belonging to the extractinator type corresponding to this item is fed into the Extractinator. Use <see cref="ItemID.Sets.ExtractinatorMode"/> to allow an item to be fed into the Extractinator.
	/// <para/> This method is only called if <c>ItemID.Sets.ExtractinatorMode[Type] = Type;</c> in used in SetStaticDefaults. Other items belonging to the same extractinator group should use <c>ItemID.Sets.ExtractinatorMode[Type] = ModContent.ItemType&lt;IconicItemForThisExtractinatorType&gt;();</c> to indicate that they share the same extractinator output pool and to avoid code duplication.
	/// <para/> By default the parameters will be set to the output of feeding Silt/Slush into the Extractinator.
	/// <para/> Use <paramref name="extractinatorBlockType"/> to provide different behavior for <see cref="TileID.ChlorophyteExtractinator"/> if desired.
	/// <para/> <see href="https://github.com/tModLoader/tModLoader/blob/stable/ExampleMod/Content/Items/Placeable/ExampleBlock.cs">ExampleBlock.cs</see> showcases using this to implement unique drops. The <see href="https://github.com/tModLoader/tModLoader/blob/stable/ExampleMod/Common/GlobalItems/TorchExtractinatorGlobalItem.cs">TorchExtractinatorGlobalItem.cs</see> example showcases even more advanced behavior.
	/// <para/> If the Chlorophyte Extractinator item swapping behavior is desired, that is handled by <see cref="ItemTrader.ChlorophyteExtractinator"/> instead. See the example in <see href="https://github.com/tModLoader/tModLoader/blob/stable/ExampleMod/Content/Items/Placeable/ExampleBar.cs">ExampleBar.cs</see>.
	/// <para/> This method is not instanced.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="extractinatorBlockType">Which Extractinator tile is being used, <see cref="TileID.Extractinator"/> or <see cref="TileID.ChlorophyteExtractinator"/>.</param>
	/// <param name="resultType">Type of the result.</param>
	/// <param name="resultStack">The result stack.</param>
	public virtual void ExtractinatorUse(int extractinatorBlockType, ref int resultType, ref int resultStack)
	{
	}

	/// <summary>
	/// If this item is a fishing pole, allows you to modify the origin and color of its fishing line.
	/// <para/> Called on local and remote clients.
	/// </summary>
	/// <param name="bobber">The bobber projectile</param>
	/// <param name="lineOriginOffset"> The offset of the fishing line's origin from the player's center. </param>
	/// <param name="lineColor"> The fishing line's color, before being overridden by string color accessories. </param>
	public virtual void ModifyFishingLine(Projectile bobber, ref Vector2 lineOriginOffset, ref Color lineColor)
	{
	}

	/// <summary>
	/// Allows you to determine how many of this item a player obtains when the player fishes this item.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="stack">The stack.</param>
	public virtual void CaughtFishStack(ref int stack)
	{
	}

	/// <summary>
	/// Whether or not specific conditions have been satisfied for the Angler to be able to request this item. (For example, Hardmode.) Returns true by default.
	/// <para/> Called in single player or on the server only.
	/// </summary>
	public virtual bool IsAnglerQuestAvailable()
	{
		return true;
	}

	/// <summary>
	/// Allows you to set what the Angler says when he requests for this item. The description parameter is his dialogue, and catchLocation should be set to "\n(Caught at [location])".
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="description">The description.</param>
	/// <param name="catchLocation">The catch location.</param>
	public virtual void AnglerQuestChat(ref string description, ref string catchLocation)
	{
	}

	/// <summary>
	/// Allows you to save custom data for this item.
	/// <br/>
	/// <br/><b>NOTE:</b> The provided tag is always empty by default, and is provided as an argument only for the sake of convenience and optimization.
	/// <br/><b>NOTE:</b> Try to only save data that isn't default values.
	/// </summary>
	/// <param name="tag"> The TagCompound to save data into. Note that this is always empty by default, and is provided as an argument only for the sake of convenience and optimization. </param>
	public virtual void SaveData(TagCompound tag) { }

	/// <summary>
	/// Allows you to load custom data that you have saved for this item.
	/// <br/><b>Try to write defensive loading code that won't crash if something's missing.</b>
	/// </summary>
	/// <param name="tag"> The TagCompound to load data from. </param>
	public virtual void LoadData(TagCompound tag) { }

	//Does not use <see cref="NetReceive"> because of inheritdoc on the equivalent GlobalItem hook
	/// <summary>
	/// Allows you to send custom data for this item between client and server, which will be handled in NetReceive.
	/// <br/>Called whenever an item container syncs its contents (various MessageIDs and sources), or <see cref="MessageID.SyncItem"/> and <see cref="MessageID.SpawnInstancedItem"/> are successfully sent, for example when the item is dropped into the world.
	/// <br/>Can be called on both server and client.
	/// </summary>
	/// <param name="writer">The writer.</param>
	public virtual void NetSend(BinaryWriter writer)
	{
	}

	//Does not use <see cref="NetSend"> because of inheritdoc on the equivalent GlobalItem hook
	/// <summary>
	/// Receives the custom data sent in NetSend.
	/// <br/>Called whenever an item container syncs its contents (various MessageIDs and sources), or <see cref="MessageID.SyncItem"/> and <see cref="MessageID.SpawnInstancedItem"/> are successfully received.
	/// <br/>Can be called on both server and client.
	/// </summary>
	/// <param name="reader">The reader.</param>
	public virtual void NetReceive(BinaryReader reader)
	{
	}

	/// <summary>
	/// Override this method to add <see cref="Recipe"/>s to the game.<br/>
	/// Do note that this will be called for every instance of the overriding ModItem class that is added to the game.<br/>
	/// The <see href="https://github.com/tModLoader/tModLoader/wiki/Basic-Recipes">Basic Recipes Guide</see> teaches how to add new recipes to the game and how to manipulate existing recipes.<br/>
	/// To create a recipe resulting in this item, use <see cref="CreateRecipe(int)"/>.<br/>
	/// To create a recipe using this item as an ingredient, use <see cref="Recipe.Create(int, int)"/> and then pass in <c>this</c> or <c>Type</c> into <see cref="Recipe.AddIngredient(ModItem, int)"/> or <see cref="Recipe.AddIngredient(int, int)"/>
	/// </summary>
	public virtual void AddRecipes()
	{
	}

	/// <summary>
	/// Allows you to make anything happen when the player crafts this item using the given recipe.
	/// </summary>
	/// <param name="recipe">The recipe that was used to craft this item.</param>
	[Obsolete("Use OnCreate and check if context is RecipeItemCreationContext", true)]
	public virtual void OnCraft(Recipe recipe)
	{
	}

	/// <summary>
	/// Allows you to do things before this item's tooltip is drawn.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="lines">The tooltip lines for this item</param>
	/// <param name="x">The top X position for this tooltip. It is where the first line starts drawing</param>
	/// <param name="y">The top Y position for this tooltip. It is where the first line starts drawing</param>
	/// <returns>Whether or not to draw this tooltip</returns>
	public virtual bool PreDrawTooltip(ReadOnlyCollection<TooltipLine> lines, ref int x, ref int y)
	{
		return true;
	}

	/// <summary>
	/// Allows you to do things after this item's tooltip is drawn. The lines contain draw information as this is ran after drawing the tooltip.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="lines">The tooltip lines for this item</param>
	public virtual void PostDrawTooltip(ReadOnlyCollection<DrawableTooltipLine> lines)
	{
	}

	/// <summary>
	/// Allows you to do things before a tooltip line of this item is drawn. The line contains draw info.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="line">The line that would be drawn</param>
	/// <param name="yOffset">The Y offset added for next tooltip lines</param>
	/// <returns>Whether or not to draw this tooltip line</returns>
	public virtual bool PreDrawTooltipLine(DrawableTooltipLine line, ref int yOffset)
	{
		return true;
	}

	/// <summary>
	/// Allows you to do things after a tooltip line of this item is drawn. The line contains draw info.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="line">The line that was drawn</param>
	public virtual void PostDrawTooltipLine(DrawableTooltipLine line)
	{
	}

	/// <summary>
	/// Allows you to modify all the tooltips that display for this item. See here for information about TooltipLine. To hide tooltips, please use <see cref="TooltipLine.Hide"/> and defensive coding.
	/// <para/> Called on a clone of the item, not the original. Modifying instanced fields will have no effect.
	/// <para/> Called on the local client only.
	/// </summary>
	/// <param name="tooltips">The tooltips.</param>
	public virtual void ModifyTooltips(List<TooltipLine> tooltips)
	{
	}

	/// <summary>
	/// Creates a recipe resulting this ModItem. The <paramref name="amount"/> dictates the resulting stack. This method only creates the recipe, it does not register it into the game. Call this at the very beginning when creating a new recipe.
	/// </summary>
	/// <param name="amount">The stack -> how many result items given when the recipe is crafted. (eg. 1 wood -> 4 wood platform)</param>
	/// <returns></returns>
	public Recipe CreateRecipe(int amount = 1) => Recipe.Create(Type, amount);

	/// <summary>
	/// Allows customization of the <see cref="DrawData"/> responsible for drawing the <see cref="EquipTexture"/> assigned to this item. Additional <see cref="DrawData"/> can be added to <paramref name="drawInfo"/> for more advanced drawing if needed.
	/// <br/><br/> <paramref name="methodName"/> is the name of the method being hooked into. Some <see cref="EquipType"/> are drawn multiple times depending on layering, this provides that context if relevant.
	/// <br/><br/> Note that this hook is only ever called through this item's associated equipment texture (<see cref="EquipTexture.ModifyDraw"/>). This means that the Item instance is not the actual equipped item instance. If the visuals depend on item data, you'll need to store that item instance in a ModPlayer and use the data from it rather than this item. See <see href="https://github.com/tModLoader/tModLoader/blob/stable/ExampleMod/Content/Items/Accessories/WaspNest.cs#L77">WaspNestPlayer.strongBeesItem</see> for an example of this.
	/// <br/><br/> Return false to stop the game from adding the <paramref name="drawData"/> to the player drawing. Returns true by default.
	/// </summary>
	public virtual bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
	{
		return true;
	}

	/// <summary>
	/// Allows modifying registered armor sets (<see cref="ArmorSetBonuses.All"/>). This is called after all armor sets have been registered, ensuring that modifications occur after all mods have finished registering armor sets.
	/// <para/> Registering new armor sets should be done earlier in <c>SetStaticDefaults</c>.
	/// </summary>
	public virtual void ModifyArmorSets()
	{
	}

	/// <summary>
	/// Allows customizing the tile type, tile style, and random style offset that this item will place. Used for advanced scenarios where the usual placement logic is insufficient.
	/// <para/> This is called before the tile is placed and also for the tile placement preview, code in this hook should not have effects on the tiles in the world.
	/// <para/> <see cref="ModTile.OverridePlacementTile(int, int, Item, ref int, ref int, ref int?, ref bool?)"/> also exists and is recommended for affecting manual tile placement (<see cref="WorldGen.PlaceTile(int, int, int, bool, bool, int, int)"/>) instead of just placing tiles with an item.
	/// <para/> <paramref name="previewPlaceStyle"/> and <paramref name="forcedRandom"/> only apply to tiles with TileObjectData, and <paramref name="overrideCanPlace"/> only applies to tiles without TileObjectData.
	/// </summary>
	/// <param name="i">The x position in tile coordinates.</param>
	/// <param name="j">The y position in tile coordinates.</param>
	/// <param name="tileToCreate">The tile type that will be placed</param>
	/// <param name="previewPlaceStyle">The style of the tile to be placed</param>
	/// <param name="forcedRandom">The random placement offset to use, if assigned</param>
	/// <param name="overrideCanPlace">Indicates if the tile can be placed</param>
	public virtual void OverridePlacementTile(int i, int j, ref int tileToCreate, ref int previewPlaceStyle, ref int? forcedRandom, ref bool? overrideCanPlace)
	{
	}

	/// <summary>
	/// If set with <c>[AutoloadEquip(EquipType.Voice)]</c>, then the sound the player makes when taking damage can be overridden.
	/// <br/> Return <see langword="false"/> to prevent other hurt sounds from playing.
	/// <br/><br/> For a more generic hook, use <seealso cref="ModPlayer.PlayerHurtSound"/>.
	/// <para> This method is not instanced.</para>
	/// </summary>
	/// <param name="entity"> The entity that created the sound. It could be a <see cref="Player"/> or an <see cref="NPC"/>.
	/// <br/> If one type is specifically needed, use pattern matching to check if the entity is that type.
	///	<para> Players with the accessory equipped and Slimes that carry this item will use this hook to play the sound.</para>
	/// </param>
	/// <param name="soundPosition"> The position that the sound should be played at.
	/// <br/> Use this position to play the sound "globally" for the client so it doesn't pan while the player is moving.</param>
	/// <returns>Returns <see langword="true"/> by default.</returns>
	public virtual bool VoiceItemHurtSoundOverride(Entity entity, Vector2 soundPosition)
	{
		return true;
	}

	/// <summary>
	/// If set with <c>[AutoloadEquip(EquipType.Voice)]</c>, then the sound the player makes when dying can be overridden.
	/// <br/> Return <see langword="false"/> to prevent other hurt sounds from playing.
	/// <br/><br/> For a more generic hook, use <seealso cref="ModPlayer.PlayerDeathSound"/>.
	/// <para> This method is not instanced.</para>
	/// </summary>
	/// <param name="entity"> The entity that created the sound. It could be a <see cref="Player"/> or an <see cref="NPC"/>.
	/// <br/> If one type is specifically needed, use pattern matching to check if the entity is that type.
	///	<para> Players with the accessory equipped and Slimes that carry this item will use this hook to play the sound.</para>
	/// </param>
	/// <returns><see langword="true"/> by default.</returns>
	public virtual bool VoiceItemDeathSoundOverride(Entity entity)
	{
		return true;
	}
}
