using CraftingAnims;
using UnityEngine;

public class GUIControls : MonoBehaviour
{
	[HideInInspector]
	public CrafterController crafterController;

	[HideInInspector]
	public CrafterActions actions;

	private bool useNavigation;

	private bool run;

	private bool carryItem;

	private bool carryToggle;

	private void Awake()
	{
		crafterController = GetComponent<CrafterController>();
		actions = GetComponent<CrafterActions>();
	}

	public void ResetCarry()
	{
		carryItem = false;
		carryToggle = false;
	}

	private void OnGUI()
	{
		if (crafterController.isMoving || !crafterController.isGrounded)
		{
			return;
		}
		if (crafterController.useNavMeshNavigation)
		{
			useNavigation = GUI.Toggle(new Rect(550f, 105f, 100f, 30f), useNavigation, "Navigation");
			crafterController.navMeshNavigation = useNavigation;
			if (useNavigation)
			{
				run = GUI.Toggle(new Rect(550f, 135f, 100f, 30f), run, "Run");
				crafterController.navMeshRun = run;
			}
		}
		if (crafterController.charState == CrafterState.Idle)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Get Hammer"))
			{
				actions.TakeAction("Get Hammer");
			}
			if (GUI.Button(new Rect(195f, 25f, 150f, 30f), "Get Paintbrush"))
			{
				actions.TakeAction("Get Paintbrush");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Get Hatchet"))
			{
				actions.TakeAction("Get Hatchet");
			}
			if (GUI.Button(new Rect(195f, 65f, 150f, 30f), "Get Spear"))
			{
				actions.TakeAction("Get Spear");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Get PickAxe"))
			{
				actions.TakeAction("Get PickAxe");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Pickup Shovel"))
			{
				actions.TakeAction("Pickup Shovel");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "PullUp Fishing Pole"))
			{
				actions.TakeAction("PullUp Fishing Pole");
			}
			if (GUI.Button(new Rect(25f, 225f, 150f, 30f), "Take Food"))
			{
				actions.TakeAction("Take Food");
			}
			if (GUI.Button(new Rect(25f, 265f, 150f, 30f), "Recieve Drink"))
			{
				actions.TakeAction("Recieve Drink");
			}
			if (GUI.Button(new Rect(25f, 305f, 150f, 30f), "Pickup Box"))
			{
				actions.TakeAction("Pickup Box");
			}
			if (GUI.Button(new Rect(195f, 305f, 150f, 30f), "Pickup Lumber"))
			{
				actions.TakeAction("Pickup Lumber");
			}
			if (GUI.Button(new Rect(370f, 305f, 150f, 30f), "Pickup Overhead"))
			{
				actions.TakeAction("Pickup Overhead");
			}
			if (GUI.Button(new Rect(25f, 345f, 150f, 30f), "Recieve Box"))
			{
				actions.TakeAction("Recieve Box");
			}
			if (GUI.Button(new Rect(25f, 385f, 150f, 30f), "Get Saw"))
			{
				actions.TakeAction("Get Saw");
			}
			if (GUI.Button(new Rect(25f, 425f, 150f, 30f), "Get Sickle"))
			{
				actions.TakeAction("Get Sickle");
			}
			if (GUI.Button(new Rect(25f, 465f, 150f, 30f), "Get Rake"))
			{
				actions.TakeAction("Get Rake");
			}
			if (GUI.Button(new Rect(200f, 465f, 150f, 30f), "Use"))
			{
				actions.TakeAction("Use");
			}
			if (GUI.Button(new Rect(375f, 465f, 150f, 30f), "Crawl"))
			{
				actions.TakeAction("Crawl");
			}
			if (GUI.Button(new Rect(25f, 505f, 150f, 30f), "Sit"))
			{
				actions.TakeAction("Sit");
			}
			if (GUI.Button(new Rect(200f, 505f, 150f, 30f), "Push Cart"))
			{
				actions.TakeAction("Push Cart");
			}
			if (GUI.Button(new Rect(375f, 505f, 150f, 30f), "Laydown"))
			{
				actions.TakeAction("Laydown");
			}
			if (GUI.Button(new Rect(25f, 545f, 150f, 30f), "Gather"))
			{
				actions.TakeAction("Gather");
			}
			if (GUI.Button(new Rect(200f, 545f, 150f, 30f), "Gather Kneeling"))
			{
				actions.TakeAction("Gather Kneeling");
			}
			if (GUI.Button(new Rect(200f, 585f, 150f, 30f), "Wave1"))
			{
				actions.TakeAction("Wave1");
			}
			if (GUI.Button(new Rect(375f, 545f, 150f, 30f), "Cheer1"))
			{
				actions.TakeAction("Cheer1");
			}
			if (GUI.Button(new Rect(25f, 585f, 150f, 30f), "Scratch Head"))
			{
				actions.TakeAction("Scratch Head");
			}
			if (GUI.Button(new Rect(375f, 585f, 150f, 30f), "Cheer2"))
			{
				actions.TakeAction("Cheer2");
			}
			if (GUI.Button(new Rect(375f, 630f, 150f, 30f), "Cheer3"))
			{
				actions.TakeAction("Cheer3");
			}
			if (GUI.Button(new Rect(375f, 670f, 150f, 30f), "Fear"))
			{
				actions.TakeAction("Fear");
			}
			if (GUI.Button(new Rect(25f, 625f, 150f, 30f), "Climb"))
			{
				actions.TakeAction("Climb");
			}
			if (GUI.Button(new Rect(200f, 625f, 150f, 30f), "Climb Top"))
			{
				actions.TakeAction("Climb Top");
			}
			if (GUI.Button(new Rect(200f, 665f, 150f, 30f), "Pray"))
			{
				actions.TakeAction("Pray");
			}
			if (GUI.Button(new Rect(25f, 665f, 150f, 30f), "Push Pull"))
			{
				actions.TakeAction("Push Pull");
			}
		}
		if (crafterController.charState == CrafterState.Cart && GUI.Button(new Rect(200f, 505f, 150f, 30f), "Release Cart"))
		{
			actions.TakeAction("Release Cart");
		}
		if (crafterController.charState == CrafterState.Pray && GUI.Button(new Rect(200f, 665f, 150f, 30f), "Stand"))
		{
			actions.TakeAction("Stand");
		}
		if (crafterController.charState == CrafterState.Hammer)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Hammer Wall"))
			{
				actions.TakeAction("Hammer Wall");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Hammer Table"))
			{
				actions.TakeAction("Hammer Table");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Hammer"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Away Hammer"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Put Down Hammer"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 225f, 150f, 30f), "Drop Hammer"))
			{
				actions.TakeAction("Drop Item");
			}
			if (GUI.Button(new Rect(25f, 265f, 150f, 30f), "Kneel"))
			{
				actions.TakeAction("Kneel");
			}
			if (GUI.Button(new Rect(25f, 305f, 150f, 30f), "Chisel"))
			{
				actions.TakeAction("Chisel");
			}
		}
		if (crafterController.charState == CrafterState.Painting)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Paint Wall"))
			{
				actions.TakeAction("Paint Wall");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Fill Brush"))
			{
				actions.TakeAction("Fill Brush");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Paintbrush"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Away Paintbrush"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Put Down Paintbrush"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 225f, 150f, 30f), "Drop Paintbrush"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Kneel)
		{
			if (GUI.Button(new Rect(25f, 30f, 150f, 30f), "Hammer"))
			{
				actions.TakeAction("Hammer");
			}
			if (GUI.Button(new Rect(25f, 265f, 150f, 30f), "Stand"))
			{
				actions.TakeAction("Stand");
			}
		}
		if (crafterController.charState == CrafterState.Drink)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Drink"))
			{
				actions.TakeAction("Drink");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Water"))
			{
				actions.TakeAction("Water");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Drink"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Drink Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Put Drink Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 225f, 150f, 30f), "Drop Drink"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Food)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Eat Food"))
			{
				actions.TakeAction("Eat Food");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Give Food"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Put Food Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Food Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Drop Food"))
			{
				actions.TakeAction("Drop Item");
			}
			if (GUI.Button(new Rect(25f, 225f, 150f, 30f), "Plant Food"))
			{
				actions.TakeAction("Plant Item");
			}
		}
		if (crafterController.charState == CrafterState.Sickle)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Use Sickle"))
			{
				actions.TakeAction("Use Sickle");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Give Sickle"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Put Sickle Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Sickle Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Drop Sickle"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Hatchet)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Start Chopping"))
			{
				actions.TakeAction("Start Chopping");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Put Hatchet Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Hatchet"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Hatchet Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Drop Hatchet"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.PickAxe)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Start PickAxing"))
			{
				actions.TakeAction("Start PickAxing");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Put PickAxe Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give PickAxe"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put PickAxe Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Drop PickAxe"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Saw)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Start Sawing"))
			{
				actions.TakeAction("Start Sawing");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Put Saw Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Saw"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Drop Saw"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Sawing && GUI.Button(new Rect(25f, 25f, 150f, 30f), "Finish Sawing"))
		{
			actions.TakeAction("Finish Sawing");
		}
		if (crafterController.charState == CrafterState.Chopping)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Chop Vertical"))
			{
				actions.TakeAction("Chop Vertical");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Chop Horizontal"))
			{
				actions.TakeAction("Chop Horizontal");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Chop Diagonal"))
			{
				actions.TakeAction("Chop Diagonal");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Chop Ground"))
			{
				actions.TakeAction("Chop Ground");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Finish Chopping"))
			{
				actions.TakeAction("Finish Chopping");
			}
		}
		if (crafterController.charState == CrafterState.PickAxing)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Swing Vertical"))
			{
				actions.TakeAction("Swing Vertical");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Swing Horizontal"))
			{
				actions.TakeAction("Swing Horizontal");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Swing Ground"))
			{
				actions.TakeAction("Swing Ground");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Swing Ceiling"))
			{
				actions.TakeAction("Swing Ceiling");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Swing Diagonal"))
			{
				actions.TakeAction("Swing Diagonal");
			}
			if (GUI.Button(new Rect(25f, 225f, 150f, 30f), "Finish PickAxing"))
			{
				actions.TakeAction("Finish PickAxing");
			}
		}
		if (crafterController.charState == CrafterState.Shovel)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Start Digging"))
			{
				actions.TakeAction("Start Digging");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Put Shovel Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Shovel"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Shovel Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Drop Shovel"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Rake)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Start Raking"))
			{
				actions.TakeAction("Start Raking");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Put Rake Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Rake"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Rake Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Drop Rake"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Raking)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Rake"))
			{
				actions.TakeAction("Rake");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Finish Raking"))
			{
				actions.TakeAction("Finish Raking");
			}
		}
		if (crafterController.charState == CrafterState.Digging)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Dig"))
			{
				actions.TakeAction("Dig");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Finish Digging"))
			{
				actions.TakeAction("Finish Digging");
			}
		}
		if (crafterController.charState == CrafterState.FishingPole)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Cast Reel"))
			{
				actions.TakeAction("Cast Reel");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Put Fishing Pole Away"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Fishing Pole"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Fishing Pole Down"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Drop FishingPole"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Sit)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Talk1"))
			{
				actions.TakeAction("Talk1");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Eat"))
			{
				actions.TakeAction("Eat");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Drink"))
			{
				actions.TakeAction("Drink");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Stand"))
			{
				actions.TakeAction("Stand");
			}
		}
		if (crafterController.charState == CrafterState.Fishing)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Reel In"))
			{
				actions.TakeAction("Reel In");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Finish Fishing"))
			{
				actions.TakeAction("Finish Fishing");
			}
		}
		if (crafterController.charState == CrafterState.Box)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Put Down Box"))
			{
				actions.TakeAction("Put Down Box");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Throw Box"))
			{
				actions.TakeAction("Throw Box");
			}
			if (GUI.Button(new Rect(25f, 104f, 150f, 30f), "Give Box"))
			{
				actions.TakeAction("Give Box");
			}
		}
		if (crafterController.charState == CrafterState.Lumber && GUI.Button(new Rect(25f, 25f, 150f, 30f), "Put Down Lumber"))
		{
			actions.TakeAction("Put Down Lumber");
		}
		if (crafterController.charState == CrafterState.Overhead && GUI.Button(new Rect(25f, 25f, 150f, 30f), "Throw Sphere"))
		{
			actions.TakeAction("Throw Sphere");
		}
		if (crafterController.charState == CrafterState.Climb)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Climb Off Bottom"))
			{
				actions.TakeAction("Climb Off Bottom");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Climb Up"))
			{
				actions.TakeAction("Climb Up");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Climb Down"))
			{
				actions.TakeAction("Climb Down");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Climb Off Top"))
			{
				actions.TakeAction("Climb Off Top");
			}
		}
		if (crafterController.charState == CrafterState.PushPull && GUI.Button(new Rect(25f, 25f, 150f, 30f), "Release"))
		{
			actions.TakeAction("Release");
		}
		if (crafterController.charState == CrafterState.Laydown && GUI.Button(new Rect(375f, 505f, 150f, 30f), "Getup"))
		{
			actions.TakeAction("Getup");
		}
		if (crafterController.charState == CrafterState.Use && GUI.Button(new Rect(200f, 465f, 150f, 30f), "Stop Use"))
		{
			actions.TakeAction("Stop Use");
		}
		if (crafterController.charState == CrafterState.Crawl && GUI.Button(new Rect(375f, 465f, 150f, 30f), "Getup"))
		{
			actions.TakeAction("Getup");
		}
		if (crafterController.charState == CrafterState.Spear)
		{
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Start Spearfishing"))
			{
				actions.TakeAction("Start Spearfishing");
			}
			if (GUI.Button(new Rect(25f, 105f, 150f, 30f), "Give Spear"))
			{
				actions.TakeAction("Give Item");
			}
			if (GUI.Button(new Rect(25f, 145f, 150f, 30f), "Put Away Spear"))
			{
				actions.TakeAction("Put Away Item");
			}
			if (GUI.Button(new Rect(25f, 185f, 150f, 30f), "Put Down Spear"))
			{
				actions.TakeAction("Put Down Item");
			}
			if (GUI.Button(new Rect(25f, 225f, 150f, 30f), "Drop Spear"))
			{
				actions.TakeAction("Drop Item");
			}
		}
		if (crafterController.charState == CrafterState.Spearfishing)
		{
			if (GUI.Button(new Rect(25f, 25f, 150f, 30f), "Spear"))
			{
				actions.TakeAction("Spear");
			}
			if (GUI.Button(new Rect(25f, 65f, 150f, 30f), "Finish Spearfishing"))
			{
				actions.TakeAction("Finish Spearfishing");
			}
		}
		if (crafterController.charState != CrafterState.Hammer && crafterController.charState != CrafterState.Painting && crafterController.charState != CrafterState.Drink && crafterController.charState != CrafterState.Food && crafterController.charState != CrafterState.Sickle && crafterController.charState != CrafterState.Hatchet && crafterController.charState != CrafterState.PickAxe && crafterController.charState != CrafterState.Shovel && crafterController.charState != CrafterState.Rake)
		{
			return;
		}
		carryItem = GUI.Toggle(new Rect(500f, 15f, 100f, 30f), carryItem, "Carry Item");
		if (carryItem)
		{
			if (!carryToggle)
			{
				carryToggle = true;
				crafterController.CarryItem(carry: true);
			}
		}
		else if (!carryItem && carryToggle)
		{
			carryToggle = false;
			crafterController.CarryItem(carry: false);
		}
	}
}
