using ext.util;
using java.io;
using java.util;
using kairo.unity.ui;

namespace data;

public class Survival : BaseData
{
	public class LvData
	{
		public int[] lvupPoint_;

		public int lifeMax_;

		public int[][] mainEffect_;

		public int[] searchEffect_;

		public void UnPack(StringArrayStream sa)
		{
		}
	}

	public const int TYPE_NONE = 0;

	public const int TYPE_BREAK_WOOD = 1;

	public const int TYPE_BREAK_ROCK = 2;

	public const int TYPE_DIG = 3;

	public const int TYPE_SLEEP = 4;

	public const int TYPE_GROW = 5;

	public const int TYPE_EAT = 6;

	public const int TYPE_HARVEST_UP = 7;

	public const int TYPE_CARRY = 8;

	public const int TYPE_HUNGRY = 9;

	public const int TYPE_MOVE_SEA = 10;

	public const int TYPE_RECYCLE = 11;

	public const int TYPE_MOVE_SKY = 12;

	public const int TYPE_MAPCHIP_CHANGE = 13;

	public const int TYPE_LV_LIMIT = 14;

	public const int TYPE_HIGH_SPEED_MEETING = 15;

	public const int TYPE_KAIRO_MAN = 16;

	public string name_;

	public int sort_;

	public int iconU_;

	public int iconV_;

	public int mainSeb_;

	public int searchPlace_;

	public int special_;

	public string explain_;

	public LvData[] lvData_;

	public sbyte find_;

	public sbyte new_;

	private int lv_;

	public int life_;

	public sbyte break_;

	public sbyte newDelete_;

	private const int HARVEST_ADD_SPEED = 0;

	private const int HARVEST_ADD_HARVEST = 1;

	private int[] harvestAddTmp_;

	public void UnPack(string s)
	{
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

	public int[] GetHarvestAdd()
	{
		return null;
	}

	public int[] GetHarvestAdd(int Lv)
	{
		return null;
	}

	public int GetHarvestSpeed()
	{
		return 0;
	}

	public int GetHarvestSpeed(int lv)
	{
		return 0;
	}

	public int GetHarvestSeb()
	{
		return 0;
	}

	public bool UseSubLife(int sub)
	{
		return false;
	}

	public int GetLifeRatio()
	{
		return 0;
	}

	public bool IsNotLife()
	{
		return false;
	}

	public int GetLifeMax()
	{
		return 0;
	}

	public void Find()
	{
	}

	public void LvUp()
	{
	}

	public int GetLv()
	{
		return 0;
	}

	public void SetLv(int lv)
	{
	}

	public void DrawIcon(Graphics g, int x, int y)
	{
	}

	public Vector GetLvupPoint()
	{
		return null;
	}

	public bool IsLvup()
	{
		return false;
	}

	public string GetAddLvName()
	{
		return null;
	}

	public string[] AddLvText()
	{
		return null;
	}

	public LvData GetLvData()
	{
		return null;
	}

	public int GetSearchEffectValue()
	{
		return 0;
	}
}
