using System;
using System.IO;
using UnityEngine;

public class ResourceLoader
{
	private const string ConfigsPath = "Configs/";

	private const string QuestSpritesPath = "Sprites/MetaQuests";

	private const string HeroClassIconSpritesPath = "Sprites/Characters/ClassIcons";

	private const string HeroAvatarImageTexturesPath = "Sprites/Characters/Avatars";

	private const string HeroTavernAbilitySpritesPath = "Sprites/Skills";

	private const string HeroAbilitySpritesPath = "Sprites/Skills";

	private const string ArtefactsSpritesPath = "Sprites/Artefacts";

	private const string KnightItemsSpritesPath = "Sprites/Clothes/Warrior";

	private const string RangerItemsSpritesPath = "Sprites/Clothes/Ranger";

	private const string SaboteurItemsSpritesPath = "Sprites/Clothes/Saboteur";

	private const string CurrencySpritesPath = "Sprites/Currency";

	private const string DailyGoalSpritesPath = "Sprites/DailyGoals";

	private const string MusicPath = "Music";

	private const string SfxPath = "Sfx";

	public TextAsset GetConfigFile(string path)
	{
		return Resources.Load<TextAsset>(Path.Combine("Configs/", path));
	}

	public Sprite GetQuestSprite(string image)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/MetaQuests", image));
	}

	public Sprite GetHeroClassIconSprite(HeroClassType heroClass)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Characters/ClassIcons", heroClass switch
		{
			HeroClassType.Knight => "class_warrior", 
			HeroClassType.Ranger => "class_ranger", 
			HeroClassType.Saboteur => "class_saboteur", 
			_ => throw new NotImplementedException(), 
		}));
	}

	public Sprite GetGameItemHeroClassIconSprite(GameItemHeroClass gameItemHeroClass)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Characters/ClassIcons", gameItemHeroClass switch
		{
			GameItemHeroClass.Knight => "class_warrior", 
			GameItemHeroClass.Ranger => "class_ranger", 
			GameItemHeroClass.Saboteur => "class_saboteur", 
			GameItemHeroClass.Any => "class_any", 
			_ => throw new NotImplementedException(), 
		}));
	}

	public Sprite GetQuestHeroClassIconSprite(QuestHeroClass questHeroClass)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Characters/ClassIcons", questHeroClass switch
		{
			QuestHeroClass.Knight => "class_warrior", 
			QuestHeroClass.Ranger => "class_ranger", 
			QuestHeroClass.Saboteur => "class_saboteur", 
			QuestHeroClass.All => "class_any", 
			_ => throw new NotImplementedException(), 
		}));
	}

	public Texture2D GetHeroAvatarImageTexture(int avatarIndex, HeroClassType heroClass, HeroGenderType gender)
	{
		return Resources.Load<Texture2D>(Path.Combine(Path.Combine("Sprites/Characters/Avatars", heroClass switch
		{
			HeroClassType.Knight => "Warrior", 
			HeroClassType.Ranger => "Ranger", 
			HeroClassType.Saboteur => "Saboteur", 
			_ => throw new NotImplementedException(), 
		}), (avatarIndex + 1).ToString()));
	}

	public Sprite GetHeroTavernAbilitySprite(TavernAbilityType tavernAbility)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Skills", tavernAbility switch
		{
			TavernAbilityType.Culinary => "skill_tavern_1", 
			TavernAbilityType.Sommelier => "skill_tavern_2", 
			TavernAbilityType.Humorist => "skill_tavern_3", 
			TavernAbilityType.Sybarite => "skill_tavern_4", 
			TavernAbilityType.Herbalist => "skill_tavern_5", 
			_ => throw new NotImplementedException(), 
		}));
	}

	public Sprite GetHeroAbilitySprite(string heroAbilityImage)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Skills", heroAbilityImage));
	}

	public Sprite GetArtefactSprite(string itemImage)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Artefacts", itemImage));
	}

	public Sprite GetItemSprite(string itemImage, GameItemInfo itemInfo)
	{
		string path;
		switch (itemInfo.PartId)
		{
		case GameItemPartId.artefact:
			path = Path.Combine("Sprites/Artefacts", itemImage);
			break;
		case GameItemPartId.head:
		case GameItemPartId.body:
		case GameItemPartId.hands:
		case GameItemPartId.legs:
		case GameItemPartId.feet:
		case GameItemPartId.left_hand:
		case GameItemPartId.right_hand:
			path = itemInfo.HeroClass switch
			{
				GameItemHeroClass.Knight => Path.Combine("Sprites/Clothes/Warrior", itemImage), 
				GameItemHeroClass.Ranger => Path.Combine("Sprites/Clothes/Ranger", itemImage), 
				GameItemHeroClass.Saboteur => Path.Combine("Sprites/Clothes/Saboteur", itemImage), 
				_ => throw new NotImplementedException(), 
			};
			break;
		default:
			throw new NotImplementedException();
		}
		return Resources.Load<Sprite>(path);
	}

	public Sprite GetCurrencySprite(CurrencyType currencyType)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Currency", currencyType.GetString()));
	}

	public Sprite GetDailyGoalSprite(string goalStringId)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/Currency", goalStringId));
	}

	public Sprite GetDailySprite(string goalStringId)
	{
		return Resources.Load<Sprite>(Path.Combine("Sprites/DailyGoals", goalStringId));
	}

	public AudioClip GetMusic(string name)
	{
		return Resources.Load<AudioClip>(Path.Combine("Music", name));
	}

	public AudioClip GetSfx(string name)
	{
		return Resources.Load<AudioClip>(Path.Combine("Sfx", name));
	}
}
