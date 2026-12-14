using form;
using game;
using java.io;

namespace data;

public class FixEvent : BaseData
{
	public const int EV_SEARCH_FIRST_EAT = 0;

	public const int EV_SEARCH_NOT_FOOD = 1;

	public const int EV_BATTLE_DESTROY_TALK = 2;

	public const int EV_BATTLE_DESTROY_CASKET_THROW = 3;

	public const int EV_BATTLE_ESCAPE_TALK = 4;

	public const int EV_BATTLE_ESCAPE_CASKET_THROW = 5;

	public const int EV_SEARCH_ERR_TALK = 6;

	public const int EV_NOT_USE_ITEM = 7;

	public const int EV_USE_ITEM = 8;

	public const int EV_CAPTURE_TALK = 9;

	public const int EV_CAPTURE_NAME_CHANGE_TALK = 10;

	public const int EV_CAPTURE_LIMIT_OVER_TALK = 11;

	public const int EV_CAPTURE_NOT_FRIEND = 12;

	public const int EV_RESEARCH_RESULT = 13;

	public const int EV_RESEARCH_RESULT_TRUE = 14;

	public const int EV_RESEARCH_RESULT_FALSE = 15;

	public const int EV_BATTLE_EDIT_MEMBER_NOT_REMOVE = 16;

	public const int EV_BATTLE_EDIT_MEMBER_NOT_CHANGE = 17;

	public const int EV_BATTLE_EDIT_NO_SUB_MEMBER = 18;

	public const int EV_BATTLE_EDIT_NO_MAIN_MEMBER = 19;

	public const int EV_BATTLE_EDIT_ALL_DEAD = 20;

	public const int EV_BATTLE_EDIT_LAST_REMOVE = 21;

	public const int EV_AREA_SELECT_SUSPEND_THROW_CASKET = 22;

	public const int EV_AREA_SELECT_MAIN_ALL_DEAD = 23;

	public const int EV_AREA_SELECT_UNDER_COST = 24;

	public const int EV_FIRST_TALK = 25;

	public const int EV_BUILD_ENEMY_HOUSE = 26;

	public const int EV_REMOVE_HOUSE = 27;

	public const int EV_RESEARCH_HOUSE_OK = 28;

	public const int EV_BUILD_RESEARCH_HOUSE = 29;

	public const int EV_BREAK_RESEARCH_HOUSE = 30;

	public const int EV_FIND_PORT = 31;

	public const int EV_COMPLETE_SHIP = 32;

	public const int EV_REBUILD_OK = 33;

	public const int EV_SEA_ROAD_OPEN = 34;

	public const int EV_CAR_ROAD_OPEN_TALK = 35;

	public const int EV_CAR_ROAD_OPEN_OK = 36;

	public const int EV_TRAIN_ROAD_OPEN_TALK = 37;

	public const int EV_TRAIN_ROAD_OPEN_OK = 38;

	public const int EV_ENEMY_LIVE_HOUSE_1 = 39;

	public const int EV_ENEMY_LIVE_HOUSE_2 = 40;

	public const int EV_ENEMY_LIVE_HOUSE_3 = 41;

	public const int EV_ENEMY_LIVE_HOUSE_4 = 42;

	public const int EV_ENEMY_LIVE_HOUSE_5 = 43;

	public const int EV_ENEMY_NO_HOUSE_1 = 44;

	public const int EV_ENEMY_NO_HOUSE_2 = 45;

	public const int EV_ENEMY_NO_HOUSE_3 = 46;

	public const int EV_BUILD_GOLD_SHOP = 100;

	public const int EV_BUILD_ITEM_SHOP = 101;

	public const int EV_BUILD_GACHA_SHOP = 102;

	public const int EV_DESTRUCT_GACHA_SHOP = 103;

	public const int EV_DESTRUCT_GOLD_SHOP = 104;

	public const int EV_DESTRUCT_ITEM_SHOP = 105;

	public const int EV_RESIDENT_NO_HOME = 106;

	public const int EV_SHOP_GREETING = 107;

	public const int EV_SHOP_FIRST_GREETING = 108;

	public const int EV_SHOP_FIRST_END_TALK = 109;

	public const int EV_SHOP_END_TALK = 110;

	public const int EV_GOLD_SHOP_GREETING = 111;

	public const int EV_GOLD_SHOP_FIRST_GREETING = 112;

	public const int EV_GOLD_SHOP_FIRST_END_TALK = 113;

	public const int EV_GOLD_SHOP_END_TALK = 114;

	public const int EV_GACHA_SHOP_GREETING = 115;

	public const int EV_GACHA_SHOP_FIRST_GREETING = 116;

	public const int EV_GACHA_FIRST_END_TALK = 117;

	public const int EV_GACHA_END_TALK = 118;

	public const int EV_FIRST_BUILD_SELECT = 119;

	public const int EV_FIRST_BUILD_SELECT_HOUSE = 120;

	public const int EV_FIRST_BUILD_SELECT_ENEMY_HOUSE = 121;

	public const int EV_FIRST_BUILD_SELECT_SOIL = 122;

	public const int EV_FIRST_BUILD_SELECT_NATURE = 123;

	public const int EV_FIRST_BUILD_SELECT_WOOD_TREE = 124;

	public const int EV_FIRST_REBUILD_OK = 125;

	public const int EV_FIRST_DOWN_GRADE = 126;

	public const int EV_FITST_NIGHT = 127;

	public const int EV_FIRST_MONING = 128;

	public const int EV_FIRST_BUILD_SELECT_DYNAMO = 129;

	public const int EV_FIRST_MENU_SELECT_EQUIP = 130;

	public const int EV_FIRST_MENU_SELECT_BATTLE_MEMBAR = 131;

	public const int EV_FIRST_MENU_SELECT_FRIEND_LIST = 132;

	public const int EV_FIRST_MENU_SELECT_MASTER_LIST = 133;

	public const int EV_FIRST_MENU_SELECT_SURVIVAL = 134;

	public const int EV_FIRST_BREAK_SURVIVAL = 135;

	public const int EV_FIRST_MAIN_HEAL_DEAD = 136;

	public const int EV_FIRST_VISIT_GUEST = 137;

	public const int EV_FIRST_FRIEND_MOVE = 138;

	public const int EV_FIRST_TRUCK_BATTLE = 139;

	public const int EV_FIRST_MENU_SELECT_RESEARCH = 140;

	public const int EV_FIRST_SELECT_INVEST = 141;

	public const int EV_FIRST_DESTRUCT_CHIP = 142;

	public const int EV_ENDING_TALK_1 = 143;

	public const int EV_ENDING_HIGH_SCORE = 144;

	public const int EV_ENDING_LOW_SCORE = 145;

	public const int EV_ENDING_TALK_2 = 146;

	public const int EV_REBUILD_START = 147;

	public const int EV_FIRST_GOOD_BAY = 148;

	public const int EV_TO_MASTER = 149;

	public const int EV_MASTER_FULL = 150;

	public const int EV_IS_MASTER = 151;

	public const int EV_NATURE_REBUILD = 152;

	public const int EV_FIRST_PLAY_BONUS = 153;

	public const int EV_EQUAL_MASTER_PARAM = 154;

	public const int EV_WEPON_OVER = 155;

	public const int EV_GOOD_BAY_OK = 156;

	public const int EV_FIRST_BATTLE_EARLY_MORNING = 157;

	public const int EV_FIRST_BATTLE_EVENING = 158;

	public const int EV_FIRST_BATTLE_NIGHT = 159;

	public const int EV_FIRST_BATTLE_DAY_TIME = 160;

	public const int EV_FIRST_NOT_BREAK_STAR = 161;

	public const int EV_SET_DOJO = 162;

	public const int EV_HEAL_SPOT_ADD_TALK = 163;

	public const int EV_BREAK_STONE_ADD_TALK = 164;

	public const int EV_BREAK_WOOD_ADD_TALK = 165;

	public const int EV_BREAK_GLASS_ADD_TALK = 166;

	public const int EV_SHOVEL_ADD_TALK = 167;

	public const int EV_GROW_ADD_TALK = 168;

	public const int EV_HEAL_SPOT_CHINPAN = 169;

	public const int EV_BREAK_STONE_CHINPAN = 170;

	public const int EV_BREAK_WOOD_CHINPAN = 171;

	public const int EV_BREAK_GLASS_CHINPAN = 172;

	public const int EV_SHOVEL_CHINPAN = 173;

	public const int EV_GROW_CHINPAN = 174;

	public const int EV_GET_CARRY_OPEN_MENU = 175;

	public const int EV_GET_BALLOON_RESEARCH = 177;

	public const int EV_FIRST_AURA = 178;

	public const int EV_OTHER_ISLAND_TO_OTHER_ISLAND = 179;

	public const int EV_FIRST_SHOP_HARVEST = 180;

	public const int EV_FIRST_GET_TROPHY = 181;

	public const int EV_MAP_BATTLE_DESTROY_TALK = 182;

	public const int EV_MASTER_OK = 183;

	public const int EV_RETURN_ISLAND_CHECK = 184;

	public const int EV_FIRST_SELECT_SKILL = 185;

	public const int EV_TAKE_DATA_TALK = 186;

	public const int EV_SHOP_NEW_ITEM = 187;

	public const int EV_BUY_CAPTURE_EVENT_GROUP = 188;

	public const int EV_FIRST_GUEST_FAR = 189;

	public const int EV_FIRST_MARKET_SELECT = 190;

	public const int EV_FIRST_MARKET_HISTORY = 191;

	public const int EV_FIRST_SMITH_END = 192;

	public const int EV_BUY_AUTO_BATTLE = 193;

	public const int EV_FIRST_SELECT_AUTO_BATTLE = 194;

	public const int EV_FIRST_GROW_UP_SEASON = 195;

	public const int EV_OFF_ADVERT = 196;

	public const int EV_MEDAL_GET_OVER = 197;

	public const int EV_WELCOME_BACK = 198;

	public const int EV_MARKET_ITEM_SOLD_OUT = 199;

	public const int EV_NO_HARVEST = 522;

	public const int EV_CREATE_END_LV_LIMIT_BREAK_EVENT = 526;

	public const int EV_CREATE_END_MEETING_SKILL_EVENT = 529;

	public const int EV_CARRY_LVUP = 532;

	public const int EV_SHOP_HTTP_ERR = 533;

	public const int EV_FIRST_BUILD_ROAD = 534;

	public const int EV_FIRST_SELECT_AREA = 535;

	public const int EV_ORDER_NOW = 536;

	public const int EV_NO_RECIVE_ORDER_ITEM = 537;

	public const int EV_BUY_TAKE_DATA = 538;

	public static int[] liveHouseList;

	public static int[] noHouseList;

	public sbyte oneLimit_;

	public int[][] termScript_;

	public int[][] moveScript_;

	public int exeNum_;

	public const int EVENT_TYPE_TALK = 0;

	public const int EVENT_TYPE_DELAY = 1;

	public const int EVENT_TYPE_NEWS = 2;

	public const int EVENT_TYPE_AREA_OPEN = 3;

	public const int EVENT_TYPE_EV_MSG = 4;

	public const int EVENT_TYPE_COURSE_OPEN = 5;

	public const int EVENT_TYPE_RESEARCH = 6;

	public const int EVENT_TYPE_AREA_REMOVE = 7;

	public const int EVENT_TYPE_RELEASE_HIDE = 8;

	public const int EVENT_TYPE_RELEASE_SEA_HIDE = 9;

	public const int EVENT_TYPE_ISLAND_INVEST_OK = 10;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_GUEST = 11;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_MOVE = 12;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_SHIP_OK = 13;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_ROAD_OK = 14;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_CAR_LV_UP = 15;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_RAILROAL_OK = 16;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_TRAIN_LV_UP = 17;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_SKY_OK = 18;

	public const int EVENT_TYPE_ISLAND_INVEST_ADD_SKY_LV_UP = 19;

	public const int EVENT_TYPE_SHOP_LV_UP_EQUIP = 20;

	public const int EVENT_TYPE_SHOP_LV_UP_ITEM = 21;

	public const int EVENT_TYPE_SHOP_LV_UP_MAPCHIP = 22;

	public const int EVENT_TYPE_RESCUE_EVENT = 23;

	public const int EVENT_TYPE_AREA_LV_UP = 24;

	public const int EVENT_TYPE_GET_CHIP = 25;

	public const int EVENT_TYPE_GET_ITEM = 26;

	public const int EVENT_TYPE_GET_EQUIP = 27;

	public const int EVENT_TYPE_GET_POINT = 28;

	public const int EVENT_TYPE_GET_MONEY = 29;

	public const int TERM_AREA_CLEAR = 0;

	public const int TERM_ARRIVE_ISLAND = 1;

	public const int TERM_FOCUS_CAMERA = 2;

	public const int TERM_YEAR = 3;

	public const int TERM_MONTH = 4;

	public const int TERM_HOUR = 5;

	public const int TERM_MONEY = 6;

	public const int TERM_POINT = 7;

	public const int TERM_RESIDENT_ENEMY = 8;

	public const int TERM_MOVE_EVENT = 9;

	public const int TERM_HARD_MODE = 10;

	public const int TERM_ENEMY_ALL_LV = 11;

	public const int COMPARA_OVER_UP = 0;

	public const int COMPARA_OVER = 1;

	public const int COMPARA_UNDER = 2;

	public const int COMPARA_LESS = 3;

	public const int COMPARA_EQUAL = 4;

	public const int COMPARA_NOT_EQUAL = 5;

	public static FixEvent UnPack(string str)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public bool CheckEvent()
	{
		return false;
	}

	public bool ExeAutoEvent(bool exe)
	{
		return false;
	}

	public bool ExeAutoEvent(bool exe, bool term)
	{
		return false;
	}

	public bool StartEvent(int charType, int charIndex, string rep)
	{
		return false;
	}

	public bool ExeEvent()
	{
		return false;
	}

	public bool ExeEvent(string rep)
	{
		return false;
	}

	public bool ExeEvent(int charType, int charIndex, string rep)
	{
		return false;
	}

	public bool ExeTutorial(int charType, int charIndex, string rep)
	{
		return false;
	}

	public static SubForm ExeEvent(DelayEvent ev, bool delay)
	{
		return null;
	}

	private static bool Term(int[][] script)
	{
		return false;
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream stream)
	{
	}

	public static bool Comp(long num1, int sign, long num2)
	{
		return false;
	}
}
