using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ModLoader;

namespace ExampleMod.Content.Items.Accessories
{
	// The AutoloadEquip attribute with the equip type set to voice automatically attaches a voice slot to this item.
	// Unlike other equip types, the voice type does not load any textures.
	[AutoloadEquip(EquipType.Voice)]
	public class ExampleVoiceAccessory : ModItem
	{
		// Here we define which sounds we want to use.
		public SoundStyle ExampleVoiceAccessoryHurtSound = new($"{nameof(ExampleMod)}/Assets/Sounds/Items/BananaImpact") { PitchVariance = 0.1f };
		public SoundStyle ExampleVoiceAccessoryRareHurtSound = new($"{nameof(ExampleMod)}/Assets/Sounds/Items/BananaImpact") { Pitch = 1f };
		public SoundStyle ExampleVoiceAccessoryDeathSound = SoundID.StatueMimicLaugh;

		public override void SetStaticDefaults() {
			// This marks this item as voice change item which causes naturally spawned slimes that carry this item to have triple HP.
			ItemID.Sets.IsAVoiceChangeItem[Type] = true;
			// This lets this item be randomly generated in chest loot and lets slimes in Skyblock spawn carrying with this item.
			ItemID.Sets.VoiceChangeItemForChestLootAndSlimes.Add(Type);
		}

		public override void SetDefaults() {
			// DefaultToVoiceOverrideAccessory sets a number of things for us such as the use style, use time, vanity, and accessory.
			// Don't forget the [AutoloadEquip(EquipType.Voice)] attribute to assign the voiceSlot.
			Item.DefaultToVoiceOverrideAccessory();
			/*
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.UseSound = null;
			Item.useTurn = false;
			Item.useAnimation = 17;
			Item.useTime = 17;
			Item.accessory = true;
			Item.vanity = true;
			*/
			Item.SetShopValues(ItemRarityColor.Blue1, Item.sellPrice(0, 1));
		}

		// Here is where we can define our hurt sound. This optional. If you only want a death sound, don't override this hook.
		// Note: This hook will only run if Item.voiceSlot has been assigned with the [AutoloadEquip(EquipType.Voice)] attribute and the item is in a social accessory slot.
		// For a more generic player hurt hook, use ModPlayer.PlayerHurtSound().
		public override bool VoiceItemHurtSoundOverride(Entity entity, Vector2 soundPosition) {
			// Rarely play a different sound like the Chicken Charm.
			if (Main.rand.NextBool(5)) {
				SoundEngine.PlaySound(ExampleVoiceAccessoryRareHurtSound, soundPosition);
			}
			else {
				SoundEngine.PlaySound(ExampleVoiceAccessoryHurtSound, soundPosition);
			}

			// This hook runs on both players who are wearing this accessory and for slimes that are carrying this item.
			// If the Player or NPC is needed, use pattern matching to check the type.
			/*
			if (entity is Player player) {
				// Do something here for players.
			}
			if (entity is NPC npc) {
				// Do something here for NPCs.
			}
			*/

			return false; // Return false to prevent vanilla from playing other sounds.
		}

		// Here is where we can define our death sound. This optional. If you only want a hurt sound, don't override this hook.
		// Note: The hurt sound will still play in addition to the death sound.
		// Note: This hook will only run if Item.voiceSlot has been assigned with the [AutoloadEquip(EquipType.Voice)] attribute and the item is in a social accessory slot.
		// For a more generic player death hook, use ModPlayer.PlayerDeathSound().
		public override bool VoiceItemDeathSoundOverride(Entity entity) {
			SoundEngine.PlaySound(ExampleVoiceAccessoryDeathSound, entity.position);
			return false;
		}
	}
}
