using Terraria;
using Terraria.ID;

public class ItemSetDefaultsTest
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
		item.SetDefaults();
	}

	void DefaultToHelpers(Item item, int width, int height)
	{
		item.DefaultToAccessory(width, height);
		item.DefaultToInfoAccessory(newheight: height);
		item.DefaultToGuitar(width);
		item.DefaultToGuitar(newwidth: width);
		item.DefaultToGolfClub(width, height);
		item.DefaultToLawnMower(newheight: height, newwidth: width);
		item.DefaultToAccessory();
	}

	void DefaultToArmor(Item item, int width, int height, int helmetArtID, int bodySlotID, int legSlotID)
	{
		item.DefaultToHeadgear(width, height, helmetArtID);
		item.DefaultToHeadgear(helmetArtID: helmetArtID, newwidth: width, newheight: height);
		item.DefaultToBody(width, height, bodySlotID: bodySlotID);
		item.DefaultToLegs(width, height, legSlotID);
		item.DefaultToBody(bodySlotID);
	}

	void DefaultToFood(Item item, int width, int height, int buff, int buffDuration, bool useGulpSound, int animationTime)
	{
		item.DefaultToFood(width, height, buff, buffDuration);
		item.DefaultToFood(width, height, buff, buffDuration, useGulpSound, animationTime);
		item.DefaultToFood(foodbuff: buff, newwidth: width, foodbuffduration: buffDuration, newheight: height);
		item.DefaultToFood(buff, buffDuration, useGulpSound, animationTime);
	}

	void DefaultToHealingPotion(Item item, int width, int height, int healingAmount, int animationTime)
	{
		item.DefaultToHealingPotion(width, height, healingAmount);
		item.DefaultToHealingPotion(width, height, healingAmount, animationTime);
		item.DefaultToHealingPotion(healingAmount, animationTime);
	}

	void InvalidArguments(Item item, int width, int height, int buff, int buffDuration)
	{
		item.DefaultToFood(buff, buffDuration, useGulpSound: unresolved);
		item.DefaultToGuitar(width++, height);
	}
}