using System;
using data;
using form;
using game;
using java.lang;
using java.util;
using kairo.unity.form;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;
using market;
using system.form;

namespace main;

public class AppData
{
	public const int INFO_BAR_COLOR_BLUE = 0;

	public const int INFO_BAR_COLOR_YELLOW = 1;

	public const int INFO_BAR_COLOR_ORANGE = 2;

	public const int INFO_BAR_COLOR_GREEN = 3;

	public const int INFO_BAR_COLOR_BLUE2 = 4;

	public const int INFO_BAR_COLOR_ORANGE2 = 5;

	public const int INFO_BAR_COLOR_ORANGE3 = 6;

	public const int INFO_BAR_COLOR_GREEN2 = 7;

	public const int INFO_BAR_COLOR_BLUE3 = 8;

	public const int INFO_BAR_COLOR_YELLOW2 = 9;

	public const int INFO_BAR_COLOR_ORANGE4 = 10;

	public const int INFO_BAR_COLOR_BLUE4 = 11;

	public const int INFO_BAR_COLOR_ORANGE5 = 12;

	public const int INFO_BAR_COLOR_PURPLE = 13;

	public static readonly int[][] DEF_GRADATION_START_COLORS;

	public static readonly int[][] DEF_GRADATION_END_COLORS;

	public static readonly int[] DEF_INFO_BAR_BORDER_COLORS;

	public const sbyte ERR_NUM = -1;

	public const sbyte NO = 1;

	public const sbyte YES = 0;

	private static AppData apdat_;

	private static Canvas canvas_;

	public const int APPLI_VERSION = 237;

	public const int REGIST_WAIT = 1;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public BattleForm frmBattle_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_GAME = 2;

	public const int FORMID_BATTLE = 3;

	public const int FORMID_RANK = 4;

	public const int FORMID_SUB = 5;

	public const int FORMID_DEBUG = 6;

	public const int FORMID_PRINT = 7;

	public const int RES_XLS = 0;

	public const int RES_COM = 1;

	public const int RES_CHIP = 2;

	public const int RES_MAP = 3;

	public const int RES_TITLE = 4;

	public const int RES_SOUND = 5;

	public const int RES_GAME = 6;

	public const int RES_EVENT = 7;

	public const int RES_VEHICLE = 8;

	public const int RES_BODY = 9;

	public const int RES_EFFECT = 10;

	public const int RES_HEAD = 11;

	public const int RES_ENEMY = 12;

	public const int RES_BATTLE_FAR = 13;

	public const int RES_BATTLE_GROUND = 14;

	public const int RES_BATTLE_LEFT = 15;

	public const int RES_BATTLE_NEAR = 16;

	public const int RES_BATTLE = 17;

	public const int RES_WORLD_CHIP = 18;

	public const int RES_WORLD_MAP = 19;

	public const int RES_SEARCH_BACK = 20;

	public const int RES_SKILL = 21;

	public const int RES_WINDOW_ITEM = 22;

	public const int RES_CHINPAN = 23;

	public const int RES_BANNER = 24;

	public const int RES_LINEUP = 25;

	public const int RES_INSTALL_BONUS = 26;

	public const int RES_END = 26;

	public int[] addrSC_;

	public static string[] strDatFileName_;

	public static int[] dateFileHead_;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RS_MARKET = 2;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SAVE2 = 2;

	public const int RSSYS_AUTO1 = 3;

	public const int RSSYS_AUTO2 = 4;

	public const int RSRES_XLS = 0;

	public const int RSRES_COM = 1;

	public const int RSRES_CHIP = 2;

	public const int RSRES_MAP = 3;

	public const int RSRES_TITLE = 4;

	public const int RSRES_SOUND = 5;

	public const int RSRES_GAME = 6;

	public const int RSRES_EVENT = 7;

	public const int RSRES_VEHICLE = 8;

	public const int RSRES_BODY = 9;

	public const int RSRES_EFFECT = 10;

	public const int RSRES_HEAD = 11;

	public const int RSRES_ENEMY = 12;

	public const int RSRES_BATTLE_FAR = 13;

	public const int RSRES_BATTLE_GROUND = 14;

	public const int RSRES_BATTLE_LEFT = 15;

	public const int RSRES_BATTLE_NEAR = 16;

	public const int RSRES_BATTLE = 17;

	public const int RSRES_WORLD_CHIP = 18;

	public const int RSRES_WORLD_MAP = 19;

	public const int RSRES_SEARCH_BACK = 20;

	public const int RSRES_SKILL = 21;

	public const int RSRES_WINDOW_ITEM = 22;

	public const int RSRES_CHINPAN = 23;

	public const int RSRES_BANNER = 24;

	public const int RSRES_LINEUP = 25;

	public const int RSRES_INSTALL_BONUS = 26;

	public static readonly string[][] RSFILENAMESS;

	public const int RESCOM_SEB_BUILD_UI = 2;

	public const int RESCOM_SEB_CURSOR = 3;

	public const int RESCOM_SEB_FINGER_D = 4;

	public const int RESCOM_SEB_FINGER_L = 5;

	public const int RESCOM_SEB_FINGER_R = 6;

	public const int RESCOM_SEB_FOCUS = 7;

	public const int RESCOM_SEB_FUKIDASHI_BASE = 8;

	public const int RESCOM_SEB_FUKIDASHI = 9;

	public const int RESCOM_SEB_FUKITAIL = 10;

	public const int RESCOM_SEB_GET = 12;

	public const int RESCOM_SEB_HP_MP = 14;

	public const int RESCOM_SEB_LEVEL = 15;

	public const int RESCOM_SEB_LEVELUP = 16;

	public const int RESCOM_SEB_MAX = 17;

	public const int RESCOM_SEB_MENU = 18;

	public const int RESCOM_SEB_MINI_ARW = 19;

	public const int RESCOM_SEB_NEW = 20;

	public const int RESCOM_SEB_NEWS = 21;

	public const int RESCOM_SEB_POPUP = 22;

	public const int RESCOM_SEB_NUM1 = 23;

	public const int RESCOM_SEB_NUM4 = 24;

	public const int RESCOM_SEB_SCROLL_ARROW = 27;

	public const int RESCOM_SEB_SCROLL_UI = 28;

	public const int RESCOM_SEB_PUSH_BLINK = 29;

	public const int RESCOM_SEB_STAR = 30;

	public const int RESCOM_SEB_SURPRISE = 31;

	public const int RESCOM_SEB_TITLEBAR = 32;

	public const int RESCOM_SEB_UP_DOWN = 33;

	public const int RESCOM_SEB_WNDCORNER = 34;

	public const int RESCOM_SEB_WNDBACK = 35;

	public const int RESCOM_SEB_WOODBAR = 36;

	public const int RESCOM_SEB_NUM2 = 41;

	public const int RESCOM_SEB_NUM3 = 42;

	public const int RESCOM_SEB_RESEARCH_POINT_ICON = 44;

	public const int RESCOM_SEB_NUM_RED = 45;

	public const int RESCOM_SEB_DEVELOP_GAUGE = 47;

	public const int RESCOM_SEB_NUM_YELLOW_2 = 48;

	public const int RESCOM_SEB_NUM_BLUE = 49;

	public const int RESCOM_SEB_NUM5 = 52;

	public const int RESCOM_SEB_FEEL_ICON = 53;

	public const int RESCOM_SEB_NUM_ORANGE = 54;

	public const int RESCOM_SEB_NUM_CRITICAL = 55;

	public const int RESCOM_SEB_PUSHBLINK_2 = 56;

	public const int RESCOM_SEB_NUM_MINI = 57;

	public const int RESCOM_SEB_MATER = 58;

	public const int RESCOM_SEB_HATU = 59;

	public const int RESCOM_SEB_NUM_MINI_WHITE = 60;

	public const int RESCOM_SEB_CONSUMABLES_ICON = 61;

	public const int RESCOM_SEB_EQUIP_ICON = 62;

	public const int RESCOM_SEB_SURVIVAL_ICON = 63;

	public const int RESCOM_SEB_UP_ARROW = 64;

	public const int RESCOM_SEB_TROPHY = 65;

	public const int RESCOM_SEB_BUILD_ICON = 66;

	public const int RESCOM_SEB_RESEARCH_ICON = 67;

	public const int RESCOM_SEB_RESEARCH_MENU = 68;

	public const int RESCOM_SEB_ROLL_MONEY = 69;

	public const int RESCOM_SEB_SIDE_BALLOON = 70;

	public const int RESCOM_SEB_BUILD_PARAM = 71;

	public const int RESCOM_SEB_GRADE = 72;

	public const int RESCOM_SEB_ELECTRIC = 73;

	public const int RESCOM_SEB_GURE_DO = 74;

	public const int RESCOM_SEB_MAPCHIP_CHANGE = 75;

	public const int RESCOM_SEB_CHANGE_CURSOR = 76;

	public const int RESCOM_SEB_DEVELOP_GAUGE_RED = 77;

	public const int RESCOM_SEB_ATTRIBUTE_ICON = 78;

	public const int RESCOM_SEB_NEW_RECORD = 79;

	public const int RESCOM_SEB_RANK_ARW = 80;

	public const int RESCOM_SEB_WORK_POW = 81;

	public const int RESCOM_SEB_TAB = 82;

	public const int RESCOM_SEB_GROW_UP = 83;

	public const int RESCOM_SEB_LOCK_MARK = 84;

	public const int RESCOM_SEB_SAVELOAD = 85;

	public const int RESCOM_SEB_SIDE_VIEW_PAD_BACK = 86;

	public const int RESCOM_SEB_SIDE_VIEW_PAD_BUTTON = 87;

	public const int RESCOM_SEB_SIDE_VIEW_PAD_OPEN = 88;

	public const int RESCOM_SEB_PAR_OFF = 89;

	public const int RESCOM_SEB_PUSH = 90;

	public const int RESCOM_SEB_COIN = 91;

	public const int RESCOM_SEB_WND_CONNER2 = 92;

	public const int RESCOM_SEB_DIALOG_BUTTON = 93;

	public const int RESCOM_SEB_SIDE_VIEW_PAD_BACK2 = 94;

	public ResourceManager resCom_;

	public const int CURSOR_NORMAL = 0;

	public const int CURSOR_NO = 1;

	public const int EMOTION_NAMIDA = 0;

	public const int EMOTION_HEART = 1;

	public const int EMOTION_HATENA = 2;

	public const int EMOTION_EXCLAMATION = 3;

	public const int EMOTION_FOOD = 4;

	public const int EMOTION_BATU = 5;

	public const int EMOTION_GLASSES = 6;

	public const int EMOTION_HIT = 7;

	public const int RESTITLE_SEB_BG = 0;

	public const int RESTITLE_SEB_MENU = 1;

	public ResourceManager resTitle_;

	public ResourceManager resChip_;

	public ResourceManager resVehicle_;

	public const int RESBODY_SEB_WALK_UP = 0;

	public const int RESBODY_SEB_WALK_RIGHT = 1;

	public const int RESBODY_SEB_WALK_DOWN = 2;

	public const int RESBODY_SEB_WALK_LEFT = 3;

	public const int RESBODY_SEB_LOOK_UP = 4;

	public const int RESBODY_SEB_LOOK_RIGHT = 5;

	public const int RESBODY_SEB_LOOK_DOWN = 6;

	public const int RESBODY_SEB_LOOK_LEFT = 7;

	public const int RESBODY_SEB_NORMAL_GET = 8;

	public const int RESBODY_SEB_HATCHET = 9;

	public const int RESBODY_SEB_BUILD = 10;

	public const int RESBODY_SEB_HARVEST = 11;

	public const int RESBODY_SEB_SICKLE = 12;

	public const int RESBODY_SEB_SHOVEL = 13;

	public const int RESBODY_SEB_INSECT = 14;

	public const int RESBODY_SEB_JOY_JUMP = 15;

	public const int RESBODY_SEB_WATER = 16;

	public const int RESBODY_SEB_SWIM_WALK_UP = 17;

	public const int RESBODY_SEB_SWIM_WALK_RIGHT = 18;

	public const int RESBODY_SEB_SWIM_WALK_DOWN = 19;

	public const int RESBODY_SEB_SWIM_WALK_LEFT = 20;

	public const int RESBODY_SEB_SWIM_LOOK_UP = 21;

	public const int RESBODY_SEB_SWIM_LOOK_RIGHT = 22;

	public const int RESBODY_SEB_SWIM_LOOK_DOWN = 23;

	public const int RESBODY_SEB_SWIM_LOOK_LEFT = 24;

	public const int RESBODY_SEB_FISHING = 25;

	public const int RESBODY_SEB_SLEEP = 26;

	public const int RESBODY_SEB_RAFT_UP = 27;

	public const int RESBODY_SEB_RAFT_RIGHT = 28;

	public const int RESBODY_SEB_RAFT_DOWN = 29;

	public const int RESBODY_SEB_RAFT_LEFT = 30;

	public const int RESBODY_SEB_RAFT_SIDE = 31;

	public const int RESBODY_SEB_HATCHET_RIGHT = 32;

	public const int RESBODY_SEB_HARVEST_RIGHT = 33;

	public const int RESBODY_SEB_HAMMER_RIGHT = 34;

	public const int RESBODY_SEB_NORMAL_GET_RIGHT = 35;

	public const int RESBODY_SEB_CASKET_OPEN_RIGHT = 36;

	public const int RESBODY_SEB_TALK_WAIT = 37;

	public const int RESBODY_SEB_EAT = 38;

	public const int RESBODY_SEB_EAT_RIGHT = 39;

	public const int RESBODY_SEB_CAUGHT = 40;

	public const int RESBODY_SEB_SHOVEL_RIGHT = 41;

	public const int RESBODY_SEB_JOY_JUMP_RIGHT = 42;

	public const int RESBODY_SEB_CASKET_OPEN = 43;

	public const int RESBODY_SEB_SICKLE_RIGHT = 44;

	public const int RESBODY_SEB_WATER_RIGHT = 45;

	public const int RESBODY_SEB_PLANE_EAT = 46;

	public const int RESBODY_SEB_PLANE_EAT_RIGHT = 47;

	public const int RESBODY_SEB_ACCIDENT_BODY = 48;

	public const int RESBODY_SEB_NORMAL_SLEEP = 49;

	public const int RESBODY_SEB_TALK_WAIT_RIGHT = 50;

	public const int RESBODY_SEB_RAFT = 51;

	public const int RESBODY_SEB_PASS = 52;

	public ResourceManager resBody_;

	public ResourceManager resHead_;

	public const int RESGAME_SEB_UPINFOBAR = 0;

	public const int RESGAME_SEB_POINT_BAR = 1;

	public const int RESGAME_SEB_DAY = 2;

	public const int RESGAME_SEB_SELECT = 3;

	public const int RESGAME_SEB_BTMBAR = 4;

	public const int RESGAME_SEB_FRM_DESTRUCT = 5;

	public const int RESGAME_SEB_KOUJI = 6;

	public const int RESGAME_SEB_AM_PM = 7;

	public const int RESGAME_SEB_SUNSET_ICON = 8;

	public const int RESGAME_SEB_MOON_ICON = 9;

	public const int RESGAME_SEB_ALPHA_BACK = 10;

	public const int RESGAME_SEB_SEA_SIDE = 11;

	public const int RESGAME_SEB_SEASON_ICON = 12;

	public const int RESGAME_SEB_BUILD_PLANT = 13;

	public const int RESGAME_SEB_HIDE_CHIP = 14;

	public const int RESGAME_SEB_HIDE_HEIGHT = 15;

	public const int RESGAME_SEB_AREA_CURSOR = 16;

	public const int RESGAME_SEB_AREA_INFO = 17;

	public const int RESGAME_SEB_AREA_PARENT_CUR = 18;

	public const int RESGAME_SEB_MAP_AREA_CURSOR = 19;

	public const int RESGAME_SEB_MAP_AREA_PAR_CUR = 20;

	public const int RESGAME_SEB_MAPCHANGE = 21;

	public const int RESGAME_SEB_CAPTURE_GAUGE = 22;

	public const int RESGAME_SEB_BOTTOM_ISLAND = 24;

	public const int RESGAME_SEB_CASKET = 26;

	public const int RESGAME_SEB_OPERATOR = 27;

	public const int RESGAME_SEB_SEARCH_OBJ = 28;

	public const int RESGAME_SEB_HARVEST_ICON = 29;

	public const int RESGAME_SEB_SEARCH_OBJ_NAZO = 30;

	public const int RESGAME_SEB_FLAG = 31;

	public const int RESGAME_SEB_CLIENT = 32;

	public const int RESGAME_SEB_TRUCK = 33;

	public const int RESGAME_SEB_GET_BACK = 34;

	public const int RESGAME_SEB_CASKET_WOOD = 35;

	public const int RESGAME_SEB_TRUCK_RIGHT = 36;

	public const int RESGAME_SEB_MINI_HELI_RIGHT = 37;

	public const int RESGAME_SEB_MINI_HELI_LEFT = 38;

	public const int RESGAME_SEB_TRANSPORT_MONEY = 39;

	public const int RESGAME_SEB_MINI_OPERATOR_LEFT = 40;

	public const int RESGAME_SEB_MINI_OPERATOR_RIGHT = 41;

	public const int RESGAME_SEB_HUNGRY_METER = 42;

	public const int RESGAME_SEB_PUMKIN_RIGHT = 43;

	public const int RESGAME_SEB_WAIRO_RIGHT = 44;

	public const int RESGAME_SEB_CHIP_SET_EFFECT = 45;

	public const int RESGAME_SEB_REBUILD_OK = 46;

	public const int RESGAME_SEB_MAP_SHIP = 47;

	public const int RESGAME_SEB_MINI_BALLOON = 48;

	public const int RESGAME_SEB_MIDDLE_BAR = 49;

	public const int RESGAME_SEB_HELP = 50;

	public const int RESGAME_SEB_BOSS = 51;

	public const int RESGAME_SEB_BOTTOM_COLISEUM = 52;

	public const int RESGAME_SEB_BOTTOM_PIRATE_SHIP = 53;

	public const int RESGAME_SEB_CASKET_BAG = 54;

	public const int RESGAME_SEB_HOUSE_WAIT = 55;

	public const int RESGAME_SEB_TROPHY_GET = 56;

	public const int RESGAME_SEB_EMPTY_HOUSE = 57;

	public const int RESGAME_SEB_BASKET = 58;

	public const int RESGAME_SEB_MINI_KAIRO = 59;

	public const int RESGAME_SEB_FRONTIER_INVEST = 60;

	public const int RESGAME_SEB_WAIRO_LEFT = 61;

	public const int RESGAME_SEB_TOUCH_ARROW = 62;

	public const int RESGAME_SEB_TOUCH_SCR_ARW = 63;

	public const int RESGAME_SEB_TOUCH_SCR_BAR = 64;

	public ResourceManager resGame_;

	public const int RESEFFECT_SEB_BIG_SMOKE = 0;

	public const int RESEFFECT_SEB_CHANGE_SMOKE = 1;

	public const int RESEFFECT_SEB_HIT_S = 2;

	public const int RESEFFECT_SEB_HIT_M = 3;

	public const int RESEFFECT_SEB_HIT_L = 4;

	public const int RESEFFECT_SEB_SEARCH_DASH_LEFT = 5;

	public const int RESEFFECT_SEB_SEARCH_DASH_RIGHT = 6;

	public const int RESEFFECT_SEB_STATE_ERR_PARALYSIS = 11;

	public const int RESEFFECT_SEB_STATE_ERR_CONFU = 12;

	public const int RESEFFECT_SEB_STATE_ERR_SLEEP = 13;

	public const int RESEFFECT_SEB_STATE_ERR_POISON = 14;

	public const int RESEFFECT_SEB_BIG_HIT = 15;

	public const int RESEFFECT_SEB_FLYING_SMOKE = 16;

	public const int RESEFFECT_SEB_HEAL = 17;

	public const int RESEFFECT_SEB_WINDOW_ITEM_HEART = 18;

	public const int RESEFFECT_SEB_GET_EFFECT = 19;

	public const int RESEFFECT_SEB_NAIL = 20;

	public const int RESEFFECT_SEB_EDGE = 21;

	public const int RESEFFECT_SEB_LANDING = 22;

	public const int RESEFFECT_SEB_CAPTURE_OK = 23;

	public const int RESEFFECT_SEB_CAPTURE_NO = 24;

	public const int RESEFFECT_SEB_HIT_NORMAL = 25;

	public const int RESEFFECT_SEB_HIT_FLAME = 26;

	public const int RESEFFECT_SEB_HIT_WATER = 27;

	public const int RESEFFECT_SEB_HIT_WIND = 28;

	public const int RESEFFECT_SEB_HIT_STONE = 29;

	public const int RESEFFECT_SEB_HIT_THUNDER = 30;

	public const int RESEFFECT_SEB_STAR = 31;

	public const int RESEFFECT_SEB_PARAM_UP = 32;

	public const int RESEFFECT_SEB_PARAM_DOWN = 33;

	public const int RESEFFECT_SEB_KIRAMEKI = 34;

	public const int RESEFFECT_SEB_CHANGE_SMOKE_CENTER = 35;

	public const int RESEFFECT_SEB_EXPLOSION = 47;

	public const int RESEFFECT_SEB_ALL_SLASH = 54;

	public const int RESEFFECT_SEB_SWEAT = 55;

	public ResourceManager resEffect_;

	public const int SKILL_EFF_DEAD_EFFECT = 0;

	public const int SKILL_EFF_HIT_NORMAL = 1;

	public const int SKILL_EFF_HIT_FLAME = 2;

	public const int SKILL_EFF_HIT_WATER = 3;

	public const int SKILL_EFF_HIT_WIND = 4;

	public const int SKILL_EFF_HIT_STONE = 5;

	public const int SKILL_EFF_HIT_THUNDER = 6;

	public const int SKILL_EFF_HP_HEAL = 7;

	public const int SKILL_EFF_MP_HEAL = 8;

	public const int SKILL_EFF_NAIL = 9;

	public const int SKILL_EFF_EDGE = 10;

	public const int SKILL_EFF_BIG_HIT = 11;

	public const int RESENEMY_SEB_SHADOW = 0;

	public const int RESENEMY_SEB_WALK_UP = 1;

	public const int RESENEMY_SEB_WALK_RIGHT = 2;

	public const int RESENEMY_SEB_WALK_DOWN = 3;

	public const int RESENEMY_SEB_WALK_LEFT = 4;

	public const int RESENEMY_SEB_LOOK_UP = 5;

	public const int RESENEMY_SEB_LOOK_RIGHT = 6;

	public const int RESENEMY_SEB_LOOK_DOWN = 7;

	public const int RESENEMY_SEB_LOOK_LEFT = 8;

	public const int RESENEMY_SEB_HARVEST_GET = 9;

	public const int RESENEMY_SEB_SEARCH_DASH_LEFT = 18;

	public const int RESENEMY_SEB_SEARCH_DASH_RIGHT = 19;

	public const int RESENEMY_SEB_LVUP = 32;

	public const int RESENEMY_SEB_SKILL_DOWN = 34;

	public const int RESENEMY_SEB_MAP_EAT = 37;

	public const int RESENEMY_SEB_MAP_SLEEP = 38;

	public const int RESENEMY_SEB_LVUP_LEFT = 39;

	public ResourceManager resEnemy_;

	public const int RESWINDOW_FOUNDATION = 0;

	public const int RESWINDOW_RESEARCH_BASE = 1;

	public const int RESWINDOW_RESEARCH_NOW = 2;

	public const int RESWINDOW_MAIN_SUB = 3;

	public const int RESWINDOW_POINT_LIST = 4;

	public const int RESWINDOW_EQUIP_BALLOON = 5;

	public const int RESWINDOW_LVUP_GAUGE = 6;

	public const int RESWINDOW_EQUIP_BACK = 7;

	public const int RESWINDOW_RESEARCH_HOUSE = 8;

	public const int RESWINDOW_HEART_LIST = 9;

	public const int RESWINDOW_SEARCH_END_BAR = 10;

	public const int RESWINDOW_SEARCH_END_TITLE = 11;

	public const int RESWINDOW_BUILD_TYPE = 12;

	public const int RESWINDOW_MENU_ICON = 13;

	public const int RESWINDOW_INFO_BAR = 14;

	public const int RESWINDOW_GACHA_CURTAIN = 15;

	public const int RESWINDOW_GACHA_STAGE = 16;

	public const int RESWINDOW_BOOK_PARTS = 17;

	public const int RESWINDOW_GACHA_STAGE_CURTAIN = 18;

	public const int RESWINDOW_KINGDOM = 19;

	public const int RESWINDOW_SEARCH_NOW = 20;

	public const int RESWINDOW_CLOUD = 21;

	public const int RESWINDOW_PAPER_SNOW_FALL = 22;

	public const int RESWINDOW_REMOVE_ENEMY = 23;

	public const int RESWINDOW_FAQ_FRAME = 24;

	public ResourceManager resWindowItem_;

	public const int RESINSTALL_SEB_INSTALL_BONUS = 0;

	public const int RESINSTALL_SEB_INSTALL_BONUS_CAMPAIGN = 1;

	public const int RESINSTALL_SEB_KAIRO_WAIT = 2;

	public const int RESINSTALL_SEB_SOFUKO_WAIT = 3;

	public ResourceManager resInstallBonus_;

	public ResourceManager resWorldChip_;

	public const int RESCHINPAN_WAIT = 0;

	public const int RESCHINPAN_OK = 1;

	public const int RESCHINPAN_CAUGHT = 2;

	public ResourceManager resChinpan_;

	public const int RESSND_BGM_BATTLE_BOSS = 0;

	public const int RESSND_BGM_BATTLE_NORMAL = 1;

	public const int RESSND_BGM_BATLLE_INTRO = 2;

	public const int RESSND_BGM_MAIN = 3;

	public const int RESSND_BGM_MAIN_NIGHT = 4;

	public const int RESSND_BGM_TITLE_MAE = 5;

	public const int RESSND_BGM_TITLE_USHIRO = 6;

	public const int RESSND_BGM_UKIUKI = 7;

	public const int RESSND_SE_01 = 8;

	public const int RESSND_SE_ATTACK_ENEMY = 9;

	public const int RESSND_SE_ATTACK_HERO = 10;

	public const int RESSND_SE_CONSTRUCT_A = 11;

	public const int RESSND_SE_CONSTRUCT_B = 12;

	public const int RESSND_SE_DRUM_ROLL = 13;

	public const int RESSND_SE_KANASHIMI = 14;

	public const int RESSND_SE_KIRAN = 15;

	public const int RESSND_SE_LVUP = 16;

	public const int RESSND_SE_PINGPONG = 17;

	public const int RESSND_SE_RUNAWAY = 18;

	public const int RESSND_SE_YOROKOBI = 19;

	public const int RESSND_SE_WIN = 20;

	public const int RESSND_SE_MORNING = 21;

	public const int RESSND_SE_NIGHT = 22;

	public const int RESSND_SE_DAMAGE = 23;

	public const int RESSND_SE_DEATH = 24;

	public const int RESSND_BGM_MAIN_INTORO = 25;

	public const int RESSND_SE_SECCHI = 26;

	public const int RESSND_SE_DESTRUCT = 27;

	public const int RESSND_SE_AURA = 28;

	public const int RESSND_SE_PERFECT = 29;

	public const int RESSND_SE_MAGIC = 30;

	public const int RESSND_SE_HEAL = 31;

	public const int RESSND_SE_SLASH = 32;

	public const int RESSND_SE_WAVE = 33;

	public const int RESSND_SE_SMOKE = 34;

	public const int RESSOUND_SND_END = 35;

	public ResourceManager resSound_;

	public static readonly int[] BGM;

	public static readonly int[] SE;

	public static bool[] seCheck_;

	public int[] playSeTable_;

	public long[] playSeTime_;

	public int playSeCount_;

	public const int SOFT_NONE = 0;

	public const int SOFT_KETTEI = 1;

	public const int SOFT_SYURYOU = 2;

	public const int SOFT_MODORU = 3;

	public const int SOFT_HAI = 4;

	public const int SOFT_IIE = 5;

	public const int SOFT_KAKUNIN = 6;

	public const int SOFT_SAVE = 7;

	public const int SOFT_MENU = 8;

	public const int SOFT_MY = 9;

	public const int SOFT_HIGH_RANK = 10;

	public const int SOFT_SITE = 11;

	public const int SOFT_HOSOKU = 12;

	public const int SOFT_KAIZYO = 13;

	public const int SOFT_SYOUSAI = 14;

	public const int SOFT_HAZUSU = 15;

	public const int SOFT_KAIMEI = 16;

	public const int SOFT_ROTATE = 17;

	public const int SOFT_KAISI = 18;

	public const int SOFT_KIRIKAE = 19;

	public const int SOFT_SKIP = 20;

	public const int SOFT_MAP = 21;

	public const int SOFT_STATUS = 22;

	public const int SOFT_HELP = 23;

	public const int SOFT_AUTO = 24;

	public const int SOFT_KAIJO = 25;

	public const int SOFT_SETTEI = 26;

	public const int SOFT_MIGIHE = 27;

	public const int SOFT_CANCEL = 28;

	public const int SOFT_ESCAPE = 29;

	public const int SOFT_AURA = 30;

	public const int SOFT_RIREKI = 31;

	public const int SOFT_KIYAKU = 32;

	public const int SOFT_RENAME = 33;

	public const int SOFT_SUPPORT = 34;

	public const int SOFT_RESTORE = 35;

	public static readonly string[] softLabels_;

	public const int SYSSAVEP_END = 0;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_SAVE1_DATE = 6;

	public const int SYSSAVEI_SAVE2_DATE = 7;

	public const int SYSSAVEI_AUTO1_DATE = 8;

	public const int SYSSAVEI_AUTO2_DATE = 9;

	public const int SYSSAVEI_CURRENT_SAVE = 10;

	public const int SYSSAVEI_OPEN_HIGHSPEED = 11;

	public const int SYSSAVEI_CUR_SELECT_TYPE = 12;

	public const int SYSSAVEI_PLAY_BONUS_GOLD = 13;

	public const int SYSSAVEI_PLAY_BONUS_TIME = 14;

	public const int SYSSAVEI_EVENT_CAPTURE = 15;

	public const int SYSSAVEI_SHOW_MENU_MARKET_HISTORY = 16;

	public const int SYSSAVEI_AUTO_BATTLE_OK = 17;

	public const int SYSSAVEI_GO_MARKET_FLAG = 18;

	public const int SYSSAVEI_FIRST_BOOT = 19;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 20;

	public const int SYSSAVEI_CURRENCY = 21;

	public const int SYSSAVEI_PADMODE = 22;

	public const int SYSSAVEI_BOOT_COUNT = 23;

	public const int SYSSAVEI_OSUMAI_COUNT = 24;

	public const int SYSSAVEI_SOCCER_COUNT = 25;

	public const int SYSSAVEI_OLD_SCREEN_ORIENTATION = 26;

	public const int SYSSAVEI_OPEN_MEDAL_HISTORY = 27;

	public const int SYSSAVEI_USER_AGREEMENT = 28;

	public const int SYSSAVEI_INSTALL_BONUS_TALK = 29;

	public const int SYSSAVEI_UNITY_VERSION = 30;

	public const int SYSSAVEI_RESTORATION_DATA = 31;

	public const int SYSSAVEI_END = 32;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_MONEY_NET_HIGHSCORE = 3;

	public const int SYSSAVEL_END = 4;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_SAVE1_NAME = 2;

	public const int SYSSAVES_SAVE2_NAME = 3;

	public const int SYSSAVES_SAVE1_MONEY = 4;

	public const int SYSSAVES_SAVE2_MONEY = 5;

	public const int SYSSAVES_AUTO1_NAME = 6;

	public const int SYSSAVES_AUTO2_NAME = 7;

	public const int SYSSAVES_AUTO1_MONEY = 8;

	public const int SYSSAVES_AUTO2_MONEY = 9;

	public const int SYSSAVES_ERROR = 10;

	public const int SYSSAVES_UIM = 11;

	public const int SYSSAVES_TIME_ZONE = 12;

	public const int SYSSAVES_OLDBUY = 13;

	public const int SYSSAVES_END = 14;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_CAPTURE = 0;

	public const int SYSSAVEB_SURVIVAL_LV = 1;

	public const int SYSSAVEB_TROPHY = 2;

	public const int SYSSAVEB_CONS_ITEM = 3;

	public const int SYSSAVEB_EQUIP_ITEM = 4;

	public const int SYSSAVEB_MASTER = 5;

	public const int SYSSAVEB_MAIN_MEMBAR = 6;

	public const int SYSSAVEB_FLAG = 7;

	public const int SYSSAVEB_REBUILD = 8;

	public const int SYSSAVEB_ENEMY_BOOK = 9;

	public const int SYSSAVEB_EQUIP_LVUP = 10;

	public const int SYSSAVEB_MARKET = 11;

	public const int SYSSAVEB_KAIRO_SERVICE = 12;

	public const int SYSSAVEB_V3_COSUME_INFO = 13;

	public const int SYSSAVEB_INSTALL = 14;

	public const int SYSSAVEB_KAIRO_CLUB = 15;

	public const int SYSSAVEB_IMG_ATLAS = 16;

	public const int SYSSAVEB_END = 17;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_END = 1;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_INIT = 0;

	public const int SAVEI_YEAR = 1;

	public const int SAVEI_MONTH = 2;

	public const int SAVEI_SEC = 3;

	public const int SAVEI_CURSOR_X = 4;

	public const int SAVEI_CURSOR_Y = 5;

	public const int SAVEI_QUALITY = 6;

	public const int SAVEI_GAME_SPEED = 7;

	public const int SAVEI_ENDING = 8;

	public const int SAVEI_HUMAN_COUNT = 9;

	public const int SAVEI_SAVEDATA_VERSION = 10;

	public const int SAVEI_TIMEZONE_EFFECT = 11;

	public const int SAVEI_LV_UP_ITEM_COUNT = 12;

	public const int SAVEI_SLOT_UP_ITEM_COUNT = 13;

	public const int SAVEI_UNITY_VIERSION = 14;

	public const int SAVEI_RESTORE_OLD_LOAD = 15;

	public const int SAVEI_RESTORE_OLD_BUY = 16;

	public const int SAVEI_RESTORE_IOS_MEDAL = 17;

	public const int SAVEI_ADDED_INIT_COIN_LOG = 18;

	public const int SAVEI_END = 19;

	public static readonly int[] defSaveI_;

	public const int SAVEL_MONEY = 0;

	public const int SAVEL_END = 1;

	public static readonly long[] defSaveL_;

	public const int SAVES_NAME = 0;

	public const int SAVES_END = 1;

	public static readonly string[] defSaveS_;

	public const int SAVEB_MAP = 0;

	public const int SAVEB_CHIP_MODEL = 1;

	public const int SAVEB_SURVIVAL = 2;

	public const int SAVEB_PLAYER = 3;

	public const int SAVEB_HUMAN = 4;

	public const int SAVEB_EVENT = 5;

	public const int SAVEB_COURSE = 6;

	public const int SAVEB_SEARCH_EVENT = 7;

	public const int SAVEB_RESEARCH = 8;

	public const int SAVEB_CONSUMABLES = 9;

	public const int SAVEB_AREA = 10;

	public const int SAVEB_EQUIP = 11;

	public const int SAVEB_SKILL = 12;

	public const int SAVEB_ISLAND = 13;

	public const int SAVEB_CHAR = 14;

	public const int SAVEB_GROUP = 15;

	public const int SAVEB_REBUILD = 16;

	public const int SAVEB_ENEMY = 18;

	public const int SAVEB_TROPHY = 19;

	public const int SAVEB_INSTALL = 20;

	public const int SAVEB_CONSUME_INFOS = 21;

	public const int SAVEB_KAIRO_SERVICE = 22;

	public const int SAVEB_END = 23;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public const int DAY_SECOND = 320;

	public const int FRAME_TIME = 13;

	public const int ONE_DAY_WEEK = 4;

	public const int ENDING_YEAR = 15;

	public const int TIME_MINUTE = 60;

	public const int TIME_HOUR = 3600;

	public const int TIME_WEEK = 86400;

	public const int TIME_MONTH = 345600;

	public const int TIME_YEAR = 4147200;

	public const int TIMEZONE_MORNING = 0;

	public const int TIMEZONE_EVENING = 1;

	public const int TIMEZONE_NIGHT = 2;

	public Vector popupScriptBuffer_;

	public static string[] eventMsgs_;

	public static int currentSaveSlot_;

	public string[] characterSource_;

	public ChipModel[] chipModel_;

	public VehicleModel[] vehicleList_;

	public Character[] charList_;

	public Survival[] survivalList_;

	public Enemy[] enemyList_;

	public Stage[] stageList_;

	public Group[] groupList_;

	public Course[] courseList_;

	public Motion[] motionList_;

	public Island[] islandList_;

	public WorldChipModel[] worldChipModelList_;

	public FixEvent[] eventList_;

	public SearchEvent[] searchEventList_;

	public Skill[] skillList_;

	public Research[] researchList_;

	public Consumables[] consList_;

	public Area[] areaList_;

	public Client[] clientList_;

	public Equip[] equipList_;

	public News[] newsList_;

	public SkillGroup[] skillGroup_;

	public string[] helpText_;

	public string[] occupationList_;

	public Rebuild[] rebuildList_;

	public Talk[] talkList_;

	public Harvest[] harvestList_;

	public data.Trophy[] trophyList_;

	public Lineup[] lineupList_;

	public string[] notesList_;

	public Install[] installList_;

	public SkillEffect[] skillEffectList_;

	public WorldMap worldMap_;

	public const int HUMAN_RESIDENT = 0;

	public const int HUMAN_GUEST = 1;

	public const int HUMAN_ENEMY = 2;

	public const int HUMAN_END = 3;

	public Vector[] humans_;

	public Player player_;

	public const int WINDOW1_WIDTH = 194;

	public const int WINDOW1_HEIGHT = 148;

	public string platform_;

	public Vector strTable_;

	public const int RECT_LEFT = 0;

	public const int RECT_TOP = 1;

	public const int RECT_RIGHT = 2;

	public const int RECT_BOTTOM = 3;

	public const int RECT_END = 4;

	public const string NEWS_NAME = "南国トロピカル新聞";

	public static readonly int COLOR_COMMAND_BG;

	public static readonly int COLOR_COMMAND_TEXT;

	public static readonly int COLOR_SELECT_BG;

	public static readonly int COLOR_SELECT_TEXT;

	public static readonly int COLOR_FONT_BLACK;

	public static readonly int COLOR_FONT_LIGHTBLUE;

	public static readonly int COLOR_FONT_GRAY;

	public static readonly int COLOR_RULED_LINE;

	public static readonly int COLOR_OLD_SELECT_BG;

	public static readonly int COLOR_FONT_BLUE;

	public static readonly int DEF_COLOR_BLACK;

	public static readonly int DEF_COLOR_RED;

	public static readonly int DEF_COLOR_WHITE;

	public const int SEASON_SPRING = 0;

	public const int SEASON_SUMMER = 1;

	public const int SEASON_AUTUMN = 2;

	public const int SEASON_WINTER = 3;

	public const int SEASON_END = 4;

	public static readonly string[] SEASONNAME;

	public const int TIMING_NONE = 0;

	public const int TIMING_FRAME = 1;

	public const int TIMING_DAY = 2;

	public const int TIMING_WEEK = 3;

	public const int TIMING_MONTH = 4;

	public const int TIMING_3MONTH = 5;

	public const int TIMING_END = 6;

	public int checkScriptWait_;

	public int[] checkScriptIndex_;

	public BaseData[][] checkScriptData_;

	public static bool p904_;

	private JThread lockThread_;

	private int lockThreadCount_;

	public BillingForm receiveMedalDialog_;

	private object SaveGame_lock;

	public int saveLine_;

	public int oldBgmId_;

	private int[] playSeFinal_table;

	private const int SENDSTATE_WAIT = 0;

	private const int SENDSTATE_CONNECTING = 1;

	private int sendState_;

	private int[] crossPointTmp_;

	private int[][] crossPoint2Tmp_;

	private int[] rotatePoint_tmp;

	private float[] rotatePointF_tmp;

	private int[] rotateCellPoint_tmp;

	public const int DATA_CHIP_MODEL = 0;

	public const int DATA_CARD = 1;

	public const int DATA_VEHICLE = 2;

	public const int DATA_CHAR = 3;

	public const int DATA_ITEM = 4;

	public const int DATA_ENEMY = 5;

	public const int DATA_EVENT = 6;

	public const int DATA_SEARCH_EVENT = 7;

	public const int DATA_COURSE = 8;

	public const int DATA_AREA = 9;

	private static int[] commandArea_;

	private int[] getEvenlyDivisionArea_tmp_;

	public const int GOBJTYPE_FUKIDASHI = 0;

	public const int GOBJTYPE_HUMAN = 1;

	public const int GOBJTYPE_MAPCHIP = 2;

	public const int GOBJTYPE_VEHICLE = 3;

	public const int GOBJTYPE_GAME = 4;

	public const int GOBJTYPE_EFFECT = 5;

	public const int GOBJTYPE_ENEMY = 6;

	public const int GOBJTYPE_HARVEST_ICON = 7;

	public const int GOBJTYPE_WORLD_CHIP = 8;

	public const int GOBJTYPE_INVEST_HELI = 9;

	public const int GOBJTYPE_MAP_VEHICLE = 10;

	public const int GOBJTYPE_MAIN_VEHICLE = 11;

	public const int GOBJTYPEBITS_ALL = 268435455;

	public const int GOBJTYPEBITS_2D = 1;

	public const int GOBJP_TYPE = 0;

	public const int GOBJP_ID = 1;

	public const int GOBJP_DEPTH = 2;

	public const int GOBJP_SEB = 3;

	public const int GOBJP_FRAME = 4;

	public const int GOBJP_X = 5;

	public const int GOBJP_Y = 6;

	public const int GOBJP_FLAG = 7;

	public const int GOBJP_LAYER = 8;

	public const int GOBJP_ALPHA = 9;

	public const int GOBJP_END = 10;

	private int[] gameObjectSize_;

	private int[][][] gameObjects_;

	public const int ZSCALE = 100;

	public const int ZLIST_NORMAL = 0;

	public const int ZLIST_OFFSCREEN1 = 1;

	public const int ZLIST_OFFSCREEN2 = 2;

	public const int ZLIST_TMP = 3;

	public const int ZLIST_END = 4;

	public Vector depthCheck_;

	private int[] getContainRect_tmp;

	private int[] compositeRect_;

	private short[] compositeRectShort_;

	private static float[] getInscribedCircle_result;

	private static float[] getCircumscribedCircle_result;

	private static float[] getEscribedCircle_result;

	private static int[] miniWindowPos;

	private int[] drawSeb_tmp;

	private int[] getBRectSeb_tmp;

	private static JRandom random;

	private int[] getIsometricView_tmp;

	private int[] getCellCenter_tmp;

	private int[] transormTopView_tmp;

	private int[] transormIsometricView_tmp;

	private static int[] getImageRect_tmp;

	public const int NODE_COST = 0;

	public const int NODE_HCOST = 1;

	public const int NODE_X = 2;

	public const int NODE_Y = 3;

	public const int NODE_FROM_X = 4;

	public const int NODE_FROM_Y = 5;

	public const int NODE_FIX = 6;

	public const int NODE_QUEUE = 7;

	public const int NODE_END = 8;

	public static readonly int[][] DIRECT1;

	public static readonly int[][] DIRECT2;

	public static readonly int[][] DIRECT3;

	public static readonly int[] DIRECT3_DIR;

	public static readonly int[][] DIRECT4;

	private int[] getNearNeighborNode_list;

	public const int EFFECT_ID = 0;

	public const int EFFECT_X = 1;

	public const int EFFECT_Y = 2;

	public const int EFFECT_SEB = 3;

	public const int EFFECT_FRAME = 4;

	public const int EFFECT_END = 5;

	public Vector effect_;

	public const int EFF_TYPE_DESTRUCT = 0;

	public const int EFF_TYPE_SET_CHIP = 1;

	public const int EFF_TYPE_ADD_POINT = 2;

	public const int EFF_TYPE_ADD_MONOEY = 3;

	public const int EFF_TYPE_ADD_HARVEST_MONEY = 4;

	private static readonly int[] jumpTable_;

	public const int TIME_ZONE_EARLY_MORNING = 0;

	public const int TIME_ZONE_DAY_TIME = 1;

	public const int TIME_ZONE_EVENING = 2;

	public const int TIME_ZONE_NIGHT = 3;

	public const int POPUP_CHAR = 0;

	public const int POPUP_X = 1;

	public const int POPUP_FRAME = 2;

	public const int POPUP_STEP = 3;

	public const int POPUP_END = 4;

	private Vector popupBuff_;

	private Vector eventFormStock_;

	public const int BALLOON_OOKEGA = 0;

	public const int BALLOON_TIRYOUTYUU = 1;

	public const int BALLOON_IE_GA_NAI = 2;

	public const int BALLOON_IKU_TOKORO_NAI = 3;

	public const int BALLOON_HUSOKU = 4;

	public const int BALLOON_AKI = 5;

	public const int BALLOON_IDOU_MOTO = 6;

	public const int BALLOON_RAKUSYOU = 7;

	public const int BALLOON_YAYA_KANTAN = 8;

	public const int BALLOON_OSORERUNA = 9;

	public const int BALLOON_IKERUYO = 10;

	public const int BALLOON_MUZUKASII = 11;

	public const int BALLOON_GANBATTE = 12;

	public const int BALLOON_KASHIKOSA = 13;

	public const int BALLOON_NAKAYOSHI = 14;

	public const int BALLOON_DEKIMASHITA = 15;

	public const int BALLOON_KENKYUUJO_GA_NAI = 16;

	public const int BALLOON_IRASSYAI = 17;

	public const int BALLOON_START = 18;

	public const int BALLOON_SAISYONO_NAKAMA = 19;

	public const int BALLOON_SYUPPATU = 20;

	public const int BALLOON_DOUZO = 21;

	public const int BALLOON_ARIGATOU = 22;

	public const int BALLOON_TOUTYAKU = 23;

	public const int BALLOON_ONAKA_SUITA = 24;

	public const int BALLOON_KANSEI = 25;

	public const int BALLOON_KAIHUKU = 26;

	public const int BALLOON_SYUURI_KANRYOU = 27;

	public const int BALLOON_SYUURI_TYU = 28;

	public const int BALLOON_KAITIKUSUMU = 29;

	public const int BALLOON_BOKUJOU_NAI = 30;

	public const int BALLOON_KOUJI_MATI = 31;

	public const int BALLOON_KEIKENTI = 32;

	public const int BALLOON_MISEGA_TOOI = 33;

	public const int BALLOON_MANINKA = 34;

	public const int BALLOON_MEIBUTU = 35;

	public const int BALLOON_YADO_GA_TOOI = 36;

	public const int BALLOON_SYUUKAKU_DEKINAI = 37;

	public const int BALLOON_ID_MAX = 38;

	public static string[] BalloonTexts;

	private bool[] isBalloonTextRed;

	private long playBonusTmpTime_;

	private long playBonusTmpSec_;

	public static readonly int[][] VISIT_QUEUE_OFFSET;

	private int[] getVisitOrderPosition_tmp;

	public const int CALL_MODE_ADMOB = 0;

	public const int CALL_MODE_MENU = 1;

	public const int CALL_MODE_MASTER = 2;

	public Vector purchaseItemEvent_;

	public static bool receiveMarketItemOk;

	public const int RANK_TOP_SCORE = 0;

	public const int RANK_MY_RANK = 1;

	public const int RANK_MAX = 2;

	public const int RANK_END = 3;

	private JDate date_;

	public const int TROPHY_KAIROKUN = 0;

	public const int TROPHY_GAMECLEAR = 1;

	public const int TROPHY_ENIGMA = 2;

	public const int TROPHY_BEAST = 3;

	public const int TROPHY_RESIDENT = 4;

	public const int TROPHY_EXPEDITION = 5;

	public const int TROPHY_END = 6;

	public const int BUTTON_ACCOUNTDELETE_VALUE = 20220808;

	public static bool IsAccountDeleteEnable => false;

	public void RestorationData()
	{
	}

	public void RestorationData(bool forcingRestore)
	{
	}

	public static AppData GetInstance()
	{
		return null;
	}

	public static bool CheckInstance()
	{
		return false;
	}

	private void Init()
	{
	}

	public int GetMedalsNum()
	{
		return 0;
	}

	public int GetNumGameMedals()
	{
		return 0;
	}

	public int GetNumPurchaseMedals()
	{
		return 0;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem()
	{
		return false;
	}

	public void SaveSystem()
	{
	}

	public void NewGame(int slot, Enemy firstFriend, string islandName, bool takeData, bool hard)
	{
	}

	public void InitCheckScriptData()
	{
	}

	public void InitGameData()
	{
	}

	public void SaveGame(bool auto)
	{
	}

	private void OnSaveGameBegin(bool auto)
	{
	}

	private void Lock()
	{
	}

	private void Unlock()
	{
	}

	private void OnSaveGame(bool auto)
	{
	}

	public int GetSaveTime()
	{
		return 0;
	}

	public static int GetSaveTime(int year, int month, int sec)
	{
		return 0;
	}

	public int[] SplitSaveTime(int val)
	{
		return null;
	}

	public void LoadGame(int slot, bool auto)
	{
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public void PlayBgm(int bgm)
	{
	}

	public void ResumeBgm()
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlaySeFinal()
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public long GetHighScore()
	{
		return 0L;
	}

	public void SetHighScore(long score)
	{
	}

	public long GetNetHighScore()
	{
		return 0L;
	}

	public void SetNetHighScore(long score)
	{
	}

	public long GetMoneyHighScore()
	{
		return 0L;
	}

	public void SetMoneyHighScore(long score)
	{
	}

	public long GettMoneyNetHighScore()
	{
		return 0L;
	}

	public void SettMoneyNetHighScore(long score)
	{
	}

	public void SendSaveData(string text)
	{
	}

	public void SendSaveData(string text, bool scratchpad)
	{
	}

	public void SendSaveData(string text, bool scratchpad, Exception th)
	{
	}

	public void SendSaveData(string text, int type)
	{
	}

	public void SendSaveData(string text, int type, Exception th)
	{
	}

	private void Draw(string err)
	{
	}

	private void Draw(string err, bool copy)
	{
	}

	public static void Post(string url, string file, string index, string date, byte[] data)
	{
	}

	public int[] GetCrossPoint(int x1, int y1, int x2, int y2, bool side)
	{
		return null;
	}

	public int[][] GetCrossPoint(int x1, int y1, int x2, int y2)
	{
		return null;
	}

	public int DateToTime(int year, int month, int day, int time)
	{
		return 0;
	}

	public int DateToDays(int year, int month, int week)
	{
		return 0;
	}

	public int[] RotatePoint(int x, int y, int dir)
	{
		return null;
	}

	public float[] RotatePoint(float x, float y, int dir)
	{
		return null;
	}

	public int[] RotateCellPoint(int x, int y, int dir)
	{
		return null;
	}

	public bool RemoveAllMenuForms()
	{
		return false;
	}

	public bool RemoveAllSubForms()
	{
		return false;
	}

	public BaseData[] AdjustDataList(BaseData[] list, int id)
	{
		return null;
	}

	public static bool CheckTimeZone(int time, int start, int end)
	{
		return false;
	}

	public static int Search(int[] array, int key)
	{
		return 0;
	}

	public static int Search(int[] array, int key, int none)
	{
		return 0;
	}

	public static int Search(string[] array, string key)
	{
		return 0;
	}

	public static int Search(string[] array, string key, int none)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int GetMainBGM()
	{
		return 0;
	}

	public static void Gc()
	{
	}

	public static void Sort(int[] list)
	{
	}

	public static void Sort(int[] list, bool order)
	{
	}

	internal bool CheckPointInPolygon(int x, int y, int[][] aPoint)
	{
		return false;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public void BubbleSort(int[] list)
	{
	}

	public void ClearZSortObjects()
	{
	}

	public void ClearZSortObjects(int listId)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer)
	{
	}

	public void InsertVehicleObject(int type, int id, int depth, int x, int y, int height, int frame, int dir)
	{
	}

	public void InsertVehicleObject(int type, int id, int depth, int x, int y, int height, int frame, int dir, int rideChar)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer, int alpha)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist, int typeBits)
	{
	}

	public void DrawLight(Graphics g, int x, int y, int seb, int frame, int sizeOff)
	{
	}

	public void DrawSebImage(Graphics g, int x, int y, int[] sp, Image img)
	{
	}

	public void Zsort(int zlist)
	{
	}

	public void Zsort(int zlist, bool quick)
	{
	}

	private void QuickSort(int[][] a, int i, int j)
	{
	}

	private int Pivot(int[][] a, int i, int j)
	{
		return 0;
	}

	private int Partition(int[][] a, int i, int j, int x)
	{
		return 0;
	}

	public void AddPopupScriptBuffer(int[] script, int popId, string popMsg)
	{
	}

	public int[] GetContainRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return null;
	}

	public bool CheckQuality()
	{
		return false;
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding, int anchor)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding, int anchor)
	{
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y, int padding)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public int[] CompositeRect(int[] rc1, int[] rc2)
	{
		return null;
	}

	public int[] CompositeRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return null;
	}

	public short[] CompositeRect(short[] rc1, short[] rc2)
	{
		return null;
	}

	public short[] CompositeRect(short x1, short y1, short w1, short h1, short x2, short y2, short w2, short h2)
	{
		return null;
	}

	public int RotaryMotion(int angle, int scale)
	{
		return 0;
	}

	public static int RoundFloat(float value)
	{
		return 0;
	}

	public static int RandomChoice(int[] ratio)
	{
		return 0;
	}

	public static int RandomChoice(int[] ratio, int ratioTotal)
	{
		return 0;
	}

	public bool IsTimeEffectEnable()
	{
		return false;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public string Replace(string text, string args)
	{
		return null;
	}

	public static float[] GetInscribedCircle(float ax, float ay, float bx, float by, float cx, float cy)
	{
		return null;
	}

	public static float[] GetCircumscribedCircle(float ax, float ay, float bx, float by, float cx, float cy)
	{
		return null;
	}

	public static float[] GetEscribedCircle(float ax, float ay, float bx, float by, float cx, float cy, int side)
	{
		return null;
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor)
	{
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor, int height)
	{
	}

	public static string Format(int v, int len, char pad)
	{
		return null;
	}

	public void AddErrorLog(string log)
	{
	}

	public static int GetMinIndex(int[] list)
	{
		return 0;
	}

	public static int GetMaxIndex(int[] list)
	{
		return 0;
	}

	public static int GetMinAbsIndex(int[] list)
	{
		return 0;
	}

	public static int GetMaxAbsIndex(int[] list)
	{
		return 0;
	}

	public static int GetMinValue(int[] list)
	{
		return 0;
	}

	public static int GetMaxValue(int[] list)
	{
		return 0;
	}

	public static int GetMinAbsValue(int[] list)
	{
		return 0;
	}

	public static int GetMaxAbsValue(int[] list)
	{
		return 0;
	}

	public static int[] ExpandArray(int[] list, int newLength)
	{
		return null;
	}

	public static int[] GetIntArray(string src)
	{
		return null;
	}

	public static int[][] GetInt2Array(string src)
	{
		return null;
	}

	public static int[][][] GetInt3Array(string src)
	{
		return null;
	}

	public byte[] BooleanToByteArray(bool[] bools)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src, int size)
	{
		return null;
	}

	public byte[] IntToByteArray(int[] ints)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src, int size)
	{
		return null;
	}

	public int[] IntegerVectorToIntAry(Vector ary)
	{
		return null;
	}

	public int FrameToMilliSecond(int frame)
	{
		return 0;
	}

	public void DrawWindow(Graphics g, int width, int height, int top, string title, bool origin)
	{
	}

	public void DrawMiniWindow(Graphics g, int x, int y, int width, int height)
	{
	}

	public static void DrawMiniWindow(Graphics g, int w, int h, int wipeRatio)
	{
	}

	public static void DrawMiniWindow(Graphics g, int w, int h, int wipeRatio, bool center)
	{
	}

	public static void DrawMiniWindow(Graphics g, int w, int h, int wipeRatio, bool center, int addOffsetY)
	{
	}

	public static void DrawGradationBox(Graphics g, int x, int y, int w, int h, int[] topColor, int[] bottomColor)
	{
	}

	public static void DrawGradationBox(Graphics g, int x, int y, int w, int h, int colorType, int[] topColor, int[] bottomColor)
	{
	}

	public void DrawBox(Graphics g, int x, int y, int w, int h)
	{
	}

	public void DrawBoxOrignal(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBoxOrignal(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int head)
	{
	}

	public void DrawArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void FillArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void DrawFillArcRect(Graphics g, int x, int y, int w, int h, int r, int r0, int g0, int b0, int r1, int g1, int b1)
	{
	}

	public void DrawFillArcRect(Graphics g, int x, int y, int w, int h, int r, int color1, int color2)
	{
	}

	public void Draw3DBox(Graphics g, int offset_x, int offset_y, int width, int height, int[][] colors)
	{
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public int[] DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000)
	{
		return null;
	}

	public int[] DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000, int maxWidth, int maxHeight)
	{
		return null;
	}

	public void DrawSebU(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int ucnt)
	{
	}

	public void DrawSebU(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int layer, int ucnt)
	{
	}

	public void DrawSebV(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int vcnt)
	{
	}

	public void DrawSeb(Graphics g, int x, int y, Seb seb, Image img, int frame)
	{
	}

	public void DrawSebReverse(Graphics g, int x, int y, Seb seb, int frame, Image[] imgs)
	{
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static float ClampMax(float val, float max)
	{
		return 0f;
	}

	public static int Max(int v1, int v2)
	{
		return 0;
	}

	public static int Min(int v1, int v2)
	{
		return 0;
	}

	public static string CommaSeparate(long value)
	{
		return null;
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public void DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange, bool touch)
	{
	}

	public void DrawHorizontallScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public static void Randomize(long seed)
	{
	}

	public static int Random(int n)
	{
		return 0;
	}

	public static int GetRand(int range)
	{
		return 0;
	}

	public static int GetRandInt(int range)
	{
		return 0;
	}

	public static int GetRand(int range1, int range2)
	{
		return 0;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi, int stepY)
	{
		return 0;
	}

	public int GetIsometricX(int xi, int yi, int stepX)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetIsometric(int xi, int yi)
	{
		return null;
	}

	public int[] GetIsometric(int xi, int yi, int stepX, int stepY)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public int TransormTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public int[] TransormTopView(int isoX, int isoY)
	{
		return null;
	}

	public int TransormIsometricViewX(int topX, int topY)
	{
		return 0;
	}

	public int TransormIsometricViewY(int topX, int topY)
	{
		return 0;
	}

	public int[] TransormIsometricView(int topX, int topY)
	{
		return null;
	}

	public long IntsToLong(int hi, int lo)
	{
		return 0L;
	}

	public static long Sum(long[] list)
	{
		return 0L;
	}

	public static int Sum(int[] list)
	{
		return 0;
	}

	public static int Avg(int[] list)
	{
		return 0;
	}

	public static void ArrayInit(int[] list, int value)
	{
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(object[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(Vector list, int index1, int index2)
	{
	}

	public static void ArrayInit(int[][] list, int value)
	{
	}

	public static void ArrayInit(bool[][] list, bool value)
	{
	}

	public static int[] ArrayCopy(int[] list)
	{
		return null;
	}

	public static int[][] ArrayCopy(int[][] list)
	{
		return null;
	}

	public static int[][][] ArrayCopy(int[][][] list)
	{
		return null;
	}

	public static int[] GetImageRect(Image img)
	{
		return null;
	}

	public int[] SearchScript(int[][] script, int scrId)
	{
		return null;
	}

	public int GetSeasonTime(int month, int time)
	{
		return 0;
	}

	public int GetSeasonHour(int month, int time)
	{
		return 0;
	}

	public void DrawRankingGauge(Graphics g, int x, int y, int w, int value, int max, int color)
	{
	}

	public void DrawGauge(Graphics g, int x, int y, int w, int value, int max, Seb seb)
	{
	}

	public void DrawGauge(Graphics g, int x, int y, int w, int value, int max, Seb seb, int fillFrame)
	{
	}

	public void DrawGauge(Graphics g, int x, int y, int w, int value, int max, Seb seb, int bgLeftFrame, int bgRightFrame, int bgMiddleFrame, int fillFrame)
	{
	}

	public static int Easing2(int v0, int v1, int length, int frame, int edging)
	{
		return 0;
	}

	public void LoadGameData()
	{
	}

	public bool IsSelectModeNormal()
	{
		return false;
	}

	public RouteNode GetNearNeighborNode(Map map, RouteNode[][] nodeMap, int x, int y, int routeType)
	{
		return null;
	}

	public MapChip GetLowestMapChip(Map map, RouteNode[][] nodeMap, int xi, int yi)
	{
		return null;
	}

	public void AddEffect(int type, int x, int y, int seb)
	{
	}

	public void AddSetChipEffect(int paramType, int param, int x, int y, int wait)
	{
	}

	public void AddEffectAddPoint(Player.POINT type, int value, int x, int y)
	{
	}

	public void AddEffAddMoney(int money, int x, int y, int anc)
	{
	}

	public void AddEffAddHarvestMoney(int modelID, int money, int x, int y, int anc)
	{
	}

	public void UpdataEffect()
	{
	}

	public void RegistZSortEffect(int ofx, int ofy)
	{
	}

	public void DrawMainAreaEffect(Graphics g, int ofx, int ofy)
	{
	}

	public void RemoveSetChipEffect()
	{
	}

	public bool SearchEffect(int type)
	{
		return false;
	}

	public void DrawEffect(Graphics g, int x, int y, int seb)
	{
	}

	public void DrawEffect(Graphics g, int x, int y, int seb, bool se)
	{
	}

	public void DrawEffect(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public void DrawEffect(Graphics g, int x, int y, int seb, int frame, bool se)
	{
	}

	private void PlayEffectSe(int seb)
	{
	}

	public int GetEffectMaxFrame(int seb)
	{
		return 0;
	}

	public bool CheckEffectHit(int seb, int frame)
	{
		return false;
	}

	public int GetTimeZone()
	{
		return 0;
	}

	public static int GetNumWidth(long num)
	{
		return 0;
	}

	public void DrawLong(Graphics g, ResourceManager res, int seb, int frame, int layer, int x, int y, int w)
	{
	}

	public void DrawRepeat(Graphics g, ResourceManager res, int seb, int frame, int x, int y)
	{
	}

	public void DrawRepeat(Graphics g, ResourceManager res, int seb, int frame, int x, int y, int layer)
	{
	}

	public void DrawRepeat(Graphics g, ResourceManager res, int seb, int frame, int x, int y, int layer, int width)
	{
	}

	public void DrawMater(Graphics g, int sebID, int x, int y, int ratio)
	{
	}

	public void DrawMater(Graphics g, ResourceManager res, int sebID, int x, int y, int ratio)
	{
	}

	public void DrawScaleMater(Graphics g, int sebID, int x, int y, int ratio, int width)
	{
	}

	public void DrawScaleMater(Graphics g, ResourceManager res, int sebID, int x, int y, int ratio, int width)
	{
	}

	public static void DrawNumAnime(Graphics g, string value, int seb, int x, int y, int padding, int anchor, int[] table, int frame, bool reverse, int interval)
	{
	}

	public void AddPopup(string txt)
	{
	}

	public void AddPopup(string txt, int charID)
	{
	}

	public void RemoveAllPopup()
	{
	}

	public void UpdataPopup()
	{
	}

	public void DrawPopup(Graphics g, int ofx, int ofy)
	{
	}

	public bool ExeEvent(int state)
	{
		return false;
	}

	public bool StartEvent(int index)
	{
		return false;
	}

	public bool StartEvent(int index, int charType, int charIndex, string rep)
	{
		return false;
	}

	public bool CheckEvent(int index)
	{
		return false;
	}

	public void DrawBalloon(Graphics g, int type, int x, int y)
	{
	}

	public void DrawBalloon(Graphics g, int type, int x, int y, int leftAdd, int rightAdd)
	{
	}

	public void DrawBalloonOld(Graphics g, int type, int x, int y)
	{
	}

	public bool PlayBonusCount()
	{
		return false;
	}

	public void DrawNumStar(Graphics g, int val, int x, int y)
	{
	}

	public void DrawNumResearchIcon(Graphics g, Research res, int x, int y, int num)
	{
	}

	public static int GetPageMax(int size, int onePageMax)
	{
		return 0;
	}

	public static int GetRatio(long now, long max)
	{
		return 0;
	}

	public static bool CheckLength(object[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(short[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(byte[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(Vector v, int index)
	{
		return false;
	}

	public int DrawCommaNum(Graphics g, int seb, long value, int x, int y, int anchor)
	{
		return 0;
	}

	public int GetVisitLastLineQueueIndex(int humanType, int xi, int yi)
	{
		return 0;
	}

	public int GetGoVisitNum(int humanType, int xi, int yi)
	{
		return 0;
	}

	public int[] GetVisitOrderPosition(int ax, int ay, int index, int dir)
	{
		return null;
	}

	public static int DrawMoneyNumImage(Graphics g, string value, int seb, int x, int y, int padding, int anchor, sbyte type)
	{
		return 0;
	}

	public static string PasswordEncode(byte[] src)
	{
		return null;
	}

	public static byte[] PassworDecode(string src)
	{
		return null;
	}

	public void SaveNextGame()
	{
	}

	public void LoadNextGame()
	{
	}

	public static string GetMarketProductId(string V2developerPayload)
	{
		return null;
	}

	public static int IndexOf(object[] ary, object obj)
	{
		return 0;
	}

	public static bool SendMail(string address, string subject, string body)
	{
		return false;
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public static bool CallIntroduction(int mode)
	{
		return false;
	}

	public static bool CallTwitter(string title, string text, int mode)
	{
		return false;
	}

	public void MarketCallBack(MarketConvert.MarketConvertData item, int type, int id)
	{
	}

	public int GetRealDate()
	{
		return 0;
	}

	public long GetTimeSec()
	{
		return 0L;
	}

	public JTimeZone GetCalendarTimeZone()
	{
		return null;
	}

	public JCalendar GetCalendar(long ms)
	{
		return null;
	}

	public long GetNextDay4HourSec(long sec)
	{
		return 0L;
	}

	public JCalendar GetNextDay4Hour(long time)
	{
		return null;
	}

	public int GetTicketNum()
	{
		return 0;
	}

	public int AddTicket(int add, int addType, SubForm.GET_COIN_TYPE eGetCoinType)
	{
		return 0;
	}

	private string GetDeveloperPayloadToProductToProductID(string payload)
	{
		return null;
	}

	public void RestoreiOSMedal()
	{
	}

	public static bool IsJapaneseStyle()
	{
		return false;
	}

	public static bool IsKO()
	{
		return false;
	}

	public bool OpenAreaEvent()
	{
		return false;
	}

	public static void AccountDeleteButton(Graphics g, int x, int y, int anchor = 1)
	{
	}

	public static bool AccountDeleteEvent(TouchEvent e)
	{
		return false;
	}
}
