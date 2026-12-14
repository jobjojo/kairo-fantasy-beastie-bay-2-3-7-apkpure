using game;
using java.io;
using java.util;
using kairo.unity.ui;

namespace data;

public class Area : BaseData
{
	public string name_;

	public sbyte defHide_;

	public sbyte break_;

	public int cost_;

	public int defLv_;

	public int[] course_;

	public string beforeTxt_;

	public int beforeClient_;

	public string afterTxt_;

	public int afterClient_;

	public int clearFindChar_;

	public int[][] eventObj_;

	public sbyte lv_;

	public sbyte searchEnd_;

	public int islandIndex_;

	public sbyte new_;

	public int exp_;

	public sbyte forceBreak_;

	public sbyte hide_;

	public sbyte drawObject_;

	public sbyte perfect_;

	public const int LV_MAX = 99;

	public static Area UnPack(string s)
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

	public bool IsHide()
	{
		return false;
	}

	public Island GetIsLand()
	{
		return null;
	}

	public Vector GetOpenCourse()
	{
		return null;
	}

	public bool CheckSearchCourse(SearchCourse course)
	{
		return false;
	}

	public int GetRankLv()
	{
		return 0;
	}

	public bool IsClearCourse()
	{
		return false;
	}

	public static int GetLvExp(int Lv)
	{
		return 0;
	}

	public bool AddExp(int add)
	{
		return false;
	}

	private int GetExpLv()
	{
		return 0;
	}

	public int GetNextExp()
	{
		return 0;
	}

	public int GetNowExp()
	{
		return 0;
	}

	public int GetDepartureCost()
	{
		return 0;
	}

	public void DrawObject(Graphics g, int index, int x, int y, int frame)
	{
	}
}
