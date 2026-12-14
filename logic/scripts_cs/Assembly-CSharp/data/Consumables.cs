using java.io;
using java.util;
using kairo.unity.ui;

namespace data;

public class Consumables : BaseData
{
	public const int TYPE_HP_HEAL = 0;

	public const int TYPE_MP_HEAL = 1;

	public const int TYPE_REVIVE = 2;

	public const int TYPE_ANTIDOTE = 3;

	public const int TYPE_ANTICONFU = 4;

	public const int TYPE_ANTIPARA = 5;

	public const int TYPE_CAPTURE = 6;

	public const int TYPE_HP_ALL_HEAL = 7;

	public const int TYPE_MP_ALL_HEAL = 8;

	public const int TYPE_PARAM_UP_HP = 9;

	public const int TYPE_PARAM_UP_MP = 10;

	public const int TYPE_PARAM_UP_ATK = 11;

	public const int TYPE_PARAM_UP_DEF = 12;

	public const int TYPE_PARAM_UP_SPD = 13;

	public const int TYPE_PARAM_UP_WISE = 14;

	public const int TYPE_LV_UP = 15;

	public const int TYPE_SLOT_UP = 16;

	public string name_;

	public sbyte limit_;

	public int iconU_;

	public int iconV_;

	public int firstGet_;

	public int shopRank_;

	public int battleEffectID_;

	public sbyte type_;

	public int[] effectNum_;

	public sbyte captureType_;

	public int[][] paramScript_;

	public int[] cost_;

	public int price_;

	public string explain_;

	public const int USE_LIMIT_NONE = 0;

	public const int USE_LIMIT_BATTLE = 1;

	public const int USE_LIMIT_MAIN = 2;

	public sbyte find_;

	public sbyte new_;

	private sbyte num_;

	public sbyte newDelete_;

	public const sbyte MAX_NUM = 99;

	public const int BATTLE_USE_TARGET_NONE = -1;

	public const int BATTLE_USE_TARGET_PLAYER = 0;

	public const int BATTLE_USE_TARGET_ENEMY = 1;

	public static Consumables UnPack(string s)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public void Add(int num)
	{
	}

	public int GetNum()
	{
		return 0;
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream stream)
	{
	}

	public void DrawIcon(Graphics g, int x, int y)
	{
	}

	public void DrawIconCenter(Graphics g, int x, int y, int ratio)
	{
	}

	public int IsCreate()
	{
		return 0;
	}

	public Vector GetCreatePoint()
	{
		return null;
	}

	public int GetEffectNum()
	{
		return 0;
	}

	public int BattleUseTarget()
	{
		return 0;
	}

	public SkillEffect GetBattleEffect()
	{
		return null;
	}

	public bool IsNotForSale()
	{
		return false;
	}

	public bool IsBuy()
	{
		return false;
	}

	public int GetSalePrice()
	{
		return 0;
	}
}
