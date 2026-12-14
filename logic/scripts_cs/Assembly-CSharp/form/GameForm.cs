using data;
using game;
using java.util;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace form;

public class GameForm : MyFormBase
{
	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_DESTRUCT = 2;

	public const int STATE_MAP_SELECT = 3;

	public const int STATE_MAP = 4;

	public const int STATE_BUILD_ROAD = 5;

	public const int STATE_REPLACE = 6;

	public int state_;

	private static readonly int[][] softLabels_;

	private const int MAIN_VIEW_X = 0;

	private const int MAIN_VIEW_Y = 25;

	private const int MAIN_VIEW_W = 240;

	private const int MAIN_VIEW_H = 215;

	private const int MAP_VIEW_X = 0;

	private const int MAP_VIEW_Y = 25;

	private const int MAP_VIEW_W = 240;

	private const int MAP_VIEW_H = 215;

	public const int BOTTOM_INFO_BAR = 0;

	public static int VIEW_X;

	public static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	private int buildNo_;

	private int constructBlinkWait_;

	public int buildEffectX_;

	public int buildEffectY_;

	public int buildEffectWait_;

	private int buildRoadStartX_;

	private int buildRoadStartY_;

	public bool isShowMainMenu_;

	private bool requestUpdateOffscreen_;

	public int camX_;

	public int camY_;

	private int qCamX_;

	private int qCamY_;

	private const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	private int cursorHideWait_;

	public int mapCursorX_;

	public int mapCursorY_;

	private int offYear_;

	private int offMonth_;

	private int offHour_;

	private int offMin_;

	private long offMoney_;

	private bool drawBottomChipInfoFlag_;

	private bool drawHumanInfoFlag_;

	public const int SCR_EVENT = 0;

	public const int SCR_WAIT = 1;

	public const int SCR_SCENE = 2;

	public const int SCR_FADE = 3;

	public const int SCR_CHANGE_FORM = 4;

	public const int SCR_SPECIAL = 5;

	public Vector script_;

	public bool sceneMode_;

	private int errFunc_;

	private int errLine_;

	public SubForm menu_;

	public int frame_;

	public int loopCounter_;

	public float cursorAccel_;

	public int[] i4_;

	public int[] backColor_;

	private bool init_;

	private const int DLGID_TESTLIMIT = 100;

	public const int DLGID_USE_COIN = 99;

	public const int DLGID_GOTO_COIN_SHOP = 98;

	public const int FADE_NONE = -1;

	public const int FADE_IN = 0;

	public const int FADE_OUT = 1;

	private int fadeFrame_;

	private int fadeType_;

	private const int FADE_MAX_FRAME = 5;

	public Human focus_;

	public bool trackingFocus_;

	private int focusWait_;

	public const int MODE_MAIN = 0;

	public const int MODE_MAP = 1;

	public int mode_;

	private int mapChangeSelect_;

	private int mapChangeSelectOld_;

	private Vector3D[] showTriangle_;

	private static int playBonusCheck_;

	private int bgmStep_;

	private int bgmOldTimeZone_;

	private int bgmFadeFrame_;

	private int bgmIndex_;

	private bool firstIntro_;

	public const int CAMERA_MODE_NORMAL = 0;

	public const int CAMERA_MODE_PURSUIT = 1;

	public int cameraMode_;

	private int[] mapSelectList_;

	private const int SHOW_NAME_TIME = 60;

	private int showIslandNameTime_;

	private int oldGameWidth_;

	private int oldGameHeight_;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	public Offscreen imgGameScreen_;

	public Offscreen imgGameScreenTop_;

	private int oldDrawAreaW_;

	private int oldDrawAreaH_;

	public bool buildTrackX_;

	public bool buildTrachY_;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	public bool touchCursorRevision_;

	public bool autoSave_;

	private int buildTouchFrame_;

	internal bool marketCheck_;

	internal bool irregularSearchCheck_;

	internal long lastKeyTime_;

	internal long diffKeyTime_;

	public bool refreshTopBar_;

	private int[] updateOffscreenTopBar_tmp;

	private int[][] updateOffscreen_tmp;

	internal int cloudX_;

	internal int cloudY_;

	public bool drawExMapFlag_;

	public int shakeX_;

	public int shakeY_;

	private float drawSailingCam_;

	public static int[] waveTable_;

	public static int[] cloudPosRatio_;

	public ResourceManager resSailingBack_;

	private bool firstInit_;

	private static Player.POINT[] pointList_;

	public int proSec_;

	public int proMin_;

	public int proHour_;

	private Vector3D hitPoint_;

	private Vector3D[] checkTriangle_;

	private int[] getCurCellLocation_tmp;

	private int replaceX_;

	private int replaceY_;

	private int replaceModel_;

	private int destructID_;

	private static readonly int[][] TIME_TABLE;

	private int skyPosX_;

	private static readonly int[][] BACK_COLORS;

	private static int[] tmpColor_;

	private bool bgmIntro_;

	private int fadeVolume_;

	private int drawBottomChipInfoCloseFrame_;

	private int drawBottomChipInfoOpenFrame_;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal FastVector touchCameraPoint_;

	internal bool touchDragCamera_;

	internal bool touchBuildDrag_;

	private int[] drugPos_;

	private int[] drugEndPos_;

	private int[] getScaleRange_tmp;

	private Vector3D[] triangle_;

	public override string ToString()
	{
		return null;
	}

	public GameForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void MakeOffscreen()
	{
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public bool DrawOffscreen(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool DrawOffscreenMap(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool DynamicRenderTop(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private void GetLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private void GetLayoutTop(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public void ResetOffscreen()
	{
	}

	public void InitOffscreen()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void SetCursor(int x, int y)
	{
	}

	public void SetCursor(int x, int y, bool limit)
	{
	}

	private bool _update(int frameCount)
	{
		return false;
	}

	public bool Key()
	{
		return false;
	}

	public void SetPlayerCursor(bool sailing)
	{
	}

	public void UpdateOffscreenTopBar(Graphics g)
	{
	}

	private void DrawUpInfoBar(Graphics g)
	{
	}

	public int[][] UpdateOffscreen(Graphics g)
	{
		return null;
	}

	public void Bg(Graphics g)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	private bool ProSailing()
	{
		return false;
	}

	public void DrawSailing(Graphics g, int ofx, int ofy, bool isBattle = false)
	{
	}

	private void DrawMapSelect(Graphics g, int x, int y)
	{
	}

	private void DrawMainArea(Graphics g)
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

	public void ChangeState(int state)
	{
	}

	private int CheckList(int[] ary, int key)
	{
		return 0;
	}

	private void ViewChange()
	{
	}

	public void SetStateSoftLabel()
	{
	}

	public void SetStateSoftLabel(int state)
	{
	}

	public new void SetSoftLabel(string left, string right, string soft3 = null, string soft4 = null)
	{
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	public bool MoveCursor()
	{
		return false;
	}

	private int[] AddBuildCursor(int x, int y, int addX, int addY)
	{
		return null;
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public void ClearScript()
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandScene(int on)
	{
	}

	public void AddCommandFade(int fadeType)
	{
	}

	public void AddCommandChangeForm(int formId)
	{
	}

	public void AddCommandSpecial(int[] arg)
	{
	}

	private MapChip GetCursorChip()
	{
		return null;
	}

	private WorldChip GetCursorWorldChip()
	{
		return null;
	}

	private int[] GetCurCellLocation()
	{
		return null;
	}

	private void DrawChipInfo(Graphics g, MapChip chip, int ofX, int ofY, bool areaInfo, int barOffset)
	{
	}

	public void DrawDownBar(Graphics g, int x, int y, int w)
	{
	}

	public bool BuildMode(int no)
	{
		return false;
	}

	public bool DestructMode(int destructNo)
	{
		return false;
	}

	public void ReplaceMode(int des)
	{
	}

	public void DrawSky(Graphics g, int scale)
	{
	}

	private void DrawScaleSky(Graphics g, int scale, int x, int y, int width, int frame)
	{
	}

	public int[] GetBackColor()
	{
		return null;
	}

	public int[] GetBackColor(int minu)
	{
		return null;
	}

	public void SetFadeType(int type)
	{
	}

	public void PlayBGM()
	{
	}

	public Vector GetBuildRoadList()
	{
		return null;
	}

	public int GetBuildRoadPrice()
	{
		return 0;
	}

	public int DestructRoadPrice()
	{
		return 0;
	}

	private void DrawBottomChipInfo(Graphics g, int ofsX, int ofsY, MapChip curChip)
	{
	}

	public void DrawNoHouseInfo(Graphics g, ChipModel model, int x, int y)
	{
	}

	private void DrawTrophyEvent(Graphics g, int ofsX, int ofsY)
	{
	}

	private void DrawTrophyEventBox(Graphics g, int x, int y)
	{
	}

	private void DrawHumanInfo(Graphics g, Human human)
	{
	}

	public int ANCRX(int value)
	{
		return 0;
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

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void SetCameraPosition(int x, int y)
	{
	}

	private int[] GetDrugPos()
	{
		return null;
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	public void SetScale(int scale)
	{
	}

	public int GetScale()
	{
		return 0;
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	internal Human GetHuman()
	{
		return null;
	}

	internal Human GetHuman(int x, int y)
	{
		return null;
	}

	internal Human GetHuman(int x, int y, int px, int py)
	{
		return null;
	}

	public int GetViewOffsetX()
	{
		return 0;
	}

	public int GetViewOffsetY()
	{
		return 0;
	}

	public MapChip GetBuildRoadLast()
	{
		return null;
	}

	public int[] GetBuildRoadLastLocation()
	{
		return null;
	}

	private bool CheckTouchCell(int xi, int yi, int tx, int ty)
	{
		return false;
	}

	private bool IsBuildState()
	{
		return false;
	}

	private Human GetTouchHuman()
	{
		return null;
	}

	private void DrawDrugArea(Graphics g, MapChip chip, int ofsX, int ofsY)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
