using java.util;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class TitleForm : MyFormBase
{
	private const int RESTITLE_SEB_ICON = 0;

	private const int RESTITLE_SEB_LAYOUT = 1;

	private const int RESTITLE_SEB_LOGO = 2;

	private const int RESTITLE_SEB_SELECT = 3;

	private const int RESTITLE_SEB_SKY = 4;

	private const int RESTITLE_SEB_AD_OFF = 5;

	private const int STATE_MENU = 0;

	private const int STATE_SAVESLOT = 1;

	private int state_;

	private static readonly int[][] softLabels_;

	private const int MENU_START = 0;

	private const int MENU_HIGH_SCORE = 1;

	private const int MENU_END = 2;

	private int selMenu_;

	private static string[] menuList_;

	private int POUND_PRESS_CNT;

	private bool STAR;

	private int selectSave_;

	private int currentSave_;

	private const int OBJP_TYPE = 0;

	private const int OBJP_X = 1;

	private const int OBJP_Y = 2;

	private const int OBJP_SEB = 3;

	private const int OBJP_FRAME = 4;

	private const int OBJP_END_X = 5;

	private const int OBJP_END_Y = 6;

	private const int OBJP_WAIT = 7;

	private const int OBJP_STEP = 8;

	private const int OBJP_START_X = 9;

	private const int OBJP_START_Y = 10;

	private const int OBJP_INDEX = 11;

	private const int OBJP_END = 12;

	private const int OBJTYPE_CHAR = 0;

	private const int OBJTYPE_ENEMY = 1;

	private Vector objects_;

	public const int FADE_NONE = -1;

	public const int FADE_IN = 0;

	public const int FADE_OUT = 1;

	private int fadeFrame_;

	private int fadeType_;

	private const int FADE_MAX_FRAME = 10;

	private SubForm newGameDialog_;

	private bool intro_;

	private int processStep_;

	private int moveFrame_;

	private int[][] sprite_;

	private SubForm takeDataDialog_;

	internal bool alphaOff_;

	private const int RESTITLE_IMG_SKY01 = 8;

	private const int RESTITLE_IMG_YOHAKU = 9;

	private const int CLOUD_ADD_WIDTH_SIZE = 390;

	private int[][] sprite2_;

	private int orgX_;

	private int selectSaveType_;

	private bool adOffMarket_;

	private int[] logoTable_;

	private int logoFrame_;

	private static long testTime_;

	internal int frame_;

	internal int x_;

	internal int y_;

	internal long[] time_;

	public override string ToString()
	{
		return null;
	}

	public TitleForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public void PlayBGM()
	{
	}

	public override bool Update()
	{
		return false;
	}

	private void ContinueGame()
	{
	}

	private void NewGame(bool take)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private void DrawSky(Graphics g, int x, int y)
	{
	}

	private void DrawLayOut(Graphics g, int x, int y, int ratio, int[][] spriteLayout)
	{
	}

	private void ProCloud()
	{
	}

	private void ProCloud2()
	{
	}

	private void FillArcCenter(Graphics g, int x, int y, int size)
	{
	}

	private void DrawSun(Graphics g, int x, int y, int ratio)
	{
	}

	private void AddObject(int type, int x, int y, int endX, int endY, int seb, int wait, int index)
	{
	}

	private void ProObject(bool skip)
	{
	}

	private void DrawObject(Graphics g, int ofy)
	{
	}

	private void DrawSaveSlot(Graphics g)
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
