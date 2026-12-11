using UnityEngine;

public class HeroAvatarService
{
	private readonly ResourceLoader _resourceLoader;

	private readonly GameSave _gameSave;

	private const int CountAvatars = 5;

	public HeroAvatarService(ResourceLoader resourceLoader, GameSave gameSave)
	{
		_resourceLoader = resourceLoader;
		_gameSave = gameSave;
	}

	public Texture2D GetAvatar(CustomHero customHero)
	{
		return GetAvatar(customHero.characteristics.avatarIndex, customHero.characteristics.heroClass, customHero.characteristics.gender);
	}

	public Texture2D GetAvatar(int avatarIndex, HeroClassType heroClass, HeroGenderType gender)
	{
		return _resourceLoader.GetHeroAvatarImageTexture(avatarIndex, heroClass, gender);
	}

	public int GetNextHeroAvatarIndex(HeroClassType heroClass, HeroGenderType gender)
	{
		int num = _gameSave.CustomHeroShop.GetHeroAvatarIndex(heroClass, gender);
		if (num >= 5)
		{
			num = 0;
		}
		_gameSave.CustomHeroShop.SetHeroAvatarIndex(heroClass, gender, num + 1);
		return num;
	}
}
