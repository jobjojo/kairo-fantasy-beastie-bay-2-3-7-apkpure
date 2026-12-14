using java.io;
using kairo.unity.ui;

namespace data;

public class Trophy : BaseData
{
	public const int TERM_CAPTURE_NUM = 0;

	public const int TERM_RESCUE_NUM = 1;

	public const int TERM_MONEY = 2;

	public const int TERM_GOLD = 3;

	public const int TERM_VISIT_NUM = 4;

	public const int TERM_TROPHY_NUM = 5;

	public const int TERM_SUBJUGATION_ENEMY = 6;

	public const int TERM_ISLAND_FRONTIER = 7;

	public const int TERM_ISLAND_ACHIEVE = 8;

	public const int TERM_FIND_EQUIP = 9;

	public const int TERM_FIND_CONSUMABLES = 10;

	public const int TERM_CHIP_CIVILIZATION = 11;

	public const int TERM_CHIP_SEE = 12;

	public const int TERM_CONQUEST_AREA_NUM = 13;

	public const int TERM_LV_DOWN_ENEMY = 14;

	public const int TERM_EVENT = 15;

	public const int TERM_GUEST_VISIT_NUM = 16;

	public string name_;

	public int u_;

	public int v_;

	public int[] term_;

	public string termText_;

	public int callEvent_;

	public int clearPoint_;

	public sbyte defFind_;

	public sbyte find_;

	public sbyte new_;

	private int clearTime_;

	public sbyte newDelete_;

	public static Trophy UnPack(string s)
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

	public void SetClearTime(int year, int month)
	{
	}

	public bool IsClear()
	{
		return false;
	}

	public int GetClearYear()
	{
		return 0;
	}

	public int GetClearMonth()
	{
		return 0;
	}

	public void Draw(Graphics g, int x, int y)
	{
	}

	public void Draw(Graphics g, int x, int y, bool force)
	{
	}

	public string GetExplainText()
	{
		return null;
	}

	public override bool CheckTerm()
	{
		return false;
	}
}
