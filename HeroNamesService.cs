using System;
using Zenject;

public class HeroNamesService
{
	private readonly LocalizationManager _localizationManager;

	private readonly ConfigManager _configManager;

	private readonly GameSave _gameSave;

	[Inject]
	public HeroNamesService(LocalizationManager localizationManager, ConfigManager configManager, GameSave gameSave)
	{
		_localizationManager = localizationManager;
		_configManager = configManager;
		_gameSave = gameSave;
	}

	public string GetLocalizedHeroName(int nameIndex, HeroGenderType gender)
	{
		string currentLanguage = _localizationManager.CurrentLanguage;
		return gender switch
		{
			HeroGenderType.Female => _configManager.GetHeroesConfig().FemaleNames[currentLanguage][nameIndex], 
			HeroGenderType.Male => _configManager.GetHeroesConfig().MaleNames[currentLanguage][nameIndex], 
			_ => throw new NotImplementedException(), 
		};
	}

	public int GetNextHeroNameIndex(HeroGenderType gender)
	{
		string currentLanguage = _localizationManager.CurrentLanguage;
		string[] array = gender switch
		{
			HeroGenderType.Female => _configManager.GetHeroesConfig().FemaleNames[currentLanguage], 
			HeroGenderType.Male => _configManager.GetHeroesConfig().MaleNames[currentLanguage], 
			_ => throw new NotImplementedException(), 
		};
		int num = _gameSave.CustomHeroShop.GetHeroNameIndex(gender);
		if (num >= array.Length)
		{
			num = 0;
		}
		_gameSave.CustomHeroShop.SetHeroNameIndex(gender, num + 1);
		return num;
	}
}
