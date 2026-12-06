using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

public class ModTileTest : ModTile
{
	void Method() {
#if COMPILE_ERROR
		ItemDrop/* tModPorter Note: Removed. Tiles and walls will drop the item which places them automatically. Use RegisterItemDrop to alter the automatic drop if necessary. */ = 1;
		ItemDrop/* tModPorter Note: Removed. Tiles and walls will drop the item which places them automatically. Use RegisterItemDrop to alter the automatic drop if necessary. */ = 12;
#endif
		DustType = 0;
#if COMPILE_ERROR
		// not-yet-implemented
		HitSound/* tModPorter Suggestion: Use a SoundStyle here */ = 0;
		// instead-expect
		HitSound = 1;
		soundStyle/* tModPorter Note: Removed. Integrate into HitSound */ = 0;
#endif

#if COMPILE_ERROR
		ItemDrop/* tModPorter Note: Removed. Tiles and walls will drop the item which places them automatically. Use RegisterItemDrop to alter the automatic drop if necessary. */ = 0;
		ItemDrop/* tModPorter Note: Removed. Tiles and walls will drop the item which places them automatically. Use RegisterItemDrop to alter the automatic drop if necessary. */ = 0;
		ItemDrop/* tModPorter Note: Removed. Tiles and walls will drop the item which places them automatically. Use RegisterItemDrop to alter the automatic drop if necessary. */ = 2;
		ItemDrop/* tModPorter Note: Removed. Tiles and walls will drop the item which places them automatically. Use RegisterItemDrop to alter the automatic drop if necessary. */ = 3;
#endif
		MinPick = 0;
		MineResist = 0;
		AnimationFrameHeight = 0;
		AdjTiles = new int[0];

#if COMPILE_ERROR
		OpenDoorID/* tModPorter Note: Removed. Use TileID.Sets.OpenDoorID instead */ = 0;
		CloseDoorID/* tModPorter Note: Removed. Use TileID.Sets.CloseDoorID instead */ = 0;
		sapling/* tModPorter Note: Removed. Use TileID.Sets.TreeSapling and TileID.Sets.CommonSapling instead */ = true;
		torch/* tModPorter Note: Removed. Use TileID.Sets.Torch instead */ = true;
		bed/* tModPorter Note: Removed. Use TileID.Sets.CanBeSleptIn instead */ = true;
		dresser/* tModPorter Note: Removed. Override DefaultContainerName and use TileID.Sets.BasicDresser instead */ = "";
		chest/* tModPorter Note: Removed. Override DefaultContainerName and use TileID.Sets.BasicChest instead */ = "";
		disableSmartInteract/* tModPorter Note: Removed. Use TileID.Sets.DisableSmartInteract instead */ = true;
		disableSmartCursor/* tModPorter Note: Removed. Use TileID.Sets.DisableSmartCursor instead */ = true;

		SetModTree(new ExampleTree())/* tModPorter Note: Removed. Assign GrowsOnTileId to this tile type in ModTree.SetStaticDefaults instead */;
		SetModCactus(new ExampleCactus())/* tModPorter Note: Removed. Assign GrowsOnTileId to this tile type in ModCactus.SetStaticDefaults instead */;
		SetModPalmTree(new ExamplePalmTree())/* tModPorter Note: Removed. Assign GrowsOnTileId to this tile type in ModPalmTree.SetStaticDefaults instead */;

		ContainerName/* tModPorter Note: Removed. Override DefaultContainerName instead */.SetDefault("Some Container");
		string containerName = TileLoader.DefaultContainerName(13)/* tModPorter Note: new method takes in FrameX and FrameY */;
#endif

		LocalizedText name = CreateMapEntryName();
		// name.SetDefault("Test");
		AddMapEntry(new Color(200, 200, 200), name);
	}

	public override void SetStaticDefaults() {
#if COMPILE_ERROR
		TileID.Sets.TouchDamageSands/* tModPorter Suggestion: Suffocate */[Type] = 15;
		TileID.Sets.TouchDamageOther/* tModPorter Suggestion: TouchDamageImmediate and possibly TouchDamageBleeding */[Type] = 99;
		TileID.Sets.TouchDamageVines/* tModPorter Suggestion: TouchDamageImmediate and TouchDamageDestroyTile */[Type] = 10;
#endif

		TileID.Sets.Wiring.IsAMechanism[Type] = true;
		TileID.Sets.Wiring.IsATrigger[Type] = true;
		TileID.Sets.TruncatesWalls[Type] = true;

		AddToArray(ref TileID.Sets.CountsAsPylon); // Shouldn't change
		TileID.Sets.RoomNeeds.CountsAsTable[Type] = true;
	}

#if COMPILE_ERROR
	public override int SaplingGrowthType(ref int style)/* tModPorter Note: Removed. Use ModTree.SaplingGrowthType */ { return -1; }
#endif

	public override bool IsTileDangerous(int i, int j, Player player) {
		return false;
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) { return true; /* comment */ }

	public override bool RightClick(int i, int j) { return false; /* comment */ }

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData) {
		// not-yet-implemented
		drawData.tileLight *= 0.5f;
		// instead-expect
#if COMPILE_ERROR
		drawColor *= 0.5f;
#endif

		// Textbook usage of nextSpecialDrawIndex, reduced to one method in 1.4
		// not-yet-implemented
		Main.instance.TilesRenderer.AddSpecialLegacyPoint(i, j);
		// instead-expect
#if COMPILE_ERROR
		Main.specX[nextSpecialDrawIndex] = i;
		Main.specY[nextSpecialDrawIndex] = j;
		nextSpecialDrawIndex++;
#endif
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY) { /* comment */ }

#if COMPILE_ERROR
	public override bool Drop(int i, int j)/* tModPorter Note: Removed. Use CanDrop to decide if an item should drop. Use GetItemDrops to decide which item drops. Item drops based on placeStyle are handled automatically now, so this method might be able to be removed altogether. */ { /* Empty */ }
#endif

	public override void RandomUpdate(int i, int j, bool underground) { /* Empty */ }

	public override bool HasWalkDust(int frameX, int frameY) {
		return base.HasWalkDust(frameX, frameY);
	}

	public override void WalkDust(int frameX, int frameY, ref int dustType, ref bool makeDust, ref Color color) {
		base.WalkDust(frameX, frameY, ref dustType, ref makeDust, ref color);
		dustType = DustID.Sand;
	}

	void WalkDustCalls() {
		int dustType = DustID.Sand;
		bool makeDust = true;
		Color color = Color.White;

#if COMPILE_ERROR
		TileLoader.HasWalkDust(Type)/* tModPorter Note: Supply frameX and frameY from the relevant tile */;
		TileLoader.WalkDust(Type, ref dustType, ref makeDust, ref color)/* tModPorter Note: Supply frameX and frameY from the relevant tile */;
#endif
	}
	
	public override void DropCritterChance(int i, int j, ref int wormChance, ref int grassHopperChance, ref int jungleGrubChance, ref int luckyCloverChance, ref int lavaCritterChance) {
		wormChance = 10;
		grassHopperChance = 20;
		jungleGrubChance = 30;
	}
}

public static class TileHelpers
{
	static void SetSomeModTileProperties(this ModTile modTile)
	{
		modTile.MinPick = 0;
		modTile.MineResist = 0;
		modTile.AnimationFrameHeight = 0;

		TileID.Sets.Wiring.IsAMechanism[modTile.Type] = true;
		TileID.Sets.Wiring.IsATrigger[modTile.Type] = true;

		modTile.AddToArray(ref TileID.Sets.CountsAsPylon); // Shouldn't change
		TileID.Sets.RoomNeeds.CountsAsTable[modTile.Type] = true;
	}
}