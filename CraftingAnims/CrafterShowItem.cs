using System.Collections;
using UnityEngine;

namespace CraftingAnims;

public class CrafterShowItem : MonoBehaviour
{
	private CrafterController crafterController;

	public void Awake()
	{
		crafterController = GetComponent<CrafterController>();
	}

	public void ItemShow(string item, float waitTime)
	{
		StartCoroutine(_ItemShow(item, waitTime));
	}

	private IEnumerator _ItemShow(string item, float waitTime)
	{
		yield return new WaitForSeconds(waitTime);
		if (item == "none")
		{
			crafterController.hatchet.SetActive(value: false);
			crafterController.hammer.SetActive(value: false);
			crafterController.fishingpole.SetActive(value: false);
			crafterController.shovel.SetActive(value: false);
			crafterController.box.SetActive(value: false);
			crafterController.food.SetActive(value: false);
			crafterController.drink.SetActive(value: false);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else if (item == "axe")
		{
			crafterController.hatchet.SetActive(value: true);
			crafterController.hammer.SetActive(value: false);
			crafterController.fishingpole.SetActive(value: false);
			crafterController.shovel.SetActive(value: false);
			crafterController.box.SetActive(value: false);
			crafterController.food.SetActive(value: false);
			crafterController.drink.SetActive(value: false);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else if (item == "hammer")
		{
			crafterController.hatchet.SetActive(value: false);
			crafterController.hammer.SetActive(value: true);
			crafterController.fishingpole.SetActive(value: false);
			crafterController.shovel.SetActive(value: false);
			crafterController.box.SetActive(value: false);
			crafterController.food.SetActive(value: false);
			crafterController.drink.SetActive(value: false);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else if (item == "fishingpole")
		{
			crafterController.hatchet.SetActive(value: false);
			crafterController.hammer.SetActive(value: false);
			crafterController.fishingpole.SetActive(value: true);
			crafterController.shovel.SetActive(value: false);
			crafterController.box.SetActive(value: false);
			crafterController.food.SetActive(value: false);
			crafterController.drink.SetActive(value: false);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else if (item == "shovel")
		{
			crafterController.hatchet.SetActive(value: false);
			crafterController.hammer.SetActive(value: false);
			crafterController.fishingpole.SetActive(value: false);
			crafterController.shovel.SetActive(value: true);
			crafterController.box.SetActive(value: false);
			crafterController.food.SetActive(value: false);
			crafterController.drink.SetActive(value: false);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else if (item == "box")
		{
			crafterController.hatchet.SetActive(value: false);
			crafterController.hammer.SetActive(value: false);
			crafterController.fishingpole.SetActive(value: false);
			crafterController.shovel.SetActive(value: false);
			crafterController.box.SetActive(value: true);
			crafterController.food.SetActive(value: false);
			crafterController.drink.SetActive(value: false);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else if (item == "food")
		{
			crafterController.hatchet.SetActive(value: false);
			crafterController.hammer.SetActive(value: false);
			crafterController.fishingpole.SetActive(value: false);
			crafterController.shovel.SetActive(value: false);
			crafterController.box.SetActive(value: false);
			crafterController.food.SetActive(value: true);
			crafterController.drink.SetActive(value: false);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else if (item == "drink")
		{
			crafterController.hatchet.SetActive(value: false);
			crafterController.hammer.SetActive(value: false);
			crafterController.fishingpole.SetActive(value: false);
			crafterController.shovel.SetActive(value: false);
			crafterController.box.SetActive(value: false);
			crafterController.food.SetActive(value: false);
			crafterController.drink.SetActive(value: true);
			crafterController.saw.SetActive(value: false);
			crafterController.pickaxe.SetActive(value: false);
			crafterController.sickle.SetActive(value: false);
			crafterController.rake.SetActive(value: false);
			crafterController.chair.SetActive(value: false);
			crafterController.ladder.SetActive(value: false);
			crafterController.pushpull.SetActive(value: false);
			crafterController.lumber.SetActive(value: false);
			crafterController.sphere.SetActive(value: false);
			crafterController.cart.SetActive(value: false);
			crafterController.paintbrush.SetActive(value: false);
			crafterController.spear.SetActive(value: false);
		}
		else
		{
			switch (item)
			{
			case "saw":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: true);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "pickaxe":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: true);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "sickle":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: true);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "rake":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: true);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "chair":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: true);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "chaireat":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: true);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: true);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "drink":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: true);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: true);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "ladder":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: true);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "pushpull":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: true);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "lumber":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: true);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "sphere":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: true);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "cart":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: true);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: false);
				break;
			case "paintbrush":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: true);
				crafterController.spear.SetActive(value: false);
				break;
			case "spear":
				crafterController.hatchet.SetActive(value: false);
				crafterController.hammer.SetActive(value: false);
				crafterController.fishingpole.SetActive(value: false);
				crafterController.shovel.SetActive(value: false);
				crafterController.box.SetActive(value: false);
				crafterController.food.SetActive(value: false);
				crafterController.drink.SetActive(value: false);
				crafterController.saw.SetActive(value: false);
				crafterController.pickaxe.SetActive(value: false);
				crafterController.sickle.SetActive(value: false);
				crafterController.rake.SetActive(value: false);
				crafterController.chair.SetActive(value: false);
				crafterController.ladder.SetActive(value: false);
				crafterController.pushpull.SetActive(value: false);
				crafterController.lumber.SetActive(value: false);
				crafterController.sphere.SetActive(value: false);
				crafterController.cart.SetActive(value: false);
				crafterController.paintbrush.SetActive(value: false);
				crafterController.spear.SetActive(value: true);
				break;
			}
		}
		yield return null;
	}
}
