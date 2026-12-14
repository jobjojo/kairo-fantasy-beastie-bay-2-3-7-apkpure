using java.util;
using kairo.unity.ui;

namespace data;

public class Harvest : BaseData
{
	public const int HARVEST_TYPE_FOOD = 0;

	public const int HARVEST_TYPE_WOOD = 1;

	public const int HARVEST_TYPE_ORE = 2;

	public const int HARVEST_FLAG_FOOD = 1;

	public const int HARVEST_FLAG_WOOD = 2;

	public const int HARVEST_FLAG_ORE = 4;

	private static string[] HARVEST_STR_LIST;

	private static int[] HARVEST_BIT_LIST;

	public string name_;

	public int u_;

	public int v_;

	public int[][] script_;

	public int price_;

	public int type_;

	public static Harvest UnPack(string s)
	{
		return null;
	}

	public bool BitCheck(int flag, int bit)
	{
		return false;
	}

	public int[][] GetHarvest(int index)
	{
		return null;
	}

	public void DrawIcon(Graphics g, int x, int y)
	{
	}

	public void DrawCenterIcon(Graphics g, int x, int y)
	{
	}

	public Vector GetHarvestInfo()
	{
		return null;
	}
}
