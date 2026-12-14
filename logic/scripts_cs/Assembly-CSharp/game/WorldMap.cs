using data;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class WorldMap
{
	private static AppData apdat_;

	public const int CHIP_W = 20;

	public const int CHIP_H = 9;

	public const int SIZE_W = 20;

	public const int SIZE_H = 9;

	public const int STEP_X = 10;

	public const int STEP_Y = 5;

	public WorldChip[][] mapchips_;

	public static readonly int[] heightList;

	public const int C3TYPE_DEFAULT = 1;

	public const int C3TYPE_FORCE = 2;

	public const int C3TYPE_SEA = 4;

	public const int C3TYPE_SKY = 8;

	public const int C3TYPE_ROAD = 16;

	public const int C3TYPE_RAIL = 32;

	public int c3Type_;

	public int c3xi_;

	public int c3yi_;

	public const int ONE_STEP_COST = 10;

	public int viewX_;

	public int viewY_;

	public int viewW_;

	public int viewH_;

	public int mapBBoxX_;

	public int mapBBoxY_;

	public int mapBBoxW_;

	public int mapBBoxH_;

	public Vector parentChips_;

	public Vector portChips_;

	public WorldChip homeIslandChip_;

	private static int[] getCellLocation_tmp;

	private int[] getIsometricView_tmp;

	private static int[] getCellCenter_tmp;

	private int[][][] routeMap_;

	private int[][] routeQueue_;

	private int routeQueueIndex_;

	private int routeQueueSize_;

	public void UnPack(string dat)
	{
	}

	public void Draw(Graphics g, int ofX, int ofY, WorldChip cursor, bool offscreen, bool parentArea)
	{
	}

	public void DrawAll(Graphics g, int ofX, int ofY)
	{
	}

	public void DrawIslandGroup(Graphics g, WorldChip par, int ofX, int ofY)
	{
	}

	public void UpdataMapInfo()
	{
	}

	public void UpdateMapChipView()
	{
	}

	public static int[] GetCellLocation(float x, float y)
	{
		return null;
	}

	public static int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public WorldChip GetAryMapChip(int ax, int ay)
	{
		return null;
	}

	public WorldChip GetParentChip(WorldChip chip)
	{
		return null;
	}

	public WorldChip GetParentChip(Island island)
	{
		return null;
	}

	public int[] GetPortPoint(Map map)
	{
		return null;
	}

	public int[] GetPortPoint(Island island)
	{
		return null;
	}

	public int[] GetPortPoint(int islandIndex)
	{
		return null;
	}

	public WorldChip GetPortChip(int islandIndex)
	{
		return null;
	}

	public static int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public static int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetIsometric(int xi, int yi)
	{
		return null;
	}

	public static int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public static int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public int[][][] GetRouteMap(int type, int xi, int yi)
	{
		return null;
	}

	public int[][][] GetRouteMap(int type, int xi, int yi, int priorityDir)
	{
		return null;
	}

	public int[][][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2)
	{
		return null;
	}

	public int[][][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2, bool force)
	{
		return null;
	}

	public int[][][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2, int priorityDir)
	{
		return null;
	}

	public int[][][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2, int priorityDir, bool force)
	{
		return null;
	}

	private int[][][] _getRouteMap(int xi1, int yi1, int xi2, int yi2, int priorityDir)
	{
		return null;
	}

	private int GetNodeCost(int x, int y, int[] from)
	{
		return 0;
	}

	public static int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y)
	{
		return null;
	}

	public static int[] GetNearNeighborNode(int[][][] nodeMap, int x, int y, int[] priority)
	{
		return null;
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
	}

	public Vector GetRoadChip(bool road)
	{
		return null;
	}

	public Vector GetIslandGroup(int island)
	{
		return null;
	}
}
