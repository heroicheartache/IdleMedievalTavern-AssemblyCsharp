using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json;
using UnityEngine;

public class CustomHeroShopContext : IContext
{
	private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
	{
		TypeNameHandling = TypeNameHandling.All,
		TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Full
	};

	private DateTime _lastHeroShopListUpdateTime;

	private List<HeroShopGoods> _currentHeroShopGoods;

	private int _maleHeroNameIndex;

	private int _femaleHeroNameIndex;

	private int _maleWarriorHeroAvatarIndex;

	private int _maleRangerHeroAvatarIndex;

	private int _maleSaboteurHeroAvatarIndex;

	private int _femaleWarriorHeroAvatarIndex;

	private int _femaleRangerHeroAvatarIndex;

	private int _femaleSaboteurHeroAvatarIndex;

	private string LastHeroShopListUpdateTimeKey => "game_save_custom_hero_shop_update_time";

	private string CurrentHeroShopGoodsKey => "game_save_custom_hero_shop_goods";

	private string MaleHeroNameIndexKey => "game_save_custom_hero_shop_male_name_index";

	private string FemaleHeroNameIndexKey => "game_save_custom_hero_shop_female_name_index";

	private string MaleWarriorHeroAvatarIndexKey => "game_save_custom_hero_shop_male_warrior_avatar_index";

	private string MaleRangerHeroAvatarIndexKey => "game_save_custom_hero_shop_male_ranger_avatar_index";

	private string MaleSaboteurHeroAvatarIndexKey => "game_save_custom_hero_shop_male_saboteur_avatar_index";

	private string FemaleWarriorHeroAvatarIndexKey => "game_save_custom_hero_shop_female_warrior_avatar_index";

	private string FemaleRangerHeroAvatarIndexKey => "game_save_custom_hero_shop_female_ranger_avatar_index";

	private string FemaleSaboteurHeroAvatarIndexKey => "game_save_custom_hero_shop_female_saboteur_avatar_index";

	public DateTime LastHeroShopListUpdateTime
	{
		get
		{
			return _lastHeroShopListUpdateTime;
		}
		set
		{
			_lastHeroShopListUpdateTime = value;
			PlayerPrefs.SetString(LastHeroShopListUpdateTimeKey, _lastHeroShopListUpdateTime.ToString(CultureInfo.InvariantCulture));
			PlayerPrefs.Save();
		}
	}

	public List<HeroShopGoods> CurrentHeroShopGoods
	{
		get
		{
			return _currentHeroShopGoods;
		}
		set
		{
			_currentHeroShopGoods = value;
			PlayerPrefs.SetString(CurrentHeroShopGoodsKey, JsonConvert.SerializeObject(_currentHeroShopGoods, SerializerSettings));
			PlayerPrefs.Save();
		}
	}

	public int MaleHeroNameIndex
	{
		get
		{
			return _maleHeroNameIndex;
		}
		set
		{
			_maleHeroNameIndex = value;
			PlayerPrefs.SetInt(MaleHeroNameIndexKey, _maleHeroNameIndex);
			PlayerPrefs.Save();
		}
	}

	public int FemaleHeroNameIndex
	{
		get
		{
			return _femaleHeroNameIndex;
		}
		set
		{
			_femaleHeroNameIndex = value;
			PlayerPrefs.SetInt(FemaleHeroNameIndexKey, _femaleHeroNameIndex);
			PlayerPrefs.Save();
		}
	}

	public int MaleWarriorHeroAvatarIndex
	{
		get
		{
			return _maleWarriorHeroAvatarIndex;
		}
		set
		{
			_maleWarriorHeroAvatarIndex = value;
			PlayerPrefs.SetInt(MaleWarriorHeroAvatarIndexKey, _maleWarriorHeroAvatarIndex);
			PlayerPrefs.Save();
		}
	}

	public int MaleRangerHeroAvatarIndex
	{
		get
		{
			return _maleRangerHeroAvatarIndex;
		}
		set
		{
			_maleRangerHeroAvatarIndex = value;
			PlayerPrefs.SetInt(MaleRangerHeroAvatarIndexKey, _maleRangerHeroAvatarIndex);
			PlayerPrefs.Save();
		}
	}

	public int MaleSaboteurHeroAvatarIndex
	{
		get
		{
			return _maleSaboteurHeroAvatarIndex;
		}
		set
		{
			_maleSaboteurHeroAvatarIndex = value;
			PlayerPrefs.SetInt(MaleSaboteurHeroAvatarIndexKey, _maleSaboteurHeroAvatarIndex);
			PlayerPrefs.Save();
		}
	}

	public int FemaleWarriorHeroAvatarIndex
	{
		get
		{
			return _femaleWarriorHeroAvatarIndex;
		}
		set
		{
			_femaleWarriorHeroAvatarIndex = value;
			PlayerPrefs.SetInt(FemaleWarriorHeroAvatarIndexKey, _femaleWarriorHeroAvatarIndex);
			PlayerPrefs.Save();
		}
	}

	public int FemaleRangerHeroAvatarIndex
	{
		get
		{
			return _femaleRangerHeroAvatarIndex;
		}
		set
		{
			_femaleRangerHeroAvatarIndex = value;
			PlayerPrefs.SetInt(FemaleRangerHeroAvatarIndexKey, _femaleRangerHeroAvatarIndex);
			PlayerPrefs.Save();
		}
	}

	public int FemaleSaboteurHeroAvatarIndex
	{
		get
		{
			return _femaleSaboteurHeroAvatarIndex;
		}
		set
		{
			_femaleSaboteurHeroAvatarIndex = value;
			PlayerPrefs.SetInt(FemaleSaboteurHeroAvatarIndexKey, _femaleSaboteurHeroAvatarIndex);
			PlayerPrefs.Save();
		}
	}

	public CustomHeroShopContext()
	{
		SetDefaults();
		LoadFromDisk();
	}

	public void LoadFromDisk()
	{
		if (PlayerPrefs.HasKey(LastHeroShopListUpdateTimeKey))
		{
			_lastHeroShopListUpdateTime = DateTime.Parse(PlayerPrefs.GetString(LastHeroShopListUpdateTimeKey), CultureInfo.InvariantCulture);
		}
		if (PlayerPrefs.HasKey(CurrentHeroShopGoodsKey))
		{
			_currentHeroShopGoods = JsonConvert.DeserializeObject<List<HeroShopGoods>>(PlayerPrefs.GetString(CurrentHeroShopGoodsKey));
		}
		if (PlayerPrefs.HasKey(MaleHeroNameIndexKey))
		{
			_maleHeroNameIndex = PlayerPrefs.GetInt(MaleHeroNameIndexKey);
		}
		if (PlayerPrefs.HasKey(FemaleHeroNameIndexKey))
		{
			_femaleHeroNameIndex = PlayerPrefs.GetInt(FemaleHeroNameIndexKey);
		}
		if (PlayerPrefs.HasKey(MaleWarriorHeroAvatarIndexKey))
		{
			_maleWarriorHeroAvatarIndex = PlayerPrefs.GetInt(MaleWarriorHeroAvatarIndexKey);
		}
		if (PlayerPrefs.HasKey(MaleRangerHeroAvatarIndexKey))
		{
			_maleRangerHeroAvatarIndex = PlayerPrefs.GetInt(MaleRangerHeroAvatarIndexKey);
		}
		if (PlayerPrefs.HasKey(MaleSaboteurHeroAvatarIndexKey))
		{
			_maleSaboteurHeroAvatarIndex = PlayerPrefs.GetInt(MaleSaboteurHeroAvatarIndexKey);
		}
		if (PlayerPrefs.HasKey(FemaleWarriorHeroAvatarIndexKey))
		{
			_femaleWarriorHeroAvatarIndex = PlayerPrefs.GetInt(FemaleWarriorHeroAvatarIndexKey);
		}
		if (PlayerPrefs.HasKey(FemaleRangerHeroAvatarIndexKey))
		{
			_femaleRangerHeroAvatarIndex = PlayerPrefs.GetInt(FemaleRangerHeroAvatarIndexKey);
		}
		if (PlayerPrefs.HasKey(FemaleSaboteurHeroAvatarIndexKey))
		{
			_femaleSaboteurHeroAvatarIndex = PlayerPrefs.GetInt(FemaleSaboteurHeroAvatarIndexKey);
		}
	}

	public int GetHeroNameIndex(HeroGenderType gender)
	{
		return gender switch
		{
			HeroGenderType.Male => MaleHeroNameIndex, 
			HeroGenderType.Female => FemaleHeroNameIndex, 
			_ => throw new NotImplementedException(), 
		};
	}

	public void SetHeroNameIndex(HeroGenderType gender, int index)
	{
		switch (gender)
		{
		case HeroGenderType.Male:
			MaleHeroNameIndex = index;
			break;
		case HeroGenderType.Female:
			FemaleHeroNameIndex = index;
			break;
		default:
			throw new NotImplementedException();
		}
	}

	public int GetHeroAvatarIndex(HeroClassType heroClass, HeroGenderType gender)
	{
		return gender switch
		{
			HeroGenderType.Male => heroClass switch
			{
				HeroClassType.Knight => MaleWarriorHeroAvatarIndex, 
				HeroClassType.Ranger => MaleRangerHeroAvatarIndex, 
				HeroClassType.Saboteur => MaleSaboteurHeroAvatarIndex, 
				_ => throw new ArgumentOutOfRangeException(), 
			}, 
			HeroGenderType.Female => heroClass switch
			{
				HeroClassType.Knight => FemaleWarriorHeroAvatarIndex, 
				HeroClassType.Ranger => FemaleRangerHeroAvatarIndex, 
				HeroClassType.Saboteur => FemaleSaboteurHeroAvatarIndex, 
				_ => throw new ArgumentOutOfRangeException(), 
			}, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	public void SetHeroAvatarIndex(HeroClassType heroClass, HeroGenderType gender, int heroAvatarIndex)
	{
		switch (gender)
		{
		case HeroGenderType.Male:
			switch (heroClass)
			{
			case HeroClassType.Knight:
				MaleWarriorHeroAvatarIndex = heroAvatarIndex;
				break;
			case HeroClassType.Ranger:
				MaleRangerHeroAvatarIndex = heroAvatarIndex;
				break;
			case HeroClassType.Saboteur:
				MaleSaboteurHeroAvatarIndex = heroAvatarIndex;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			break;
		case HeroGenderType.Female:
			switch (heroClass)
			{
			case HeroClassType.Knight:
				FemaleWarriorHeroAvatarIndex = heroAvatarIndex;
				break;
			case HeroClassType.Ranger:
				FemaleRangerHeroAvatarIndex = heroAvatarIndex;
				break;
			case HeroClassType.Saboteur:
				FemaleSaboteurHeroAvatarIndex = heroAvatarIndex;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public void SetDefaults()
	{
		_lastHeroShopListUpdateTime = default;
		_currentHeroShopGoods = new List<HeroShopGoods>();
		_maleHeroNameIndex = 0;
		_femaleHeroNameIndex = 0;
		_maleWarriorHeroAvatarIndex = 0;
		_maleRangerHeroAvatarIndex = 0;
		_maleSaboteurHeroAvatarIndex = 0;
		_femaleWarriorHeroAvatarIndex = 0;
		_femaleRangerHeroAvatarIndex = 0;
		_femaleSaboteurHeroAvatarIndex = 0;
	}

	public void ClearAll()
	{
		LastHeroShopListUpdateTime = default;
		CurrentHeroShopGoods = new List<HeroShopGoods>();
		MaleHeroNameIndex = 0;
		FemaleHeroNameIndex = 0;
		MaleWarriorHeroAvatarIndex = 0;
		MaleRangerHeroAvatarIndex = 0;
		MaleSaboteurHeroAvatarIndex = 0;
		FemaleWarriorHeroAvatarIndex = 0;
		FemaleRangerHeroAvatarIndex = 0;
		FemaleSaboteurHeroAvatarIndex = 0;
	}

	public void ClearTavern(int tavernNumber)
	{
	}

	public string Backup()
	{
		return JsonConvert.SerializeObject(new
		{
			lastHeroShopListUpdateTime = LastHeroShopListUpdateTime,
			currentHeroShopGoods = CurrentHeroShopGoods,
			maleHeroNameIndex = MaleHeroNameIndex,
			femaleHeroNameIndex = FemaleHeroNameIndex,
			maleWarriorHeroAvatarIndex = MaleWarriorHeroAvatarIndex,
			maleRangerHeroAvatarIndex = MaleRangerHeroAvatarIndex,
			maleSaboteurHeroAvatarIndex = MaleSaboteurHeroAvatarIndex,
			femaleWarriorHeroAvatarIndex = FemaleWarriorHeroAvatarIndex,
			femaleRangerHeroAvatarIndex = FemaleRangerHeroAvatarIndex,
			femaleSaboteurHeroAvatarIndex = FemaleSaboteurHeroAvatarIndex
		}, SerializerSettings);
	}

	public void Restore(string stringBackup)
	{
		var anonymousTypeObject = new
		{
			lastHeroShopListUpdateTime = default(DateTime),
			currentHeroShopGoods = new List<HeroShopGoods>(),
			maleHeroNameIndex = 0,
			femaleHeroNameIndex = 0,
			maleWarriorHeroAvatarIndex = 0,
			maleRangerHeroAvatarIndex = 0,
			maleSaboteurHeroAvatarIndex = 0,
			femaleWarriorHeroAvatarIndex = 0,
			femaleRangerHeroAvatarIndex = 0,
			femaleSaboteurHeroAvatarIndex = 0
		};
		var anon = JsonConvert.DeserializeAnonymousType(stringBackup, anonymousTypeObject, SerializerSettings);
		LastHeroShopListUpdateTime = anon.lastHeroShopListUpdateTime;
		CurrentHeroShopGoods = anon.currentHeroShopGoods;
		MaleHeroNameIndex = anon.maleHeroNameIndex;
		FemaleHeroNameIndex = anon.femaleHeroNameIndex;
		MaleWarriorHeroAvatarIndex = anon.maleWarriorHeroAvatarIndex;
		MaleRangerHeroAvatarIndex = anon.maleRangerHeroAvatarIndex;
		MaleSaboteurHeroAvatarIndex = anon.maleSaboteurHeroAvatarIndex;
		FemaleWarriorHeroAvatarIndex = anon.femaleWarriorHeroAvatarIndex;
		FemaleRangerHeroAvatarIndex = anon.femaleRangerHeroAvatarIndex;
		FemaleSaboteurHeroAvatarIndex = anon.femaleSaboteurHeroAvatarIndex;
	}
}
