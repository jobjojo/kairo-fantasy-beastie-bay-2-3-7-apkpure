using java.io;
using kairo.unity.ui;

namespace data;

public class ChipModel : BaseData
{
	public const int TYPE_NATURE = 0;

	public const int TYPE_HOME = 1;

	public const int TYPE_HOTEL = 2;

	public const int TYPE_FARM = 3;

	public const int TYPE_SHOP = 4;

	public const int TYPE_TOUR = 5;

	public const int TYPE_ROAD = 6;

	public const int TYPE_BRIDGE = 7;

	public const int TYPE_ENEMY_HOUSE = 8;

	public const int TYPE_DYNAMO = 9;

	public const int TYPE_FOOD = 10;

	public const int TYPE_MATERIAL = 11;

	public const int TYPE_MINE = 12;

	public const int TYPE_RESEARCH = 13;

	public const int TYPE_WHARF = 14;

	public const int TYPE_HELIPORT = 15;

	public const int TYPE_BUSSTOP = 16;

	public const int TYPE_STATION = 17;

	public const int TYPE_HEIGHT = 18;

	public const int TYPE_BEACH = 19;

	public const int TYPE_SEA = 20;

	public const int TYPE_RIVER = 21;

	public const int TYPE_DOJO = 22;

	public const int TYPE_SETUBI = 23;

	public const int TYPE_FRUIT_TREE = 24;

	public const int TYPE_WOOT_TREE = 25;

	public const int TYPE_SOIL = 26;

	public const int TYPE_RAIL_ROAD = 27;

	public const int TYPE_PAVED_ROAD = 28;

	public const int TYPE_GACHA_SHOP = 29;

	public const int TYPE_GOLD_SHOP = 30;

	public const int TYPE_ITEM_SHOP = 31;

	public const int TYPE_BUID_BRIDGE = 32;

	public const int TYPE_PIRATE_SHIP = 33;

	public const int TYPE_PERFECT_BLUE = 34;

	public const int TYPE_MATERIAL_2 = 35;

	public const int TYPE_FOOD_2 = 36;

	public string name_;

	public sbyte menuTypeID_;

	public int sortID_;

	private sbyte type_;

	public sbyte heightType_;

	public int seb_;

	public int walkCost_;

	public sbyte typeIcon_;

	public sbyte removeChip_;

	public int buildInfo_;

	public int buildPlace_;

	public int firstGet_;

	public int noNumLimit_;

	public int buildCost_;

	public int buildTime_;

	public int harvestTime_;

	public int useSurvivalItem_;

	public int[][] harvest_;

	public short[] param_;

	public sbyte inHide_;

	public sbyte circleEffect_;

	public sbyte guestBuilding_;

	public int guestPrice_;

	public int maintenanceCost_;

	public int shopRank_;

	public int shopBuyPrice_;

	public int shopSalePrice_;

	public string explain_;

	public int houseHealPow_;

	public int houseAddWorkPow_;

	public int houseGrade_;

	public int findEvMsg_;

	public sbyte new_;

	public sbyte find_;

	public int num_;

	public static int SEA_INDEX;

	public sbyte newDelete_;

	public static int[] heightList;

	public const int VEHICLE_PORT_NONE = 0;

	public const int VEHICLE_PORT_WHARF = 1;

	public const int VEHICLE_PORT_HELIPORT = 2;

	public const int VEHICLE_PORT_BUSSTOP = 3;

	public const int VEHICLE_PORT_STATION = 4;

	public const int VEHICLE_PORT_END = 5;

	public const int BUILD_TYPE_BUILD = 0;

	public const int BUILD_TYPE_PLANT = 1;

	public const int PARAM_CIVILIZATION = 0;

	public const int PARAM_AT_HOME = 1;

	public const int PARAM_ENERGY = 2;

	public const int PARAM_SEE = 3;

	public const int PARAM_END = 4;

	public const int REPLACE_COST = 20;

	public const int BUILD_INFO_BUILD_OK = 1;

	public const int BUILD_INFO_REMOVE = 2;

	public const int BUILD_PLACE_BEACH = 1;

	public const int BUILD_PLACE_SEA = 2;

	public const int BUILD_PLACE_RIVER = 4;

	public const int BUILD_PLACE_BUILD = 8;

	public const int CATEGORY_BUILD = 0;

	public const int CATEGORY_NATURE = 1;

	public const int CATEGORY_CARD = 2;

	public const int CATEGORY_END = 3;

	public static string[] CATEGORY_STR;

	public static int GetDepthHeight(int height)
	{
		return 0;
	}

	public static ChipModel UnPack(string str)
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

	public void Add(int num)
	{
	}

	public void Draw(Graphics g, int ofx, int ofy)
	{
	}

	public void Draw(Graphics g, int x, int y, int frame)
	{
	}

	public void DrawType(Graphics g, int x, int y)
	{
	}

	public void DrawBuildIcon(Graphics g, int x, int y)
	{
	}

	public bool BitCheck(int flag, int bit)
	{
		return false;
	}

	public bool CheckType(int type)
	{
		return false;
	}

	public bool CheckOriginalType(int type)
	{
		return false;
	}

	public int GetOriginalType()
	{
		return 0;
	}

	public bool IsHouseChip()
	{
		return false;
	}

	public bool IsHarvest()
	{
		return false;
	}

	public int GetHarvestReserve()
	{
		return 0;
	}

	public int GetHarvest(int index)
	{
		return 0;
	}

	public int[] GetHarvestList()
	{
		return null;
	}

	public void DrawHarvestIcon(Graphics g, int index, int x, int y)
	{
	}

	public int GetVehiclePort()
	{
		return 0;
	}

	public int GetBuildType()
	{
		return 0;
	}

	public bool CheckBuildInfo(int bit)
	{
		return false;
	}

	public bool CheckBuildPlace(int bit)
	{
		return false;
	}

	public int Category()
	{
		return 0;
	}

	public bool IsShop()
	{
		return false;
	}

	public bool IsExHarvestChip()
	{
		return false;
	}

	public bool IsNoAnimeModel()
	{
		return false;
	}

	public bool IsMenuShopChip()
	{
		return false;
	}
}
