using game;
using java.io;
using kairo.unity.ui;

namespace data;

public class SearchEvent : BaseData
{
	public sbyte oneLimit_;

	public int[][] showObj_;

	public int[][] findScript_;

	public int[][] termScript_;

	public int[][] trueScript_;

	public int[][] falseScript_;

	public int exeNum_;

	public const int SHOW_OBJ_NAZO_ICON = 0;

	public const int SHOW_OBJ_BURIED = 1;

	public const int SHOW_OBJ_ROCK = 2;

	public const int SHOW_OBJ_WOOD = 3;

	public const int SHOW_ENEMY = 4;

	public const int SHOW_CAUGHT = 5;

	public const int SHOW_GROW = 6;

	public const int SHOW_CASKET = 7;

	public const int SHOW_HEAL_SPOT = 8;

	public const int SHOW_NONE = 9;

	public const int SHOW_OBJ_GRASS = 10;

	public const int SHOW_OBJ_CAVE = 11;

	public const int SHOW_CHINPAN = 12;

	public const int SHOW_CHARACTER = 13;

	public const int SHOW_WOOD_CASKET = 14;

	public const int EVENT_TYPE_EMOTION_ICON = 0;

	public const int EVENT_TYPE_WAIT = 1;

	public const int EVENT_TYPE_SEARCH_BATTLE = 2;

	public const int EVENT_TYPE_GET_POINT = 3;

	public const int EVENT_TYPE_CASKET = 4;

	public const int EVENT_TYPE_EX_BATTLE = 5;

	public const int EVENT_TYPE_CHAR_FREE = 6;

	public const int EVENT_TYPE_CHAR_TALK = 7;

	public const int EVENT_TYPE_RESCUE_EVENT = 8;

	public const int EVENT_TYPE_CALL_EVENT = 9;

	public const int EVENT_TYPE_END_SEARCH = 10;

	public const int EVENT_TYPE_SHOVEL = 11;

	public const int EVENT_TYPE_HAMMER = 12;

	public const int EVENT_TYPE_HATCHET = 13;

	public const int EVENT_TYPE_USE_ITEM_GROW = 14;

	public const int EVENT_TYPE_NONUSE_ITEM_GROW = 15;

	public const int EVENT_TYPE_FLYING_OBJ = 16;

	public const int EVENT_TYPE_EX_CASKET = 17;

	public const int EVENT_TYPE_TALK_ENEMY = 18;

	public const int EVENT_TYPE_SLEEP = 19;

	public const int EVENT_TYPE_USE_ITEM = 20;

	public const int EVENT_TYPE_BATTLE = 21;

	public const int EVENT_TYPE_IGNORE = 22;

	public const int EVENT_TYPE_DETOUR = 23;

	public const int EVENT_TYPE_GRASS = 24;

	public const int EVENT_TYPE_ADD_ACHIEVE = 25;

	public const int EVENT_TYPE_TALK = 26;

	public const int EVENT_TYPE_RESERVE_CASKET = 27;

	public const int TERM_DIG_CHECK = 0;

	public const int TERM_BREAK_CHECK = 1;

	public const int TERM_GROW_CHECK = 2;

	public const int TERM_SLEEP_CHECK = 3;

	public const int EMOTION_ICON_TEAR = 0;

	public const int EMOTION_ICON_HEART = 1;

	public const int EMOTION_ICON_HATENA = 2;

	public const int EMOTION_ICON_BIKKURI = 3;

	public const int EMOTION_ICON_MEAT = 4;

	public const int EMOTION_ICON_BATU = 5;

	public const int EMOTION_ICON_GLASSES = 6;

	public const int EMOTION_ICON_IMPACT = 7;

	public const int OBJ_TYPE = 0;

	public const int OBJ_X = 1;

	public const int OBJ_Y = 2;

	public const int OBJ_FRAME = 3;

	public const int OBJ_INDEX = 4;

	public const int OBJ_SHOW = 5;

	public const int OBJ_STATE = 6;

	public const int OBJ_VIEW_AREA = 7;

	public const int OBJ_NAZO_TYPE = 8;

	public const int OBJ_CAUGHT = 9;

	private static int[] tmpPos_;

	public static SearchEvent UnPack(string s)
	{
		return null;
	}

	public bool Check()
	{
		return false;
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

	public int[][] GetEventObj(int ofx, int ofy)
	{
		return null;
	}

	public static void Draw(Graphics g, int[] obj, int ofx, int ofy, Course course)
	{
	}

	public void AddCommandFind(SearchCourse area)
	{
	}

	public void AddCommandTrue(SearchCourse area)
	{
	}

	public void AddCommandFalse(SearchCourse area)
	{
	}

	private void AddCommand(SearchCourse area, int[][] script)
	{
	}

	public bool CheckTerm(SearchCourse searchCourse)
	{
		return false;
	}
}
