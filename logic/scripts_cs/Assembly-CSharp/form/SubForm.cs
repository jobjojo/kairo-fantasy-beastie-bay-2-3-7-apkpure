using System.Collections.Generic;
using data;
using game;
using java.lang;
using java.util;
using kairo.unity.graphics;
using kairo.unity.surface;
using kairo.unity.ui;
using market;
using news;

namespace form;

public class SubForm : MyFormBase, JRunnable
{
	public enum GET_COIN_TYPE
	{
		IN_GAME = 0,
		COMMUNICATION = 1,
		PURCHASE = 2,
		START_UP = 3,
		EXPIRED = 4,
		TAPJOY = 5,
		KAIRO_CLUB = 6,
		SUPPORT = 7,
		MAX = 8
	}

	private class MarketText
	{
		public static string[][] texts;

		public static string GetText(int index)
		{
			return null;
		}
	}

	public const int EXCHANGE_COIN_UPPER_LIMIT = 1000;

	public const int MONEY_BY_ONE_COIN = 100;

	public const int FOOD_BY_ONE_COIN = 3;

	public const int WOOD_BY_ONE_COIN = 3;

	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_MAIN_MENU = 2;

	public const int TYPE_SYSTEM_MENU = 3;

	public const int TYPE_EVENT = 4;

	public const int TYPE_CONFIG = 5;

	public const int TYPE_MANUAL = 6;

	public const int TYPE_SAVE = 7;

	public const int TYPE_NEWS = 8;

	public const int TYPE_WAIT = 9;

	public const int TYPE_CLEARPOINT = 10;

	public const int TYPE_ENDING = 11;

	public const int TYPE_NO_MYMENU = 12;

	public const int TYPE_SAVE_MENU = 13;

	public const int TYPE_NEWGAME = 14;

	public const int TYPE_BUILD = 16;

	public const int TYPE_DEVELOP = 17;

	public const int TYPE_ENEMY_MENU = 18;

	public const int TYPE_BATTLE_EDIT = 19;

	public const int TYPE_ENEMY_LIST = 21;

	public const int TYPE_AREA_SELECT = 22;

	public const int TYPE_ITEM_LIST = 23;

	public const int TYPE_SURVIVAL_LV_UP = 24;

	public const int TYPE_ITEM_LIST_USE_ITEM = 25;

	public const int TYPE_ITEM_CREATE = 26;

	public const int TYPE_BATTLE_EDIT_CHANGE_MENU = 27;

	public const int TYPE_DEPARTURE_EVENT = 28;

	public const int TYPE_PLAY_BONUS = 29;

	public const int TYPE_GOLD_GET_DIALOG = 30;

	public const int TYPE_ITEM_LIST_EQUIP_MENU = 31;

	public const int TYPE_COMP_EQUIP = 32;

	public const int TYPE_ENEMY_STATE = 33;

	public const int TYPE_EQUIP_LIST = 34;

	public const int TYPE_CAPTURE_EVENT = 35;

	public const int TYPE_NEW_FRIEND = 36;

	public const int TYPE_ENEMY_GOOD_BAY = 37;

	public const int TYPE_SKILL_LIST = 38;

	public const int TYPE_RESEARCH_END = 39;

	public const int TYPE_SEARCH_END = 40;

	public const int TYPE_PICTURE_BOOK = 41;

	public const int TYPE_INFO_MENU = 42;

	public const int TYPE_GACHA = 43;

	public const int TYPE_BREAK_AREA = 44;

	public const int TYPE_FIND_AREA = 45;

	public const int TYPE_ISLAND_INFO = 46;

	public const int TYPE_INVEST_ISLAND = 47;

	public const int TYPE_ACTION_MENU = 48;

	public const int TYPE_ITEM_MENU = 49;

	public const int TYPE_ARRIVE_ISLAND = 50;

	public const int TYPE_ITEM_SHOP = 51;

	public const int TYPE_GOLD_SHOP = 52;

	public const int TYPE_CHIP_INFO = 53;

	public const int TYPE_OPEN_ROAD = 54;

	public const int TYPE_GAME_EVENT = 55;

	public const int TYPE_VIEW_CHANGE = 56;

	public const int TYPE_FIND_ISLAND = 57;

	public const int TYPE_ISLAND_ALL_CLEAR = 58;

	public const int TYPE_TROPHY = 59;

	public const int TYPE_MONEY_TABLE = 60;

	public const int TYPE_MY_ISLAND_INFO = 61;

	public const int TYPE_REBUILD_PICTURE_BOOK = 62;

	public const int TYPE_MASTER_LIST = 63;

	public const int TYPE_MASTER_MENU = 64;

	public const int TYPE_MASTER_HOUSE = 65;

	public const int TYPE_SHOW_RESERVE_CASKET = 66;

	public const int TYPE_CHECK_MARKET_LIST = 67;

	public const int TYPE_SMITH_EQUIP = 68;

	public const int TYPE_BATTLE_WIN = 69;

	public const int TYPE_OPERATIONS = 70;

	public const int TYPE_LINEUP = 71;

	public const int TYPE_MARKET_NOTES = 72;

	public const int TYPE_USER_SEND = 73;

	public const int TYPE_PASS_DECODE = 74;

	public const int TYPE_RECOVERY_RECEIVE = 75;

	public const int TYPE_HTTP_CONNECT_ERR = 76;

	public const int TYPE_REVIEW = 77;

	public const int TYPE_POINT_CHECK_DIALOG = 78;

	public const int TYPE_RECEIVED_MARKET = 79;

	public const int TYPE_TOTAL_RANK = 80;

	public const int TYPE_AD_OFF_SHOP = 81;

	public const int TYPE_VEHICLE_SELECT = 82;

	public const int TYPE_INSTALL_BONUS = 83;

	public const int TYPE_USER_AGREEMENT = 84;

	public const int TYPE_BONUS_OLDPURCHASE = 85;

	public const int TYPE_GOTO_EXCHANGE_MONEY = 86;

	public const int TYPE_HIGH_SCORE = 87;

	public int type_;

	private static readonly int[][] configData_;

	private const int MENU_SYSTEM = 0;

	private const int MENU_SAVE = 1;

	private const int MENU_CONFIG = 2;

	private const int MENU_TUTORIAL = 3;

	private const int MENU_RANKING = 4;

	private const int MENU_EXIT = 5;

	private const int MENU_CONTINUE = 6;

	private const int MENU_NEWGAME = 7;

	private const int MENU_DELETE = 8;

	private const int MENU_TITLE = 9;

	private const int MAIN_MENU_BUILD = 10;

	private const int MAIN_MENU_ENEMY = 11;

	private const int MAIN_MENU_ACTION = 12;

	private const int MAIN_MENU_ITEM = 13;

	private const int MAIN_MENU_INFO = 14;

	private const int MENU_BATTLE_EDIT = 15;

	private const int MENU_ENEMY_LIST = 16;

	private const int MENU_TEACHER_LIST = 17;

	private const int MENU_GOOD_BYE = 18;

	private const int MENU_RESEARCH = 19;

	private const int MENU_EQUIP_SHOP = 20;

	private const int MENU_GACHA = 21;

	private const int MENU_GOLD_SHOP = 22;

	private const int MENU_ITEM_SUB_EUIP = 23;

	private const int MENU_ITEM_SUB_ITEM = 24;

	private const int MENU_ITEM_SUB_SURVIVAL = 25;

	private const int MENU_ISLAND_INFO = 26;

	private const int MENU_INCOME_INFO = 27;

	private const int MENU_ENEMY_PICTURE_BOOK = 28;

	private const int MENU_REBUILD_PICTURE_BOOK = 29;

	private const int MENU_TROPHY = 30;

	private const int MENU_USE = 31;

	private const int MENU_CREATE = 32;

	private const int MENU_CHANGE = 33;

	private const int MENU_STATE = 34;

	private const int MENU_CHANGE_EQUIP = 35;

	private const int MENU_GOUSEI = 36;

	private const int MENU_EQUIP = 37;

	private const int MENU_IS_MASTER = 38;

	private const int MENU_PASSWORD = 39;

	private const int MENU_MASTER_GOOD_BAY = 40;

	private const int MENU_MARKET_HISTORY = 41;

	private const int MENU_OPERATIONS = 42;

	private const int MENU_BATTLE_IN = 43;

	private const int MENU_REVIEW = 44;

	private const int MENU_BONUS = 45;

	private const int MENU_KAIRO_CLUB = 46;

	private static readonly string[] MENU_STR;

	public static string[] GET_COIN_TYPE_STR;

	public const string BUTTONSTR_HAI_IIE = "はい\tいいえ";

	private int scrollMaximum_;

	private int scrollValue_;

	public bool untilActiveHide_;

	private int select_;

	private static int mainMenuSelect_;

	private int[] qselect_;

	private int x_;

	private int y_;

	private int loopCounter_;

	private int frame_;

	private int frame2_;

	private TextLayout textLay_;

	private int[][] menus_;

	private string[] selectButtons_;

	public int value1_;

	public int value2_;

	public int value3_;

	public int value4_;

	public int mode_;

	public int errLine_;

	public string text_;

	public string[] textAry_;

	private int textIdx_;

	private int pagesNum_;

	public int page_;

	public int humanCharaIndex_;

	public int oldSelect_;

	public bool saveAuto_;

	internal SubForm dialogExchangeMoney_;

	private int processStep_;

	private int select2_;

	private int createNum_;

	public int focus_;

	private int tmpStep_;

	private int selectX_;

	private int selectY_;

	private string newsHeadLine_;

	private bool bDrawGameOffscreen_;

	public static int WINDOW_OFFSET_Y;

	public static int SCREEN_WIDTH;

	public static int SCREEN_HEIGHT;

	private string talkArg_;

	private int talkType_;

	private int nextIndex_;

	public int buildFrame_;

	public int workerFrame_;

	public int[] list1_;

	public int[] list2_;

	public int[][] qlist1_;

	public int[] tabs_;

	public int tab_;

	public Vector ary1_;

	public Vector ary2_;

	public Vector ary3_;

	public Vector backup_;

	public Vector[] qary1_;

	public bool[] selectList_;

	public MapChip chip_;

	public WorldChip wChip_;

	public Consumables consItem_;

	public Equip equipItem_;

	public Enemy targetEnemy_;

	public int needCoin_;

	public long needMoney_;

	public Player.POINT needPointType_;

	public const int EVENT_HAPPY = 0;

	public const int EVENT_BACK_PLAIN = 2;

	public const int EVENT_END = 3;

	private int[] eventAnim_;

	private int eventType_;

	private string eventText_;

	private int jingle_;

	private ResourceManager resEvent_;

	public const int GETITEM_ITEM = 0;

	private int saveState_;

	private const int NEWS_LINES = 6;

	private const int POINT_MONEY = 0;

	private const int POINT_COIN = 1;

	private const int POINT_CONTEST = 2;

	private const int POINT_RANKING = 3;

	private const int POINT_INGREDIENT = 4;

	private const int POINT_TOTAL1 = 5;

	private const int POINT_FACILITY = 6;

	private const int POINT_RECIPE = 7;

	private const int POINT_CUSTOMER = 8;

	private const int POINT_VISITOR = 9;

	private const int POINT_TOTAL2 = 10;

	private const int POINT_END = 11;

	private string[] edItems_;

	private long[] edPoints_;

	private long[] edEffectPoints_;

	private Offscreen imgGameScreenFindArea_;

	private static readonly int[] POINT_ADD;

	private static readonly int[] POINT_MUL;

	private static readonly string[] POINT_STR;

	private static readonly int[] POINT_PAGE;

	private static readonly int[] POINT_LINES;

	private const int BCATEGORY_ENVIRONMENT = 0;

	private const int BCATEGORY_WORKSHOP = 1;

	private const int BCATEGORY_SIGHTSEEING = 2;

	private const int BCATEGORY_END = 3;

	private int buildCategory_;

	private int[][][] buildList_;

	public int dialogId_;

	public int arg1_;

	public int arg2_;

	public int arg3_;

	public int wait_;

	public int waitArg_;

	private bool oldMapIsHome;

	private NewsBanner newsBanner_;

	private const int RESEARCH_STEP_MAIN_SELECT = 0;

	private const int RESEARCH_STEP_CONTENTS = 1;

	private const int RESEARCH_STEP_NUM_INPUT = 2;

	private const int RESEARCH_STEP_START = 3;

	private int researchNumInputLR_;

	private const int RESEARCH_SHOW_MAX = 6;

	private int pressTime_;

	private const int ITEM_LIST_TYPE_EQUIP = 0;

	private const int ITEM_LIST_TYPE_ITEM = 1;

	private const int ITEM_LIST_TYPE_SURVIVAL = 2;

	private const int ITEM_LIST_SCROLL_MAX = 6;

	private const int ITEM_LIST_STEP_MAIN_SELECT = 0;

	private const int ITEM_LIST_STEP_SURVIVAL_SELECT = 1;

	private const int ITEM_LIST_STEP_CREATE_ITEM = 2;

	private const int ITEM_LIST_STEP_COMP_EQUIP = 3;

	private Survival lvupSurvival_;

	private Consumables createCons_;

	private Equip compEquip_;

	private const int ENEMY_LIST_MAIN_SELECT = 0;

	private const int ENEMY_LIST_USE_ITEM = 1;

	private const int ENEMY_LIST_EQUIP_CHECK = 2;

	private const int ENEMY_LIST_MODE_USE_ITEM = -1;

	private const int ENEMY_LIST_MODE_BATTLE_EDIT = -2;

	private const int ENEMY_LIST_MODE_EQUIP = -3;

	private const int ENEMY_LIST_MODE_STATE = -4;

	private const int ENEMY_LIST_PAGE_HP_MP = 0;

	private const int ENEMY_LIST_PAGE_PARAM = 1;

	private const int ENEMY_LIST_PAGE_SLOT = 2;

	private const int ENEMY_LIST_PAGE_EQUIP = 3;

	private const int ENEMY_LIST_PAGE_OTHER = 4;

	private const int ENEMY_LIST_PAGE_END = 5;

	private const int BATTLE_EDIT_MAIN_SELECT = 0;

	private const int BATTLE_EDIT_CHANGE_MENU = 1;

	private const int BATTLE_EDIT_CHANGE_WINDOW = 2;

	private const int BATTLE_EDIT_CHANGE_MAIN = 3;

	public const int BATTLE_EDIT_MODE_ALL = 0;

	public const int BATTLE_EDIT_MODE_BATTLE = 1;

	public const int BATTLE_EDIT_MODE_SEARCH = 2;

	private const int AREA_SELECT_STEP_MAIN = 0;

	private const int AREA_SELECT_STEP_COURSE = 1;

	private const int AREA_SELECT_STEP_GO = 2;

	private const int AREA_SELECT_STEP_GO_FINAL = 3;

	public const int GOLD_GET_MODE_PLAY_BONUS = 0;

	public const int GOLD_GET_MODE_INSTALL_BONUS = 1;

	private const int ENEMY_STATE_PAGE_STATE = 0;

	private const int ENEMY_STATE_PAGE_EQUIP = 1;

	private const int ENEMY_STATE_PAGE_SKILL = 2;

	private const int ENEMY_STATE_PAGE_AREA = 3;

	private const int ENEMY_STATE_PAGE_ALL = 4;

	private const int ENEMY_STATE_MODE_NORMAL = 0;

	private const int ENEMY_STATE_MODE_BATTLE = 1;

	private const int ENEMY_GOOD_BAY_MODE_DIALOG = 0;

	private const int ENEMY_GOOD_BAY_MODE_DEL = 1;

	private const int EQUIP_LIST_SELECT = 0;

	private const int EQUIP_LIST_RESULT = 1;

	private const int CAPTURE_EVENT_STEP_FIRST_TALK = 0;

	private const int CAPTURE_EVENT_STEP_FRIEND_CHECK = 1;

	private const int CAPTURE_EVENT_STEP_NAME_CHANGE = 2;

	private const int CAPTURE_EVENT_STEP_EVENT = 3;

	internal Research research_;

	private const int RESEARCH_END_STEP_REPORT = 0;

	private const int RESEARCH_END_STEP_LIST_CHECK = 1;

	private const int RESEARCH_END_STEP_LIST = 2;

	public bool takeData_;

	private const int SEARCH_END_STEP_END_TITLE = 0;

	private const int SEARCH_END_STEP_WINDOW_OPEN = 1;

	private const int SEARCH_END_STEP_BAR_OPEN = 2;

	private const int SEARCH_END_STEP_STR_OPEN = 3;

	private const int SEARCH_END_STEP_FIRST_PERFECT = 4;

	private const int SEARCH_END_STEP_CASKET_CHECK = 5;

	private const int SEARCH_END_STEP_AREA_CHECK = 6;

	private const int SEARCH_END_STEP_ACHIEVE = 7;

	private const int SEARCH_END_STEP_END = 8;

	private const int SEARCH_END_STEP_NEXT_CHECK = 9;

	private SearchCourse endCourse_;

	private int charPos_;

	private int achievePoint_;

	private int getGoldNum_;

	private sbyte perfectFirstGet_;

	private const int PICTURE_BOOK_LIST = 0;

	private const int PICTURE_BOOK_DETAILS = 1;

	private const int GACHA_STEP_GREETING = 0;

	private const int GACHA_STEP_COURSE_SELECT = 1;

	private const int GACHA_STEP_CURTAIN_OPEN = 2;

	private const int GACHA_STEP_ITEM_SELECT = 3;

	private const int GACHA_STEP_RESULT = 4;

	private int[] GACHA_COST;

	private const int BREAK_AREA_STEP_CHANGE_MAP_FADE_IN = -2;

	private const int BREAK_AREA_STEP_CHANGE_MAP_FADE_OUT = -1;

	private const int BREAK_AREA_STEP_MOVE_CAMERA = 0;

	private const int BREAK_AREA_STEP_ALPHA_ANIME = 1;

	private const int BREAK_AREA_STEP_END = 2;

	private const int BREAK_AREA_STEP_RETURN_SCALE = 3;

	private Area breakArea_;

	private int scaleFrame_;

	private const int FIND_AREA_STEP_CHANGE_MAP_FADE_IN = -2;

	private const int FIND_AREA_STEP_CHANGE_MAP_FADE_OUT = -1;

	private const int FIND_AREA_STEP_MOVE_CAMERA = 0;

	private const int FIND_AREA_STEP_FALL_CHIP = 1;

	private const int FIND_AREA_STEP_CHIP_FLASH = 2;

	private const int FIND_AREA_STEP_EVENT_CHAR = 3;

	private const int FIND_AREA_STEP_RISE_TITLE = 4;

	private const int FIND_AREA_STEP_END_FADE_IN = 5;

	private const int FIND_AREA_STEP_END_FADE_OUT = 6;

	private const int FIND_AREA_STEP_RETURN_SCALE = 7;

	private int reserveMapType_;

	private int fadeFrame_;

	private int oldCurrentMapIndex_;

	private int orgScale_;

	private const int ISLAND_INFO_STEP_SELECT = 0;

	private const int ISLAND_INFO_STEP_INVEST_SELECT = 1;

	private const int ISLAND_INFO_STEP_GO_ISLAND = 2;

	private const int COLOSSEUM_COST = 2;

	private const int INVEST_ISLAND_STEP_HELI_DOWN = 0;

	private const int INVEST_ISLAND_STEP_OPERATOR = 1;

	private const int ARRIVE_ISLAND_FADE_IN = 0;

	private const int ARRIVE_ISLAND_OPEN = 1;

	private const int ARRIVE_ISLAND_TITLE = 2;

	private const int ARRIVE_ISLAND_END = 3;

	private Island island_;

	private const int ITEM_SHOP_GREETING = 0;

	private const int ITEM_SHOP_STEP_MODE_SELECT = 1;

	private const int ITEM_SHOP_STEP_SHOPPING = 2;

	private const int ITEM_SHOP_STEP_SMITH = 3;

	private const int ITEM_SHOP_MODE_BUY = 0;

	private const int ITEM_SHOP_MODE_SALE = 1;

	private const int ITEM_SHOP_MODE_SMITH = 2;

	private const int ITEM_SHOP_SHOW_MAX = 6;

	private Dictionary<Player.POINT, string> POINT_NAMES;

	private const int GOLD_SHOP_GET_LIST = 0;

	private const int GOLD_SHOP_GREETING = 1;

	private const int GOLD_SHOP_BUY = 2;

	private const int GOLD_SHOP_MARKET_CHECK = 3;

	private const int GOLD_SHOP_GO_MARKET = 4;

	private const int GOLD_SHOP_MARKET_NOTES = 5;

	private int oldBuyNum_;

	private bool downloadResult_;

	private bool checkList_;

	private static bool checkOrderTalk_;

	private const int CHIP_INFO_STEP_INFO = 0;

	private const int CHIP_INFO_STEP_REBUILD = 1;

	private const int CHIP_INFO_STEP_REBUILD_DECIDE = 2;

	private const int OPEN_ROAD_STEP_FADE_IN = 0;

	private const int OPEN_ROAD_STEP_FADE_OUT = 1;

	private const int OPEN_ROAD_STEP_CAMERA = 2;

	private const int OPEN_ROAD_STEP_FALL_CHIP = 3;

	public const int OPEN_ROAD_TYPE_CAR = 0;

	public const int OPEN_ROAD_TYPE_TRAIN = 1;

	public const int GAME_EVENT_MODE_RESUCUE = 0;

	public const int GAME_EVENT_MODE_OPEN_ROAD = 1;

	public const int GAME_EVENT_MODE_OPEN_RAIL_ROAD = 2;

	public const int GAME_EVENT_MODE_OPEN_SKY_ROAD = 3;

	public const int GAME_EVENT_MODE_FIND_GUEST = 4;

	public const int GAME_EVENT_MODE_FIND_CHIP = 5;

	public const int GAME_EVENT_MODE_GET_EVENT = 6;

	public const int GAME_EVENT_MODE_GET_MONEY = 7;

	public const int GAME_EVENT_MODE_VEHICLE_LVUP = 8;

	private int eventID_;

	private const int VIEW_CHANGE_STEP_CHECK_RETURN = -1;

	private const int VIEW_CHANGE_STEP_FADE_IN = 0;

	private const int VIEW_CHANGE_STEP_FADE_OUT = 1;

	private const int VIEW_CHANGE_STEP_MOVE_CAMERA = 2;

	private const int VIEW_CHANGE_RETURN_HOME = 0;

	private const int VIEW_CHANGE_SEARCH_ISLAND = 1;

	private const int VIEW_CHANGE_MOVE_CAMERA = 2;

	private const int FIND_ISLAND_STEP_FADE_IN = 0;

	private const int FIND_ISLAND_STEP_FADE_OUT = 1;

	private const int FIND_ISLAND_ZOOM = 2;

	private const int FIND_ISLAND_OPEN = 3;

	private const int FIND_ISLAND_RISE = 4;

	private const int FIND_ISLAND_TITLE = 5;

	private static int[] shakeListX;

	private static int[] shakeListY;

	private const int REBUILD_PICTURE_BOOK_STEP_LIST = 0;

	private const int REBUILD_PICTURE_BOOK_STEP_DETAIL = 1;

	private const int REBUILD_OPEN_COST = 5;

	public const int MASTER_LIST_MODE_LIST = 0;

	public const int MASTER_LIST_MODE_SELECT = 1;

	private const int CLEAR_POINT_STEP_FIRST_TALK = 0;

	private const int CLEAR_POINT_STEP_WINDOW_OPEN = 1;

	private const int CLEAR_POINT_STEP_INTODUCTION = 2;

	private const int CLEAR_POINT_STEP_INTODUCTION_2 = 3;

	private const int CLEAR_POINT_STEP_BAR_OPEN = 4;

	private const int CLEAT_POINT_STEP_POINT_COL = 5;

	private const int CLEAT_POINT_STEP_TOTAL_POINT = 6;

	private const int CLEAR_POINT_STEP_END = 7;

	private bool intro_;

	private long[] clearPoint_;

	private long totalPoint_;

	private const int CHECK_MARKET_LIST_STEP_CONNECT = 0;

	private const int CHECK_MARKET_LIST_STEP_LIST = 1;

	private const int CHECK_MARKET_LIST_STEP_REFLECTION = 2;

	private JThread th_;

	private Vector[] marketResult_;

	private BattleCommand command_;

	private const int OPERATIONS_STEP_DIALOG = 0;

	private const int OPERATIONS_STEP_MAIN_SELECT = 1;

	private const int OPERATIONS_STEP_SELECT_OPERATION = 2;

	private const int USER_SEND_STEP_SELECT = 0;

	private const int USER_SEND_STEP_DATA_SEND = 1;

	private const int USER_SEND_STEP_MAIL = 2;

	private string sendName_;

	private string sendAsk_;

	private bool sendState_;

	private int sendStep_;

	private int sendErrCode_;

	private string passWord_;

	private string passDecode_;

	private const int RECOVERY_RECEIVE_STEP_ASK = 0;

	private const int RECOVERY_RECEIVE_STEP_CHECK = 1;

	private const int RECOVERY_RECEIVE_STEP_OVERWRITE = 2;

	private byte[] receiveData_;

	private static bool httpConnectErrFirst_;

	internal static readonly int CONFIG_QUALITY;

	internal static readonly int CONFIG_SPEED;

	internal static readonly int CONFIG_BGM;

	internal static readonly int CONFIG_SE;

	internal static readonly int CONFIG_ORIENTATION;

	internal static readonly string[] CONFIG_NAMES;

	internal static readonly string[][] CONFIG_VALUE_NAMES;

	internal static readonly int[] CONFIG_VALUES;

	internal static readonly bool[] CONFIG_VALUE_REVERSE;

	internal static readonly int[] CONFIG_VALUE_MAX;

	private MarketConvert.MarketConvertData marketItem_;

	private const int TOTAL_RANK_STEP_CONNECT = 0;

	private const int TOTAL_RANK_STEP_WAIT = 1;

	private const int TOTAL_RANK_STEP_SHOW = 2;

	private long[] ranks_;

	private bool rankMode_;

	private const int NETRANK_SHOW_MAX = 10;

	private const int AD_OFF_STEP_GET_LIST = 0;

	private const int AD_OFF_STEP_SHOP_EXPLAIN = 1;

	private MarketConvert.MarketConvertList adOffItem_;

	public Survival[] vehicleCommand_;

	public Survival resultVehicle_;

	public const int INSTALL_BONUS_SELECT = 0;

	public const int INSTALL_BONUS_GET = 1;

	private JDate date_;

	internal static readonly int RESFRIEND_SEB_TRIAL;

	internal static readonly int RESFRIEND_SEB_STUDENT;

	internal static readonly int RESFRIEND_SEB_OBJ01;

	internal static readonly int RESFRIEND_SEB_EXCLAMATION_MARK00;

	internal static readonly int RESFRIEND_SEB_EFFECT00;

	internal static readonly int RESFRIEND_SEB_FOUNDATION;

	internal static readonly int RESFRIEND_SEB_JUMP_ASSIST00;

	internal static readonly int RESFRIEND_SEB_JUMP_ASSIST01;

	internal static readonly int RESFRIEND_SEB_TALK_ASSIST00D;

	internal static readonly int RESFRIEND_SEB_TALK_ASSIST00R;

	internal static readonly int RESFRIEND_SEB_TALK_ASSIST01D;

	internal static readonly int RESFRIEND_SEB_TALK_ASSIST01R;

	internal static readonly int RESFRIEND_SEB_CLAP_ASSIST00D;

	internal static readonly int RESFRIEND_SEB_CLAP_ASSIST00R;

	internal static readonly int RESFRIEND_SEB_CLAP_ASSIST01D;

	internal static readonly int RESFRIEND_SEB_CLAP_ASSIST01R;

	internal static readonly int RESFRIEND_SEB_TICKET;

	internal static readonly int RESFRIEND_SEB_NUM_TICKET;

	internal static readonly int RESFRIEND_SEB_GET;

	internal ResourceManager resFriend_;

	private static int[] drawMoveWindowPos_;

	private static int[] touchArea_;

	private static int[] touchCommand;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public void InitDialog(string text, string buttons)
	{
	}

	public static SubForm MakeDialog(string text, string buttons)
	{
		return null;
	}

	public static SubForm MakeDialog(string text)
	{
		return null;
	}

	public static SubForm MakeDialog(string text, string buttons, int defaultSelect)
	{
		return null;
	}

	public static SubForm MakeNoMymenu(string text)
	{
		return null;
	}

	public static SubForm MakeWait(int wait)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int msgID, int charType, int talkChar)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int msgID, int charType, int talkChar, string rep)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int msgID, int charType, int talkChar, string rep, string name)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int talkType, string txt, string rep)
	{
		return null;
	}

	public static SubForm MakeTalkForm(string txt, string rep, int talkType, int talkChar, string name)
	{
		return null;
	}

	public static SubForm MakeEvent(int eventID, string rep)
	{
		return null;
	}

	public static SubForm MakeEvent(int type, string var_event, string arg)
	{
		return null;
	}

	public static SubForm MakeNews(int id, string arg)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public new bool Pop()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void InitResearch()
	{
	}

	private bool ProResearch()
	{
		return false;
	}

	private void DrawResearch(Graphics g)
	{
	}

	private void InitItemList()
	{
	}

	private bool ProItemList()
	{
		return false;
	}

	private Vector UpdataItemList(int type)
	{
		return null;
	}

	private void DrawItemList(Graphics g)
	{
	}

	public static SubForm CreateSmithEquip(Equip e)
	{
		return null;
	}

	private void InitSurvivalLvUp()
	{
	}

	private bool ProSurvivalLvUp()
	{
		return false;
	}

	private void DrawSurvivalLvUp(Graphics g)
	{
	}

	private void DrawNamebox(Graphics g, int type, int x, int y)
	{
	}

	private void InitEnemyList()
	{
	}

	private bool ProEnemyList()
	{
		return false;
	}

	private void DrawEnemyList(Graphics g)
	{
	}

	public static SubForm CreateBattleEdit(int mode)
	{
		return null;
	}

	private void InitBattleEdit()
	{
	}

	private bool ProBattleEdit()
	{
		return false;
	}

	private void InitBattleEditChangeMenu()
	{
	}

	private bool ProBattleEditChangeMenu()
	{
		return false;
	}

	private void DrawBattleEdit(Graphics g)
	{
	}

	private void InitAreaSelect()
	{
	}

	private bool ProAreaSelect()
	{
		return false;
	}

	private void DrawAreaSelect(Graphics g)
	{
	}

	public static SubForm CreateDepartureEvent(string text)
	{
		return null;
	}

	private void InitDepartureEvent()
	{
	}

	private bool ProDepartureEvent()
	{
		return false;
	}

	private void DrawDepartureEvent(Graphics g)
	{
	}

	private void InitPlayBonus()
	{
	}

	private bool ProPlayBonus()
	{
		return false;
	}

	private void DrawPlayBonus(Graphics g)
	{
	}

	public static SubForm CreateGoldGetDialog(int value, int mode, bool add)
	{
		return null;
	}

	private void InitGoldGetDialog()
	{
	}

	private bool ProGoldGetDialog()
	{
		return false;
	}

	private void DrawGoldGetDialog(Graphics g)
	{
	}

	public static SubForm CreateEnemyGoodBay(int mode)
	{
		return null;
	}

	public static SubForm CreateEnemyState(int[] list, int focus, bool callBattle)
	{
		return null;
	}

	private void InitEnemyState()
	{
	}

	private bool ProEnemyState()
	{
		return false;
	}

	private void DrawEnemyState(Graphics g)
	{
	}

	private void InitEquipList()
	{
	}

	private bool ProEquipList()
	{
		return false;
	}

	private void DrawEquipList(Graphics g)
	{
	}

	private void InitCaptureEvent()
	{
	}

	private bool ProCaptureEvent()
	{
		return false;
	}

	private void DrawCaptureEvent(Graphics g)
	{
	}

	private void InitSkillList()
	{
	}

	private bool ProSkillList()
	{
		return false;
	}

	private void DrawSkillList(Graphics g)
	{
	}

	public static SubForm CreateResearchEnd(Research res)
	{
		return null;
	}

	private void InitResearchEnd()
	{
	}

	private bool ProResearchEnd()
	{
		return false;
	}

	private void DrawResearchEnd(Graphics g)
	{
	}

	private void DrawFindResearchBox(Graphics g, int[] scr, int x, int y, sbyte button, sbyte arrow)
	{
	}

	private void InitNewGame()
	{
	}

	private bool ProNewGame()
	{
		return false;
	}

	private void DrawNewGame(Graphics g)
	{
	}

	public static SubForm CreateSearchEnd(SearchCourse course)
	{
		return null;
	}

	private void InitSearchEnd()
	{
	}

	private bool ProSearchEnd()
	{
		return false;
	}

	private void DrawSearchEnd(Graphics g)
	{
	}

	private void InitBuild()
	{
	}

	private bool ProBuild()
	{
		return false;
	}

	private void DrawBuild(Graphics g)
	{
	}

	private void InitPictureBook()
	{
	}

	private bool ProPictureBook()
	{
		return false;
	}

	private void DrawPictureBook(Graphics g)
	{
	}

	private void DrawParamLv(Graphics g, int x, int y, int lv)
	{
	}

	private void InitGacha()
	{
	}

	private bool ProGacha()
	{
		return false;
	}

	private int[] ChoiceGachaItem(bool highPrice)
	{
		return null;
	}

	private void DrawGacha(Graphics g)
	{
	}

	public static SubForm CreateBreakArea(Area area)
	{
		return null;
	}

	private void InitBreakArea()
	{
	}

	private bool ProBreakArea()
	{
		return false;
	}

	private void DrawBreakArea(Graphics g)
	{
	}

	public static SubForm CreateFindArea(Area area)
	{
		return null;
	}

	private void GetLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private void DrawOffScreenBreak(Graphics g)
	{
	}

	private void DrawOffScreen(Graphics g)
	{
	}

	private void InitFindArea()
	{
	}

	private bool ProFindArea()
	{
		return false;
	}

	private void DrawFindArea(Graphics g)
	{
	}

	public static SubForm CreateIslnadInfo(WorldChip island)
	{
		return null;
	}

	private void InitIslandInfo()
	{
	}

	private bool ProIslandInfo()
	{
		return false;
	}

	private void DrawIslandInfo(Graphics g)
	{
	}

	private void InitInvestIsland()
	{
	}

	private bool ProInvestIsland()
	{
		return false;
	}

	private void DrawInvestIsland(Graphics g)
	{
	}

	private void DrawHeli(Graphics g, int x, int y, int h, int frame)
	{
	}

	public static SubForm CreateArriveIsland(Island island, bool arriveSea)
	{
		return null;
	}

	private void InitArriveIslnad()
	{
	}

	private bool ProArriveIslnad()
	{
		return false;
	}

	private void DrawArriveIslnad(Graphics g)
	{
	}

	private void InitItemShop()
	{
	}

	private bool ProItemShop()
	{
		return false;
	}

	public SubForm GetDialogExchangeMoney(long needMoney, Player.POINT needPointType)
	{
		return null;
	}

	private void DrawItemShop(Graphics g)
	{
	}

	private Vector GetShoppingList(int mode, int type)
	{
		return null;
	}

	private void SetShopBalloon(string text)
	{
	}

	private void InitGoldShop()
	{
	}

	private void RefreshMarketList(bool force)
	{
	}

	private void RefreshShopBalloon(bool reflect)
	{
	}

	private bool ProGoldShop()
	{
		return false;
	}

	private void DrawGoldShop(Graphics g)
	{
	}

	public static SubForm CreateChipInfo(MapChip chip)
	{
		return null;
	}

	private void InitChipInfo()
	{
	}

	private bool ProChipInfo()
	{
		return false;
	}

	private void DrawChipInfo(Graphics g)
	{
	}

	private void DrawChipParam(Graphics g, int x, int y, Building build, int type)
	{
	}

	public static SubForm CreateOpenRoad(int openType, int clientIndex, int islandID)
	{
		return null;
	}

	private void InitOpenRoad()
	{
	}

	private bool ProOpenRoad()
	{
		return false;
	}

	private void DrawOpenRoad(Graphics g)
	{
	}

	public static SubForm CreateVehicleLvup(int eventID, int modelID, string rep)
	{
		return null;
	}

	public static SubForm CreateRescueEvent(int eventID, int charIndex)
	{
		return null;
	}

	public static SubForm CreateOpenRoadEvent(int eventID, int mode, string rep)
	{
		return null;
	}

	public static SubForm CreateFindGuest(int eventID, int charID)
	{
		return null;
	}

	public static SubForm CreateFindChip(int eventID, int modelID)
	{
		return null;
	}

	public static SubForm CreateGetEvent(int eventID, int scrID, int index, int getNum)
	{
		return null;
	}

	public static SubForm CreateMoneyGetEvent(int eventID, int money)
	{
		return null;
	}

	private void InitGameEvent()
	{
	}

	private bool ProGameEvent()
	{
		return false;
	}

	private void DrawGameEvent(Graphics g)
	{
	}

	public static SubForm CreateReturnHome(bool checkDialog)
	{
		return null;
	}

	public static SubForm CreateArriveSearchIsland()
	{
		return null;
	}

	public static SubForm CreateMoveCamera(int posX, int posY)
	{
		return null;
	}

	public static SubForm CreateMoveCamera(int posX, int posY, int wait)
	{
		return null;
	}

	private void InitViewChange()
	{
	}

	private bool ProViewChange()
	{
		return false;
	}

	private void DrawViewChange(Graphics g)
	{
	}

	public static SubForm CreateFindIsland(WorldChip wChip)
	{
		return null;
	}

	private void InitFindIsland()
	{
	}

	private bool ProFindIsland()
	{
		return false;
	}

	private void DrawFindIsland(Graphics g)
	{
	}

	public static SubForm CreateIslnadAllClear(Island island)
	{
		return null;
	}

	private void InitIslandAllClaer()
	{
	}

	private bool ProIslandAllClaer()
	{
		return false;
	}

	private void DrawIslandAllClaer(Graphics g)
	{
	}

	private void InitTrophy()
	{
	}

	private bool ProTrophy()
	{
		return false;
	}

	private void DrawTrophy(Graphics g)
	{
	}

	private void DrawTrophyBox(Graphics g, Trophy tr, int x, int y, bool focus)
	{
	}

	private void InitMoneyTable()
	{
	}

	private bool ProMoneyTable()
	{
		return false;
	}

	private void DrawMoneyTable(Graphics g)
	{
	}

	private void InitMyIslandInfo()
	{
	}

	private bool ProMyIslandInfo()
	{
		return false;
	}

	private void DrawMyIslandInfo(Graphics g)
	{
	}

	private void InitRebuildPictureBook()
	{
	}

	private bool ProRebuildPictureBook()
	{
		return false;
	}

	private void DrawRebuildPictureBook(Graphics g)
	{
	}

	public static SubForm CreateMasterList(int mode)
	{
		return null;
	}

	private void InitMasterList()
	{
	}

	private bool ProMasterList()
	{
		return false;
	}

	private void InitMasterMenu()
	{
	}

	private bool ProMasterMenu()
	{
		return false;
	}

	private void DrawMasterList(Graphics g)
	{
	}

	private short[] DrawMasterBox(Graphics g, int x, int y, int frame, bool focus, int index)
	{
		return null;
	}

	private void InitMasterHouse()
	{
	}

	private bool ProMasterHouse()
	{
		return false;
	}

	private void DrawMasterHouse(Graphics g)
	{
	}

	private void InitShowReserveCasket()
	{
	}

	private bool ProShowReserveCasket()
	{
		return false;
	}

	private void DrawShowReserveCasket(Graphics g)
	{
	}

	private void InitClearPoint()
	{
	}

	private bool ProClearPoint()
	{
		return false;
	}

	private static int GetClearPointRank(long point)
	{
		return 0;
	}

	private void DrawClearPoint(Graphics g)
	{
	}

	private void InitCheckMarketList()
	{
	}

	private bool ProCheckMarketList()
	{
		return false;
	}

	private Vector UpdataMarketInfo()
	{
		return null;
	}

	private void DrawCheckMarketList(Graphics g)
	{
	}

	public static SubForm CreateBattleWin(BattleCommand com)
	{
		return null;
	}

	private void InitBattleWin()
	{
	}

	private bool ProBattleWin()
	{
		return false;
	}

	private void DrawBattleWin(Graphics g)
	{
	}

	private void InitOperations()
	{
	}

	private bool ProOperations()
	{
		return false;
	}

	private void DrawOperations(Graphics g)
	{
	}

	private void InitLineup()
	{
	}

	private bool ProLineup()
	{
		return false;
	}

	private void DrawLineup(Graphics g)
	{
	}

	private void InitMarketNotes()
	{
	}

	private bool ProMarketNotes()
	{
		return false;
	}

	private void DrawMarketNotes(Graphics g)
	{
	}

	private void InitUserSend()
	{
	}

	private bool ProUserSend()
	{
		return false;
	}

	private void DrawUserSend(Graphics g)
	{
	}

	private void InitPassDecode()
	{
	}

	private bool ProPassDecode()
	{
		return false;
	}

	private void DrawPassDecode(Graphics g)
	{
	}

	private void InitRecoveryReceive()
	{
	}

	private bool ProRecoveryReceive()
	{
		return false;
	}

	private void DrawRecoveryReceive(Graphics g)
	{
	}

	private void InitHttpConnectErr()
	{
	}

	private bool ProHttpConnectErr()
	{
		return false;
	}

	private void DrawHttpConnectErr(Graphics g)
	{
	}

	public static SubForm CreatePointCheckDialog(Player.POINT type)
	{
		return null;
	}

	private void InitPointCheckDialog()
	{
	}

	private bool ProPointCheckDialog()
	{
		return false;
	}

	private void DrawPointCheckDialog(Graphics g)
	{
	}

	private bool ProConfig()
	{
		return false;
	}

	private void DrawConfig(Graphics g)
	{
	}

	public static SubForm CreateRecivedMarket(MarketConvert.MarketConvertData item)
	{
		return null;
	}

	private void InitRecivedMarket()
	{
	}

	private bool ProRecivedMarket()
	{
		return false;
	}

	private void DrawRecivedMarket(Graphics g)
	{
	}

	public static SubForm CreateNetRanking(bool mode)
	{
		return null;
	}

	private void InitTotalRank()
	{
	}

	private bool ProTotalRank()
	{
		return false;
	}

	private void DrawTotalRank(Graphics g)
	{
	}

	private void InitAdOffShop()
	{
	}

	private bool ProAdOffShop()
	{
		return false;
	}

	private void DrawAdOffShop(Graphics g)
	{
	}

	public static SubForm CreateVehicleSelect(string text, Vector<Survival> command)
	{
		return null;
	}

	private void InitVehicleSelect()
	{
	}

	private bool ProVehicleSelect()
	{
		return false;
	}

	private void DrawVehicleSelect(Graphics g)
	{
	}

	private void InitInstallBonus()
	{
	}

	private void FinishInstallBonus()
	{
	}

	private bool IsPassOneDay()
	{
		return false;
	}

	private bool ProInstallBonus()
	{
		return false;
	}

	private void DrawInstallBonus(Graphics g)
	{
	}

	private void DrawInstallSelectBox(Graphics g, string s, int textColor, int boldColor)
	{
	}

	private void DrawInstallSelectBox(Graphics g, string s, int textColor, int boldColor, int offY, bool blink)
	{
	}

	private static void DrawInstallBonusBox(Graphics g, int x, int y, int w, int h, int color1, int color2, int graStart, int graEnd)
	{
	}

	private void InitUserAgreement()
	{
	}

	private bool ProUserAgreement()
	{
		return false;
	}

	private void DrawUserAgreement(Graphics g)
	{
	}

	public static SubForm CreateBonusOldPurchase(int value)
	{
		return null;
	}

	private void InitBonusOldPurchase()
	{
	}

	private bool ProBonusOldPurchase()
	{
		return false;
	}

	private void DrawBonusOldPurchase(Graphics g)
	{
	}

	private void DrawOldPurchase(Graphics g, int x, int y)
	{
	}

	public static void DrawRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void FillRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void FillRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawGradation(Graphics g, int dx, int dy, int sx, int sy, int w, int h, int sr, int sg, int sb, int dr, int dg, int db)
	{
	}

	private void FinishTerms()
	{
	}

	internal static void FillFullAlpha(Graphics g)
	{
	}

	public void DrawLRArrow(Graphics g, int x, int y, int w)
	{
	}

	public void DrawLRArrow(Graphics g, int x, int y, int w, bool addTouch)
	{
	}

	public void Run()
	{
	}

	private void FadeEffect(Graphics g, bool var_in, int frame)
	{
	}

	public static void DrawBattleMembar(Graphics g, int x, int y, int anchor, bool search)
	{
	}

	public static void FillRect(Graphics g, int x, int y, int w, int h, int[] startColor, int[] endColor, int step)
	{
	}

	public static void DrawEquipSlot(Graphics g, Enemy e, int x, int y)
	{
	}

	private static void DrawEquipSlot(Graphics g, Enemy e, int x, int y, int changeIndex)
	{
	}

	public static int[] DrawMoveWindow(Graphics g, string title, int ofY, int width, int height, bool alpha)
	{
		return null;
	}

	public static int[] DrawMoveWindow(Graphics g, string title, int ofY, int width, int height, int frame, int maxFrame, bool alpha)
	{
		return null;
	}

	public static void DrawExBox(Graphics g, int x, int y, int w, int h)
	{
	}

	private void DrawEquipResult(Graphics g, Equip e, Enemy enemy, int curFrame)
	{
	}

	private void DrawEquipStrengthenResult(Graphics g, Equip e, int curFrame)
	{
	}

	private void DrawFAQFrame(Graphics g, int x, int y)
	{
	}

	private void InitHighScore()
	{
	}

	private bool ProHighScore()
	{
		return false;
	}

	private void DrawHighScore(Graphics g)
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	private void ScrollControl(int num, int showMax)
	{
	}

	private int ScrollControl(int num, int showMax, int value)
	{
		return 0;
	}

	public void ScrollUpdate(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax, int value)
	{
	}

	private void ScrollControlTable(int num, int showMax)
	{
	}

	public void ScrollUpdateTable(int num, int showMax)
	{
	}

	private void DrawScroll(Graphics g, int x, int y, int height, int num, int showMax)
	{
	}

	private void DrawHorizontalScroll(Graphics g, int[] wnd, int y, int num, int showMax)
	{
	}

	private void DrawScrollTable(Graphics g, int[] wnd, int num, int showMax, int expand)
	{
	}

	private void AddMenu(int menuId, int state)
	{
	}

	private void DrawMenu(Graphics g, int type)
	{
	}

	private void DrawMenu(Graphics g, int type, bool cursor, bool alpha)
	{
	}

	private int[] FrameMenu()
	{
		return null;
	}

	private int[] FrameMenu(int backResult)
	{
		return null;
	}

	private void SetEvent(int index)
	{
	}

	public void DrawInputValue(Graphics g, int right, int top, int value, bool inputMode, bool active, int fig)
	{
	}

	public bool IsMenu()
	{
		return false;
	}

	public bool IsMenu2()
	{
		return false;
	}

	public new static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public new static int GetBoxFooterY(int boxBottom)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int[] touch, int addTouchRange)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int color, int[] touch)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	public override bool CheckMainWindow()
	{
		return false;
	}

	public void SetSoftlabel()
	{
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int color, int[] touch)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	public static int[] AddTouch(Graphics g, int[] area, int[] command)
	{
		return null;
	}

	public static int[] AddTouch(Graphics g, int x, int y, int w, int h, int[] command)
	{
		return null;
	}

	private void AddFillTouch(Graphics g, int x, int y, int w, int h)
	{
	}

	public static int[] Drug(int value)
	{
		return null;
	}

	private static int[] Drug(int value, sbyte margin)
	{
		return null;
	}

	private static int[] Click()
	{
		return null;
	}

	internal static int[] Drug_sel(int value, sbyte mark)
	{
		return null;
	}

	internal void FillCommandArea(Graphics g, bool focus, int x, int y, int w, int h, int[] touch)
	{
	}

	internal void FillCommandArea(Graphics g, bool focus, int x, int y, int w, int h, bool finger, int[] touch)
	{
	}

	internal void SetColor(Graphics g, bool b, int r1, int g1, int b1, int r2, int g2, int b2)
	{
	}

	internal static TextLayout CreateTextLayout(int width, int height, int speed, int color, int lineSpace)
	{
		return null;
	}

	internal static TextLayout CreateTextLayout(int width, int height, int speed, int color, int lineSpace, string text)
	{
		return null;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public MyFormBase GetDialogExchangeMoneyFromCoin()
	{
		return null;
	}

	private bool UpdateDialogExchangeMoney()
	{
		return false;
	}

	private void InitSubMenuNewsBanner()
	{
	}

	private void UpdateSubMenuNewsBanner()
	{
	}

	private void DrawSubMenuNewsBanner(Graphics g)
	{
	}

	private void AddTouchSubMenuNewsBanner(Graphics g)
	{
	}
}
