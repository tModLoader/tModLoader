using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ObjectData;
using Microsoft.Xna.Framework;

public class SimpleRenamedVanillaMembersTest
{
	void Method() {
		var dresserX = Main.dresserX;
		var dresserY = Main.dresserY;
		var activePlayerCount = Main.ActivePlayerCount;
		var globalTime = Main.GlobalTime;
		var itemLockoutTime = Main.itemLockoutTime;
		var maxInventory = Main.maxInventory;
		var quickBG = Main.quickBG;
		var smartCursorEnabled = Main.SmartCursorEnabled; // get only property in 1.4
		var tileValue = Main.tileValue;
		var worldRate = Main.worldRate;
		var lightMode = Lighting.lightMode;
		var technicallyABoss = NPCID.Sets.TechnicallyABoss;
		var shouldBeCountedAsBoss = NPCID.Sets.ShouldBeCountedAsBoss;
		var homing = ProjectileID.Sets.Homing;
		var rasterizer = Main.instance.Rasterizer;

		var waterCandles = Main.waterCandles;
		var peaceCandles = Main.peaceCandles;
		var partyMonoliths = Main.partyMonoliths;
		var evilTiles = Main.evilTiles;
		var holyTiles = Main.holyTiles;
		var meteorTile = Main.meteorTile;
		var jungleTiles = Main.jungleTiles;
		var snowTiles = Main.snowTiles;
		var bloodTiles = Main.bloodTiles;
		var sandTiles = Main.sandTiles;
		var shroomTiles = Main.shroomTiles;
		var dungeonTiles = Main.dungeonTiles; // private set in 1.4

		var monolithType = Main.monolithType; // private set in 1.4
		var clock = Main.clock;
		var campfire = Main.campfire;
		var starInBottle = Main.starInBottle;
		var heartLantern = Main.heartLantern;
		var sunflower = Main.sunflower;

		var expertDebuffTime = Main.expertDebuffTime;
		var expertNPCDamage = Main.expertNPCDamage;
		var expertLife = Main.expertLife;
		var expertDamage = Main.expertDamage;
		var expertKnockBack = Main.expertKnockBack;
		var knockBackMultiplier = Main.knockBackMultiplier;
		var damageMultiplier = Main.damageMultiplier;

		bool isJourney = Main.GameModeInfo.IsJourneyMode;
		_ = Main.recBigList;
		_ = Main.recFastScroll;
		_ = Main.hasFocus;

		PopupText popupText = Main.popupText[0];

		int logicCheckScreenHeight = Main.LogicCheckScreenHeight;
		int logicCheckScreenWidth = Main.LogicCheckScreenWidth;

		Main.musicBox2 = 87;

		Main.instance.DrawWindowsIMEPanel(new Vector2(98f, (float)(Main.screenHeight - 36)), 0f);

		int copperTierOreInt = WorldGen.CopperTierOre;
		ushort copperTierOre = WorldGen.CopperTierOre;
		ushort ironTierOre = WorldGen.IronTierOre;
		ushort silverTierOre = WorldGen.SilverTierOre;
		ushort goldTierOre = WorldGen.GoldTierOre;
		int oreTier1 = WorldGen.oreTier1;
		int oreTier2 = WorldGen.oreTier2;
		int oreTier3 = WorldGen.oreTier3;
		WorldGen.CheckTight(1, 2);

		float inverseLerp = Utils.InverseLerp(0f, 1f, 0.1f, false);
		Lighting.BlackOut();
		NetMessage.BroadcastChatMessage(null, Color.White, -1);

		if (Main.fastForwardTime) { }

		int dustFire = DustID.Fire;
		int readSign = MessageID.ReadSign;
		int killCount = MessageID.NPCKillCountDeathTally;
		_ = MusicID.TheTowers;
		_ = ProjectileID.Web;

		int water = Tile.Liquid_Water;
		int honey = Tile.Liquid_Honey;
		int lava = Tile.Liquid_Lava;

		// Yes. The variables are named with opposing sides in 1.3, the underlying values are the same
		int type_Solid = Tile.Type_Solid;
		int type_Halfbrick = Tile.Type_Halfbrick;
		int type_SlopeDownRight = Tile.Type_SlopeDownRight;
		int type_SlopeDownLeft = Tile.Type_SlopeDownLeft;
		int type_SlopeUpRight = Tile.Type_SlopeUpRight;
		int type_SlopeUpLeft = Tile.Type_SlopeUpLeft;

		var tileObjectData = new TileObjectData();
		var hookCheck = tileObjectData.HookCheck;

		var player = new Player();
		var hideVisual = player.hideVisual;
		var showItemIcon = player.showItemIcon;
		var hideshowItemIcon2 = player.showItemIcon2;
		var showItemIconText = player.showItemIconText;
		var zoneHoly = player.ZoneHoly;
		var doubleJumpBlizzard = player.doubleJumpBlizzard;
		var doubleJumpCloud = player.doubleJumpCloud;
		var doubleJumpFart = player.doubleJumpFart;
		var doubleJumpSail = player.doubleJumpSail;
		var doubleJumpSandstorm = player.doubleJumpSandstorm;
		var doubleJumpUnicorn = player.doubleJumpUnicorn;
		var hasBanner = player.hasBanner;
		var bannerBuff = player.NPCBannerBuff;
		var extraAccessorySlots = player.extraAccessorySlots;
		var thrownCost33 = player.thrownCost33;
		var thrownCost50 = player.thrownCost50;
		var thrownVelocity = player.thrownVelocity;
		var discount = player.discount;
		player.IsAValidEquipmentSlotForIteration(0);
		player.VanillaUpdateEquip(null);
		player.CanBuyItem(100000);
		player.oldAdjTile[0] = false;
		int nonTorch = player.nonTorch;
		player.oldAdjWater = false;
		TileID.Sets.CountsAsWaterSource[0] = true;
		TileID.Sets.CountsAsHoneySource[0] = true;
		TileID.Sets.CountsAsLavaSource[0] = true;
		TileID.Sets.CountsAsShimmerSource[0] = true;

		Main.DrawPlayer(player, Vector2.Zero, 0f, Vector2.Zero, 1f);

		Player.RandomTeleportationAttemptSettings settings = new Player.RandomTeleportationAttemptSettings {
			avoidLava = true,
		};
		bool canSpawn = false;
		_ = player.CheckForGoodTeleportationSpot(ref canSpawn, 100, 200, 300, 400, settings);

		var item = new Item();
		var owner = item.owner;
		var vanity = item.canBePlacedInVanityRegardlessOfConditions;
		item.DefaultToPlacableWall(0);

		var item2 = new Item();
		var isTheSameAs = item.IsTheSameAs(item2);
		var isTheSameAsExpression = (1 > 2 ? item : item2).IsTheSameAs((1 > 2 ? item2 : item));
		var isTheSameAsNegated = !item.IsTheSameAs(item2);
		var isTheSameAsNegatedVariant = item.IsTheSameAs(item2) == false;
		var isNotTheSameAs = item.IsNotTheSameAs(item2);

		NPC npc = new NPC();
		npc.damage = (int)(80f * Main.damageMultiplier); // int cast matches return type
		npc.netSkip = -1;

		Utils.PerLinePoint cut = DelegateMethods.CutTiles;

		_ = NPC.killCount[10];
		int Banner = Item.NPCtoBanner(NPCID.Zombie);
		_ = Item.BannerToItem(Banner);
		_ = Item.BannerToNPC(Banner);

		Utils.PlotTileArea(10, 20, DelegateMethods.SpreadLightOpen_StopForSolids);

		Projectile projectile = Main.projectile[0];
		Vector2 armPosition = Main.GetPlayerArmPosition(projectile, player);
		_ = projectile.identity;
		_ = projectile.projUUID;
		_ = Projectile.GetByUUID(projectile.owner, projectile.whoAmI);

		var tradeOption = new ItemTrader.TradeOption();
		_ = tradeOption.GivingITemType;

		_ = ContentSamples.CreativeHelper.ItemGroup.PlacableObjects;

		Item ammo = player.ChooseAmmo(player.HeldItem);
	}

	void ItemDimensions(Item item, int width, int height) {
		item.width = width;
		item.height = height;
		item.Size = new Vector2(width, height);
		_ = item.width;
		_ = item.height;
		_ = item.Size;
	}

	void HostChecks(int playerIndex) {
		_ = NetMessage.DoesPlayerSlotCountAsAHost(playerIndex);
		_ = Terraria.NetMessage.DoesPlayerSlotCountAsAHost(plr: playerIndex);
	}
}
