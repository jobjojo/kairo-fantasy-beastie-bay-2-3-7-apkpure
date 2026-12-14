using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Map
{
	private static AppData apdat_;

	public int id_;

	public const int CHIP_W = 60;

	public const int CHIP_H = 29;

	public const int SIZE_W = 60;

	public const int SIZE_H = 29;

	public const int STEP_X = 30;

	public const int STEP_Y = 15;

	public MapChip[][] mapchips_;

	public static int DEF_SIZE;

	public string saveName_;

	public Vector[] ports_;

	public Vector housePos_;

	public Vector buildPos_;

	public Vector tourPos_;

	public Vector areaParent_;

	public Vector enemyHousePos_;

	public Vector woodStockPos_;

	public Vector foodStockPos_;

	public Vector reseachHousePos_;

	public Vector noLimitAreaParent_;

	public Vector menuShop_;

	public Vector hotelPos_;

	public Vector lightChip_;

	public int viewX_;

	public int viewY_;

	public int viewW_;

	public int viewH_;

	public int mapBBoxX_;

	public int mapBBoxY_;

	public int mapBBoxW_;

	public int mapBBoxH_;

	public const int ONE_STEP_COST = 10;

	public static readonly int NORMAL_ONE_STEP_TIME;

	public const int C3TYPE_DEFAULT = 1;

	public const int C3TYPE_FORCE = 2;

	public const int C3TYPE_SEA = 4;

	public const int C3TYPE_SKY = 8;

	public const int C3TYPE_ROAD = 16;

	public const int C3TYPE_RAIL = 32;

	public const int C3TYPE_GUEST = 64;

	public int c3Type_;

	public int c3xi_;

	public int c3yi_;

	public bool c3PriorityIndoor_;

	private RouteNode[][] routeMap_;

	private RouteNode[] routeQueue_;

	private int routeQueueIndex_;

	private int routeQueueSize_;

	private int seaFrame_;

	private int seaAddFrame_;

	private int seaOldAddFrame_;

	private const int SEA_WAT = 60;

	public bool seaDrawUpdata_;

	public int curX_;

	public int curY_;

	private static readonly int[][] lightInfo;

	private int oldViewAreaX_;

	private int oldViewAreaY_;

	private int oldViewAreaW_;

	private int oldViewAreaH_;

	public int viewAreaX_;

	public int viewAreaY_;

	public int viewAreaW_;

	public int viewAreaH_;

	public int bboxX_;

	public int bboxY_;

	public int bboxW_;

	public int bboxH_;

	private static int[] getCellLocation_tmp;

	private int[] getRouteMap_tmp;

	private int[] getIsometricView_tmp;

	private static int[] getCellCenter_tmp;

	private static int[][] crossPoint2Tmp_;

	public static Map CreateMap(int index, bool createBuild)
	{
		return null;
	}

	private void LoadMap(int index, bool createBuild)
	{
	}

	public void UnPack(string dat, bool createBuild)
	{
	}

	public void Save(OutputStream os)
	{
	}

	public static Map Load(InputStream var_in)
	{
		return null;
	}

	public void Updata()
	{
	}

	public void UpdataMapInfo(bool sand)
	{
	}

	private void UpdatMapChipAddress()
	{
	}

	public MapChip GetNearHumanHouse(int x, int y)
	{
		return null;
	}

	public MapChip GetNearEnemyHouse(int x, int y)
	{
		return null;
	}

	public MapChip GetNearHouse(Vector v, int x, int y)
	{
		return null;
	}

	public Vector GetHouseChip(int modelType)
	{
		return null;
	}

	public void RegistZSort(int ofX, int ofY, MapChip cursor)
	{
	}

	public void DrawLight(Graphics g, int ofX, int ofY)
	{
	}

	private void DrawLight(Graphics g, int x, int y, int w, int h, bool closs)
	{
	}

	public void DrawOffScreen(Graphics g, int ofX, int ofY)
	{
	}

	public MapChip GetAryMapChip(int ax, int ay)
	{
		return null;
	}

	public MapChip GetAryMapChip(int ax, int ay, bool force)
	{
		return null;
	}

	public MapChip GetParentChip(MapChip chip)
	{
		return null;
	}

	public Vector GetAreChips(MapChip chip)
	{
		return null;
	}

	public void DrawArea(Graphics g, MapChip par, int ofX, int ofY)
	{
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
	}

	public void AdjustChip(bool sand)
	{
	}

	private void AdjustSand()
	{
	}

	private void AdjustRiver()
	{
	}

	private void AdjustRoad()
	{
	}

	private void AdjustRoadPattern(int type, int heightSub)
	{
	}

	public void SetDrawArea(int x, int y, int w, int h)
	{
	}

	public void InitDrawArea()
	{
	}

	public void Setup()
	{
	}

	private void UpdateMapChipView()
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

	public RouteNode[][] GetRouteMapDFS(int xi, int yi)
	{
		return null;
	}

	public RouteNode[][] GetRouteMapDFS(int xi, int yi, int max, RouteNode[][] nodeMap)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int type, int xi, int yi)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int type, int xi, int yi, int priorityDir)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2, bool force)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2, int priorityDir)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2, int priorityDir, bool force)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int type, int xi1, int yi1, int xi2, int yi2, int priorityDir, bool force, int[] goal)
	{
		return null;
	}

	private RouteNode[][] _getRouteMap(int xi1, int yi1, int xi2, int yi2, int priorityDir, int[] goal)
	{
		return null;
	}

	public bool CheckRange(int xi, int yi)
	{
		return false;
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

	public static int[][] GetCrossPoint(int x1, int y1, int x2, int y2)
	{
		return null;
	}

	public static int TransormTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public static int TransormTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public static int TransormIsometricViewX(int topX, int topY)
	{
		return 0;
	}

	public static int TransormIsometricViewY(int topX, int topY)
	{
		return 0;
	}

	public static int GetPreferenceDirection(int x, int y)
	{
		return 0;
	}

	public Vector GetCircleSea()
	{
		return null;
	}

	public MapChip GetNearPort(int type, int x, int y)
	{
		return null;
	}

	public MapChip GetNearCircleSea(int x, int y)
	{
		return null;
	}

	public MapChip GetNearAreaChip(Area area, int x, int y)
	{
		return null;
	}

	public MapChip GetAreaParent(Area area, bool noLimit)
	{
		return null;
	}

	public Vector ColParam(bool effect)
	{
		return null;
	}

	public void RebuildCheck(MapChip target)
	{
	}

	public void RebuildCheck(MapChip target, bool circle)
	{
	}

	private void RebuildCheckOne(MapChip chip)
	{
	}

	private void DownGradeCheck(MapChip chip)
	{
	}

	private bool CheckReBuild(MapChip chip, int srcModelID, int dstModelID)
	{
		return false;
	}

	public void SetWharfCurPos()
	{
	}

	public Vector GetOpenChips()
	{
		return null;
	}

	public void Dispose()
	{
	}
}
