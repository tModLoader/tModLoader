using Terraria;
using Terraria.ID;

public class ItemSetDefaultsTest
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
		item.TurnToAir();
	}

	void DefaultToHelpers(Item item, int width, int height)
	{
		item.DefaultToAccessory();
		item.DefaultToInfoAccessory();
		item.DefaultToGuitar();
		item.DefaultToGuitar();
		item.DefaultToGolfClub();
		item.DefaultToLawnMower();
		item.DefaultToAccessory();
	}

	void DefaultToArmor(Item item, int width, int height, int helmetArtID, int bodySlotID, int legSlotID)
	{
		item.DefaultToHeadgear(helmetArtID);
		item.DefaultToHeadgear(helmetArtID: helmetArtID);
		item.DefaultToBody(bodySlotID: bodySlotID);
		item.DefaultToLegs(legSlotID);
		item.DefaultToBody(bodySlotID);
	}

	void DefaultToFood(Item item, int width, int height, int buff, int buffDuration, bool useGulpSound, int animationTime)
	{
		item.DefaultToFood(buff, buffDuration);
		item.DefaultToFood(buff, buffDuration, useGulpSound, animationTime);
		item.DefaultToFood(foodbuff: buff, foodbuffduration: buffDuration);
		item.DefaultToFood(buff, buffDuration, useGulpSound, animationTime);
	}

	void DefaultToHealingPotion(Item item, int width, int height, int healingAmount, int animationTime)
	{
		item.DefaultToHealingPotion(healingAmount);
		item.DefaultToHealingPotion(healingAmount, animationTime);
		item.DefaultToHealingPotion(healingAmount, animationTime);
	}

	void InvalidArguments(Item item, int width, int height, int buff, int buffDuration)
	{
#if COMPILE_ERROR
		item.DefaultToFood(buff, buffDuration, useGulpSound: unresolved);
		item.DefaultToGuitar(width++, height)/* tModPorter Suggestion: Remove newwidth and newheight. */;
#endif
	}
}
