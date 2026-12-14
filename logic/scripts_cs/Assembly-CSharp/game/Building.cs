using data;
using java.io;
using java.util;
using main;

namespace game;

public class Building
{
	private static AppData apdat_;

	public MapChip mapChip_;

	public int modelID_;

	public sbyte build_;

	public int buildTime_;

	public sbyte buildWorker_;

	public int humanHouseID_;

	public int workProgressNow_;

	public sbyte harvestIcon_;

	public sbyte reserveHarvest_;

	public short[] param_;

	public sbyte rebuild_;

	public sbyte rebuildOk_;

	public sbyte rebuildWait_;

	public sbyte height_;

	public int frame_;

	public Vector buildHistory_;

	public const int SHOP_HARVEST_MAX = 5;

	public Vector shopHarvest_;

	public const int GUEST_QUEUE_MAX = 5;

	public sbyte downGradeFrame_;

	private static int[][] tmpParamRankList;

	public Building()
	{
	}

	public Building(MapChip chip, ChipModel model, sbyte build)
	{
	}

	public bool IsBuild()
	{
		return false;
	}

	public int GetBuildFrame()
	{
		return 0;
	}

	public bool IsEmptyHouse()
	{
		return false;
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream var_in)
	{
	}

	public bool CheckHarvest()
	{
		return false;
	}

	public int GetBuildTimeMax()
	{
		return 0;
	}

	public int GetWorkProgressMax()
	{
		return 0;
	}

	public void AddWorkProgress(int add)
	{
	}

	public int GetWorkProgressRatio()
	{
		return 0;
	}

	public Human GetHouseHuman()
	{
		return null;
	}

	public int GetParam(int type)
	{
		return 0;
	}

	public int GetParamRank(int type)
	{
		return 0;
	}

	public int GetParamRatio(int type)
	{
		return 0;
	}

	public int GetGuestPrice()
	{
		return 0;
	}

	public int GetOneMonthCost()
	{
		return 0;
	}

	public ChipModel GetModel()
	{
		return null;
	}

	public ChipModel GetDestructModel()
	{
		return null;
	}

	public bool IsRebuild()
	{
		return false;
	}

	public bool IsShopChip()
	{
		return false;
	}

	public bool IsShopHarvestEmpty()
	{
		return false;
	}
}
