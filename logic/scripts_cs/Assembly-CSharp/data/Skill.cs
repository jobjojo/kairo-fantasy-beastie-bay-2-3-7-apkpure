using java.io;

namespace data;

public class Skill : BaseData
{
	public const int TYPE_ATTACK = 0;

	public const int TYPE_HEAL = 1;

	public const int TYPE_REVIVE = 2;

	public const int TYPE_ANTIDOTE = 3;

	public const int TYPE_ANTICONFU = 4;

	public const int TYPE_ANTIPARA = 5;

	public const int TYPE_ANTISLEEP = 6;

	public const int TYPE_POISON = 7;

	public const int TYPE_CONFU = 8;

	public const int TYPE_PARALYSIS = 9;

	public const int TYPE_SLEEP = 10;

	public const int TYPE_ATK_UP = 11;

	public const int TYPE_DEF_UP = 12;

	public const int TYPE_SPD_UP = 13;

	public const int TYPE_ATK_DOWN = 14;

	public const int TYPE_DEF_DOWN = 15;

	public const int TYPE_SPD_DOWN = 16;

	public const int TYPE_ALL_STATE_HEAL = 17;

	public const int TYPE_AURA_UP = 18;

	public const int RANGE_SINGLE = 0;

	public const int RANGE_ALL = 1;

	public const int ATTRIBUTE_NONE = 0;

	public const int ATTRIBUTE_FLAME = 1;

	public const int ATTRIBUTE_WATER = 2;

	public const int ATTRIBUTE_WIND = 3;

	public const int ATTRIBUTE_STONE = 4;

	public const int ATTRIBUTE_THUNDER = 5;

	public string name_;

	public int type_;

	public int range_;

	public int attribute_;

	public int[] effectNum_;

	public int useMP_;

	public int effectID_;

	public int hitRatio_;

	public string explain_;

	public sbyte find_;

	public sbyte new_;

	public static Skill UnPack(string s)
	{
		return null;
	}

	public SkillEffect GetEffectCopy()
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream stream)
	{
	}

	public int GetTargetType()
	{
		return 0;
	}

	public string GetExplain()
	{
		return null;
	}

	public int GetEffectNum()
	{
		return 0;
	}
}
