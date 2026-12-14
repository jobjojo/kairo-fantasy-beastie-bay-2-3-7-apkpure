using form;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace surface;

public class GameView : SurfaceBase
{
	internal static GameView instance_;

	internal IApplication app_;

	internal Canvas canvas_;

	internal TouchEffectManager effMan_;

	internal FormManager formMan_;

	internal static Image[] images_;

	internal static readonly string[] FILENAMES;

	internal static readonly int[] IMAGE_WIDTH;

	public const int TEX_LEFT_ARW = 0;

	public const int TEX_RIGHT_ARW = 1;

	public const int TEX_LEFT_ARW_L = 2;

	public const int TEX_RIGHT_ARW_L = 3;

	public const int TEX_MINUS = 4;

	public const int TEX_PLUS = 5;

	public const int TEX_MINUS_L = 6;

	public const int TEX_PLUS_L = 7;

	public const int TEX_MARKER_LEFT = 8;

	public const int TEX_MARKER_CENTER = 9;

	public const int TEX_MARKER_RIGHT = 10;

	public const int TEX_TRACK_BAR = 11;

	public const int TEX_UP_ARW = 12;

	public const int TEX_DOWN_ARW = 13;

	public const int TEX_UP_ARW_L = 14;

	public const int TEX_DOWN_ARW_L = 15;

	public static readonly int[][] TEXTURES;

	internal const int T_IMG = 0;

	internal const int T_X = 1;

	internal const int T_Y = 2;

	internal const int T_U = 3;

	internal const int T_V = 4;

	internal const int T_W = 5;

	internal const int T_H = 6;

	internal Image render_;

	internal Graphics g_;

	public const int ID_TITLEMENU = 0;

	public const int ID_DLGPAGE = 1;

	public const int ID_DLGCMD = 2;

	public const int ID_DLGSEL = 3;

	public const int ID_KEYCLICK = 4;

	public const int ID_KEYPRESS = 5;

	public const int ID_KEYDOWN = 6;

	public const int ID_KEYUP = 7;

	public const int ID_MAINMENU = 8;

	public const int ID_SUBMENU = 9;

	public const int ID_LIST = 10;

	public const int ID_SLIST = 11;

	public const int ID_VSCROLLBAR = 12;

	public const int ID_VSCROLLBTN = 13;

	public const int ID_VSCROLLBAR2 = 14;

	public const int ID_VSCROLLBAR3 = 15;

	public const int ID_UNMARKER = 16;

	public const int ID_CAMERA = 17;

	public const int ID_ARROW = 18;

	public const int ID_TRACKBAR = 19;

	public const int ID_PLUS = 20;

	public const int ID_MINUS = 21;

	public const int ID_OVER = 22;

	public const int ID_ARROW_UD = 23;

	public const int ID_ENTER = 24;

	public const int ID_SEL = 25;

	public const int ID_SIDE_KEY = 26;

	public const int ID_SIDE_PAD_OPEN = 27;

	public const int ID_NONE = 28;

	public const int ID_ARROW_PRESS = 29;

	public const int ID_ARROW_UD_PRESS = 30;

	public const int ID_PLUS_PRESS = 31;

	public const int ID_MINUS_PRESS = 32;

	public const int ID_DRUG_SEL = 33;

	public const int ID_HIGH_SCORE = 34;

	internal static readonly int[][] TOUCHPARAMS;

	private const int TPARAM_LEFT = 0;

	private const int TPARAM_RIGHT = 1;

	private const int TPARAM_TOP = 2;

	private const int TPARAM_BOTTOM = 3;

	private const int TPARAM_COLLISION = 4;

	private const int TPARAM_SCREEN = 5;

	public const int VALUE_KEY = 65536;

	public const int VALUE_SELECT = 131072;

	public const int VALUE_SELMENU = 196608;

	public const int VALUE_SCROLL = 262144;

	public const int VALUE_BUILDCATEGORY = 327680;

	public const int VALUE_QUALITY = 393216;

	public const int VALUE_GAMESPEED = 458752;

	public const int VALUE_BGM_VOLUME = 524288;

	public const int VALUE_SE_VOLUME = 589824;

	public const int VALUE_CURRENCY = 655360;

	public const int VALUE_ORIENTATION = 720896;

	public const int VALUE_1 = 786432;

	public const int VALUE_2 = 851968;

	public const int VALUE_3 = 917504;

	public const int VALUE_4 = 983040;

	public const int VALUE_RESLUT = 1048576;

	public const int VALUE_SELECT_X = 1114112;

	public const int VALUE_SELECT_Y = 1179648;

	public const int VALUE_BATTLE_EDIT_MAP = 1245184;

	public const int VALUE_FOCUS = 1310720;

	public const int VALUE_MODE = 1376256;

	public const int VALUE_SHOP_TAB = 1441792;

	public const int VALUE_ITEM_TAB = 1507328;

	public const int VALUE_PICTURE_BOOK = 1572864;

	public const int VALUE_BATTLE_FOCUS = 1638400;

	public const int VALUE_BATTLE_INPUT_SELECT = 1703936;

	public const int VALUE_BATTLE_SUB_INPUT = 1769472;

	public const int VALUE_BATTLE_FOCUS_X = 1835008;

	public const int VALUE_BATTLE_FOCUS_Y = 1900544;

	public const int VALUE_BATTLE_FOCUS_XY = 1966080;

	public const int VALUE_BATTLE_TARGET = 2031616;

	public const int VALUE_GAME_MAP_CHANGE_SELECT = 2097152;

	public const int VALUE_MASTER_EDIT_MAP = 2162688;

	public const int VALUE_HARD_SELECT = 2228224;

	public const int VALUE_RESEARCH_NUM_INPUT = 2293760;

	public const int VALUE_MAIN_MENU_FOCUS = 2359296;

	public const int VALUE_ENEMY_LIST_FOCUS = 2424832;

	public const int VALUE_TITLE_AD_OFF = 2490368;

	public const int VALUE_PRESS_FAQ = 2555904;

	public const int VALUE_PRESS_INSTALL_BONUS = 2621440;

	public const int VALUE_PAGE_RIGHT = 2686976;

	public const int VALUE_PAGE_LEFT = 2752512;

	public const int VALUE_BUILDCATEGORY_RIGHT = 2818048;

	public const int VALUE_BUILDCATEGORY_LEFT = 2883584;

	internal Font font_;

	internal long markComponentKey_;

	private int markComponentFrame_;

	private bool capture_;

	private string captureFile_;

	private int captureScale_;

	private string toastText_;

	private bool addScrollMargin_;

	private int notesFrame_;

	public long notesEffect_;

	public const int KEYID_0 = 0;

	public const int KEYID_1 = 1;

	public const int KEYID_2 = 2;

	public const int KEYID_3 = 3;

	public const int KEYID_4 = 4;

	public const int KEYID_5 = 5;

	public const int KEYID_6 = 6;

	public const int KEYID_7 = 7;

	public const int KEYID_8 = 8;

	public const int KEYID_9 = 9;

	public const int KEYID_ASTERISK = 10;

	public const int KEYID_POUND = 11;

	public const int KEYID_LEFT = 16;

	public const int KEYID_UP = 17;

	public const int KEYID_RIGHT = 18;

	public const int KEYID_DOWN = 19;

	public const int KEYID_SELECT = 20;

	public const int KEYID_SOFT1 = 21;

	public const int KEYID_SOFT2 = 22;

	public const int KEYID_SOFT3 = 23;

	public const int KEYID_SOFT4 = 24;

	public const int KEYID_USER1 = 25;

	public const int KEYID_USER2 = 26;

	public const int KEYID_USER3 = 27;

	public const int KEYID_USER4 = 28;

	public const int KEYID_USER5 = 29;

	public const int KEYID_USER6 = 30;

	internal Vector<int[]> delayPaintBuffer_;

	private int loopFrame_;

	private static float[] GetImageRect_result;

	private int[] drawVerticalScroll_tmp;

	private bool sidePadOpen_;

	private int sideOpenFrame_;

	private int sideFrameOpenFrame_;

	private const int SIDE_PAD_OPEN_MAX = 5;

	private static int[] keyList_;

	private static bool[] keyUpList_;

	private static int[][] keyWorkArea_;

	private static int[][] keyTouchArea_;

	private static int[][] keyDefOff;

	private static int[][] keyPos;

	private GameView()
	{
	}

	public static void Load(JarInflater jar)
	{
	}

	public static GameView GetInstance()
	{
		return null;
	}

	public int GetSideSoftWidth()
	{
		return 0;
	}

	public override bool IsGameSurface()
	{
		return false;
	}

	public override void BeginTouchRegist(Graphics g)
	{
	}

	public override void EndTouchRegist(Graphics g)
	{
	}

	public override void DoEnd()
	{
	}

	public static TouchComponent AddTouch(int id)
	{
		return null;
	}

	public static TouchComponent AddTouch(int id, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(int id, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(int id, int value, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, int w, int h)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, int w, int h, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, Image img, int x, int y, int u, int v, int w, int h)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, Image img, int x, int y, int u, int v, int w, int h, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, Image img, int x, int y, int u, int v, int w, int h, int value, TouchOption opt)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, Seb seb, int frame)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, Seb seb, int frame, int value)
	{
		return null;
	}

	public static TouchComponent AddTouch(Graphics g, int id, int x, int y, Seb seb, int frame, int value, TouchOption opt)
	{
		return null;
	}

	internal TouchComponent _addTouch(Graphics g, int id, int x, int y, int w, int h, int value, TouchOption opt)
	{
		return null;
	}

	public static bool CheckMarker(long key)
	{
		return false;
	}

	public static bool CheckMarker(int id, int value)
	{
		return false;
	}

	public static void ClearMarker()
	{
	}

	public override void OnKeyDown(int key)
	{
	}

	internal void Set(int value, TouchComponent c)
	{
	}

	internal void Set(TouchValueAccessor va, int value, TouchComponent c)
	{
	}

	internal void Set(int type, int value, TouchComponent c)
	{
	}

	internal void Set(TouchValueAccessor va, int type, int value, TouchComponent c)
	{
	}

	internal int Get(int type)
	{
		return 0;
	}

	internal int Get(TouchValueAccessor va, int type)
	{
		return 0;
	}

	internal bool CheckHitRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return false;
	}

	internal int Join(int type, int v)
	{
		return 0;
	}

	internal TouchValueAccessor GetTouchValueAccessor()
	{
		return null;
	}

	protected override void OnTouchEvent(TouchEvent e)
	{
	}

	protected void OnTouchDrugSel(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchTitleMenu(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchDlgPage(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchDlgCmd(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchDlgSel(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyClick(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyPress(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchArrowPress(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyDown(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchKeyUp(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchMainMenu(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchSubMenu(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchList(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchScrollList(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchVScrollBar(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchVScrollButton(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchUnMarker(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchTrackBar(int type, int v, TouchEvent e)
	{
	}

	internal void OnTouchOver(int type, int v, TouchEvent e)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private void DrawImage(Graphics g, float x, float y, int imgId)
	{
	}

	private void DrawScaledImage(Graphics g, float x, float y, float w, float h, int imgId)
	{
	}

	private static float[] GetImageRect(int imgId)
	{
		return null;
	}

	public int[] DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange, bool touch, int type)
	{
		return null;
	}

	public TouchEffect AddEffect(int id, int x, int y, int imgId, TouchComponent c)
	{
		return null;
	}

	public override void RotateClear()
	{
	}

	public override void OnReceiveTouchEvent(MotionEvent evt)
	{
	}

	private int GetKey(TouchComponent c, int defaultKey)
	{
		return 0;
	}

	private void AddDelayPaintBuffer(Graphics g, int[] paint)
	{
	}

	protected void OnTouchSidePadOpen(int type, int v, TouchEvent e)
	{
	}

	protected void OnTouchSideKeyPadPress(int type, int v, TouchEvent e)
	{
	}

	public bool IsSidePadOpen()
	{
		return false;
	}

	public int GetSidePadX()
	{
		return 0;
	}

	public void DrawSidePadOpenButton(Graphics g, int x, int y)
	{
	}

	private void DrawSidePad(Graphics g)
	{
	}
}
