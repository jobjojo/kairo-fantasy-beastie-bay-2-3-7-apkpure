using data;
using form;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class SearchCourse
{
	private static AppData apdat_;

	private Course course_;

	private sbyte active_;

	public Vector event_;

	public float playerPosX_;

	public float playerPosY_;

	public int playerSeb_;

	public int playerFrame_;

	public int playerOverwriteSeb_;

	public const int PLAYER_VIEW_AREA = 72;

	public sbyte clearFlag_;

	public int playerHungry_;

	private int processStep_;

	private int openFrame_;

	public int openHeight_;

	public ResourceManager res_;

	private Vector script_;

	private int insertScriptIndex_;

	private Vector effect_;

	public int[] casketInfo_;

	private sbyte forceEnd_;

	private const int DASH_ANGLE = 0;

	private const int DASH_X = 1;

	private const int DASH_Y = 2;

	private const int DASH_INDEX = 3;

	private const int DASH_TIME_ZONE = 4;

	private const int DASH_FRAME = 5;

	private const int DASH_BATTLE_IN = 6;

	private int dashEnemyWait_;

	private Vector dashEnemy_;

	private Vector dummyEvObj_;

	public Vector achievePoint_;

	public sbyte courseClear_;

	private SubForm dialog_;

	public sbyte perfect_;

	private float drawSailingCam_;

	private int[] waveTable_;

	private Vector backObjPos_;

	private const int SCR_EMOTION = 0;

	private const int SCR_WAIT = 1;

	private const int SCR_SEARCH_BATTLE = 2;

	private const int SCR_ANIME = 3;

	private const int SCR_CHECK_TERM = 4;

	private const int SCR_SEARCH_END = 5;

	private const int SCR_EVENT_END = 6;

	private const int SCR_DESTRUCT_OBJ = 7;

	private const int SCR_GET_POINT = 8;

	private const int SCR_SHOVEL = 9;

	private const int SCR_OPEN_CASKET = 10;

	private const int SCR_CALL_EVENT = 12;

	private const int SCR_TALK_CHAR = 13;

	private const int SCR_TALK_ENEMY = 14;

	private const int SCR_FLYING_ObJ = 15;

	private const int SCR_DASH_BATTLE = 16;

	private const int SCR_DINNER = 17;

	private const int SCR_SUSPEND = 18;

	private const int SCR_BATTLE = 19;

	private const int SCR_CHAR_FREE = 21;

	private const int SCR_SLEEP = 22;

	private const int SCR_USE_ITEM = 23;

	private const int SCR_NORMAL_BATTLE = 24;

	private const int SCR_EVENT_ALL_CLEAR = 25;

	private const int SCR_IGNORE = 26;

	private const int SCR_DETOUR = 27;

	private const int SCR_GROW = 28;

	private const int SCR_TALK = 29;

	private const int SCR_ADD_RESERVE_CASKET = 30;

	private const int SCR_ADD_EXENUM = 31;

	private const int SCR_RESCUE_EVENT = 32;

	private const int SCR_CHECK_GROW = 33;

	private const int EFF_TYPE_EMOTION = 0;

	private const int EFF_TYPE_SMOKE = 1;

	private const int EFF_TYPE_CHANGE_SMOKE = 2;

	private const int EFF_TYPE_APPER_SMOKE_ENEMY = 3;

	private const int EFF_TYPE_POP_EVENT_OBJ = 4;

	private const int EFF_TYPE_EFFECT = 5;

	private const int EFF_TYPE_GET_POINT = 6;

	private const int EFF_TYPE_FIND_CASKET = 7;

	private const int EFF_TYPE_OPEN_CASKET = 8;

	private const int EFF_TYPE_EMOTION_2 = 9;

	private const int EFF_TYPE_APPER_ENEMY = 10;

	private const int EFF_TYPE_CLEAR_FLAG = 11;

	private const int EFF_TYPE_GET_CASKET = 12;

	private const int EFF_TYPE_LV_UP = 13;

	public int[] jumpTable_;

	private const int TOFF = 4;

	private static readonly int[] TJumpTable;

	public SearchCourse()
	{
	}

	public SearchCourse(Course course)
	{
	}

	public Course GetCourse()
	{
		return null;
	}

	public void StartSearch()
	{
	}

	public void ReStart()
	{
	}

	public void Suspend(bool force)
	{
	}

	public bool ProSearch()
	{
		return false;
	}

	private bool UpdataDashEnemy()
	{
		return false;
	}

	private int GetDashEnemyNextTime()
	{
		return 0;
	}

	private void DrawDashEnemy(Graphics g, int ofx, int ofy)
	{
	}

	public int GetPlayerSeb()
	{
		return 0;
	}

	public void DrawSearch(Graphics g, int ofx, int ofy, int areaW, int areaH, bool isBattle = false)
	{
	}

	public int GetSearchRatio()
	{
		return 0;
	}

	private void UpdataEventObj()
	{
	}

	private void DrawEventObj(Graphics g, int ofx, int ofy)
	{
	}

	private void Control()
	{
	}

	private bool CheckHungry()
	{
		return false;
	}

	private bool Script()
	{
		return false;
	}

	public void AddCommandEmotion(int type)
	{
	}

	private void InsertCommandEmotion(int type)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	private void InsertCommandWait(int wait)
	{
	}

	public void AddCommandSearchBattle()
	{
	}

	private void InsertCommandAnime(int seb)
	{
	}

	public void AddCommandCheckTerm()
	{
	}

	public void AddCommandEventEnd()
	{
	}

	public void AddCommandSearchEnd()
	{
	}

	public void AddCommandDestructObj(int seb)
	{
	}

	public void AddCommandGetPoint()
	{
	}

	public void AddCommandShovel()
	{
	}

	public void AddCommandOpenCasket()
	{
	}

	public void AddCommandOpenExCasket()
	{
	}

	public void AddCommandCallEvent(int index)
	{
	}

	public void AddCommandTalkChar(int talk, int charID)
	{
	}

	public void AddCommandEnemy(int talk, int enemyID)
	{
	}

	public void AddCommandFlyingObj(int objID)
	{
	}

	public void InsertCommandDashBattle(int dashEnemyIndex, int groupIndex, int timeZone)
	{
	}

	public void AddCommandDinner()
	{
	}

	private void InsertCommandDinner()
	{
	}

	public void AddCommandSuspend()
	{
	}

	private void InsertCommandSuspend()
	{
	}

	public void InsertCommandBattle(int groupID, int timeZone)
	{
	}

	public void AddCommandBattle(int groupID, int timeZone)
	{
	}

	public void AddCommandCharFree()
	{
	}

	public void AddCommandSleep()
	{
	}

	public void AddCommandUseItem(int type, int deadCount)
	{
	}

	public void AddCommandNormalBattle()
	{
	}

	public void AddCommandEventAllClear()
	{
	}

	public void AddCommandIgnore()
	{
	}

	public void AddCommandDetour()
	{
	}

	public void AddCommandGrow()
	{
	}

	public void AddCommandTalk(int index)
	{
	}

	public void AddCommandAddReserveCasket(int[] info)
	{
	}

	public void AddCommandAddExeNum()
	{
	}

	public void AddCommandResucueEvent(int eventID, int index)
	{
	}

	public void AddCommandCheckGrow()
	{
	}

	private void AddCommand(int[] script)
	{
	}

	public void ClearScript()
	{
	}

	public void AddEffectEmotion(int type)
	{
	}

	public void AddEffectEmotion2(int type, int x, int y, int time)
	{
	}

	public void AddEffectSmoke(int x, int y)
	{
	}

	public void AddEffectChangeSmoke(int x, int y)
	{
	}

	public void AddEffectApperSmokeEnemy(int enemyIndex, int x, int y)
	{
	}

	public void AddEffectPopEventObj(int index, int objID)
	{
	}

	public void AddEffect(int seb, int x, int y)
	{
	}

	public void AddEffectGetPoint(int type, int num, int x, int y)
	{
	}

	public void AddEffectFindCasket(int x, int y, sbyte inEnemy)
	{
	}

	public void AddEffectOpenCasket(int x, int y, int type, int index)
	{
	}

	public void AddEffectOpenCasket(int x, int y, int[] info)
	{
	}

	public void AddEffectApperEnemy(int index, int x, int y)
	{
	}

	public void AddEffectClearFlag(int x, int y)
	{
	}

	public void AddEffectgetCasket(int x, int y, int type)
	{
	}

	private void AddEffectLvUp(int x, int y)
	{
	}

	private void UpdataEffect()
	{
	}

	private void DrawEffect(Graphics g, int ofx, int ofy)
	{
	}

	public static void DrawPoint(Graphics g, int x, int y, int type, int num, int curFrame)
	{
	}

	private int CheckEffectNum(int type)
	{
		return 0;
	}

	private int[] GetFirstEffect(int type)
	{
		return null;
	}

	public void ClearEffect()
	{
	}

	public void DeleteEffect(int type)
	{
	}

	public void AddAchievePoint(int type)
	{
	}

	public void Save(OutputStream os)
	{
	}

	public static SearchCourse Load(InputStream stream)
	{
		return null;
	}

	public void ForceEnd()
	{
	}

	public bool IsForceEnd()
	{
		return false;
	}

	private int GetHungryMax()
	{
		return 0;
	}

	private int GetEatNum()
	{
		return 0;
	}

	public bool IsActive()
	{
		return false;
	}

	public void Dispose()
	{
	}
}
