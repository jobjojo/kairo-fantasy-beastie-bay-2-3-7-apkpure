using ext.util;
using java.io;
using kairo.unity.ui;

namespace data;

public class Research : BaseData
{
	public class ResearchInfo
	{
		public const int GET_SURVIVAL = 0;

		public const int GET_BUILD = 1;

		public const int GET_ITEM = 2;

		public const int GET_EQUIP = 3;

		public int cost_;

		public int[][] findScript_;

		public int event_;

		public string explain_;

		public void UnPack(StringArrayStream sa)
		{
		}
	}

	public string name_;

	public sbyte iconU_;

	public sbyte iconV_;

	public sbyte endBreak_;

	public sbyte notLvup_;

	public int addCost_;

	public ResearchInfo[] info_;

	public sbyte find_;

	public int end_;

	public int investPoint_;

	public int progressPoint_;

	public int totalAddCost_;

	public sbyte new_;

	public sbyte newDelete_;

	public const int CHECK_STATE_OK = 0;

	public const int CHECK_STATE_NOTFIND = 1;

	public const int CHECK_STATE_FIND_ALL_END = 2;

	public const int CHECK_STATE_EXE_NOW = 3;

	public const int CHECK_STATE_ALL_END = 4;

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

	public int CheckStart()
	{
		return 0;
	}

	public bool IsFind()
	{
		return false;
	}

	public bool IsExeNow()
	{
		return false;
	}

	public int GetProgressRatio()
	{
		return 0;
	}

	public int GetOneHourRatio()
	{
		return 0;
	}

	public int GetOneHourRatio(int point)
	{
		return 0;
	}

	public ResearchInfo GetInfoData()
	{
		return null;
	}

	public void DrawIcon(Graphics g, int x, int y)
	{
	}

	public bool OneHourProcess()
	{
		return false;
	}

	public ResearchInfo GetNowInfo()
	{
		return null;
	}

	public int GetCost()
	{
		return 0;
	}

	public void ResearchEnd()
	{
	}
}
