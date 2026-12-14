using java.io;
using kairo.unity.ui;

namespace data;

public class Equip : BaseData
{
	public const int TYPE_WEPON = 0;

	public const int TYPE_ACCESSORIES = 1;

	public const int PARAM_HP = 0;

	public const int PARAM_MP = 1;

	public const int PARAM_ATK = 2;

	public const int PARAM_DEF = 3;

	public const int PARAM_SPD = 4;

	public const int PARAM_WORK = 5;

	public const int PARAM_WISE = 6;

	public const int PARAM_END = 7;

	public string name_;

	public int iconU_;

	public int iconV_;

	public int type_;

	private int slot_;

	public int shopRank_;

	private int[] param_;

	public int[] attSub_;

	public int critical_;

	public int skill_;

	public int overwriteAttribute_;

	public int atkSkl_;

	public int[][] compItem_;

	public int compResult_;

	public int[] price_;

	private string explain_;

	public int effectArea_;

	public sbyte new_;

	public sbyte find_;

	public sbyte num_;

	public sbyte compOk_;

	public sbyte strengthen_;

	public sbyte newDelete_;

	public const int COMP_EQUIP = 0;

	public const int COMP_GOLD = 1;

	public const int PRICE_MONEY = 0;

	public const int PRICE_GOLD = 1;

	public const sbyte NUM_MAX = 99;

	public const int ATTACK_AREA_SINGLE = 0;

	public const int ATTACK_AREA_ALL = 1;

	private static int[] tmpSalePrice_;

	private int[] strengthenCost;

	private string[] replaceTable;

	public static Equip UnPack(string s)
	{
		return null;
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream stream)
	{
	}

	public override void NewGame()
	{
	}

	public int GetNum()
	{
		return 0;
	}

	public void Add(int num)
	{
	}

	public void DrawIcon(Graphics g, int x, int y)
	{
	}

	public bool CheckComp()
	{
		return false;
	}

	public bool IsBuy()
	{
		return false;
	}

	public int[] GetSalePrice()
	{
		return null;
	}

	public int GetSlotNum()
	{
		return 0;
	}

	public int GetSlotOriginalNum()
	{
		return 0;
	}

	public int GetParam(int type)
	{
		return 0;
	}

	public int GetParam(int type, int strengthen)
	{
		return 0;
	}

	public int GetStrengthenNum()
	{
		return 0;
	}

	public int GetStrengthenNum(int strengthen)
	{
		return 0;
	}

	public bool IsStrengthen()
	{
		return false;
	}

	public int GetStrengthenCost()
	{
		return 0;
	}

	public string GetExplain()
	{
		return null;
	}

	public string GetStrengthenStr()
	{
		return null;
	}
}
