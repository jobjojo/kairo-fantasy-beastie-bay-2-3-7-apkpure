using data;
using form;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Human
{
	public const int humanMoveOffset_ = 8;

	public Vector moveLineCheck_;

	private static AppData apdat_;

	private static Canvas canvas_;

	public const int TYPE_RESIDENT = 0;

	public const int TYPE_GUEST = 1;

	public const int TYPE_ENEMY = 2;

	public const int TYPE_END = 3;

	private int loopFrame_;

	public int id_;

	public int characterIndex_;

	public int type_;

	public float x_;

	public float y_;

	public float vx_;

	public float vy_;

	public int dir_;

	public int frame_;

	public int flag_;

	public int drawX_;

	public int drawY_;

	public int drawH_;

	private int overwriteSeb_;

	public sbyte hide_;

	private int hideCount_;

	public Map map_;

	public int moveState_;

	public int processStep_;

	public bool rise_;

	public int riseHeight_;

	public const sbyte VEHICLE_TYPE_NONE = 0;

	public const sbyte VEHICLE_TYPE_RAFT = 1;

	public const sbyte VEHICLE_TYPE_BALLOON = 2;

	public const sbyte VEHICLE_TYPE_KAIROMAN = 3;

	public sbyte vehicleType_;

	private Vector kairomanTrack_;

	public short homeX_;

	public short homeY_;

	public int moveHP_;

	public const sbyte WORK_MODE_NORMAL = 0;

	public const sbyte WORK_MODE_BUILD = 1;

	public byte[][] workArea_;

	public sbyte workMode_;

	public int workerSeb_;

	public int workerFrame_;

	public int workChipModelID_;

	private int[][] workGetEffect_;

	public short workX_;

	public short workY_;

	private short shopHarvest_;

	public sbyte firstGetHouse_;

	public const sbyte MAP_MOVE_MODE_NONE = 0;

	public const sbyte MAP_MOVE_MODE_SEA = 1;

	public const sbyte MAP_MOVE_MODE_SKY = 2;

	public sbyte mapMoveMode_;

	public Enemy enemyModel_;

	public short guestMoveCount_;

	public Vector guestActHistory_;

	public int guestVehicleModelID_;

	public short visitModelID_;

	public short visitChipAx_;

	public short visitChipAy_;

	public short visitQueueIndex_;

	public sbyte visitQueueDir_;

	public const int STATE_NORMAL = 0;

	public const int STATE_HOME = 1;

	public const int STATE_MOVE = 2;

	public const int STATE_WORK = 3;

	public const int STATE_HOME_LESS = 4;

	public const int STATE_BUILD = 5;

	public const int STATE_GO_ISLAND = 6;

	public const int STATE_GO_AREA = 7;

	public const int STATE_SEARCH_ISLAND = 8;

	public const int STATE_REMOVED = 9;

	public const int ENEMY_STATE_HOME = 0;

	public const int ENEMY_STATE_WORK = 1;

	public const int ENEMY_STATE_GO_AREA = 2;

	public const int ENEMY_STATE_HOME_LESS = 3;

	public const int ENEMY_STATE_GO_ISLAND = 4;

	public const int ENEMY_STATE_IN_PORT = 5;

	public const int GUEST_STATE_GO_VISIT = 0;

	public const int GUEST_STATE_VISIT = 1;

	public const int GUEST_STATE_GO_HOTEL = 2;

	public const int GUEST_STATE_HOTEL = 3;

	public const int GUEST_STATE_RETURN_ISLAND = 4;

	public const int GUEST_STATE_DEAD = 5;

	public int state_;

	public int fukidashiTime_;

	public int fukidashiTimeMax_;

	public int fukidashiNo_;

	public const int FUKIDASHI_HEIGHT = 2;

	public const int DIR_UP = 0;

	public const int DIR_RIGHT = 1;

	public const int DIR_DOWN = 2;

	public const int DIR_LEFT = 3;

	public const int SCR_MOVE = 0;

	public const int SCR_MOVE_STEP = 1;

	public const int SCR_MOVE_ROUTE = 2;

	public const int SCR_MOVE_ACL = 3;

	public const int SCR_ROTATE = 4;

	public const int SCR_STATE = 5;

	public const int SCR_REMOVE = 6;

	public const int SCR_WAIT = 7;

	public const int SCR_ANIMATION = 8;

	public const int SCR_FUKIDASHI = 9;

	public const int SCR_WORK = 22;

	public const int SCR_SEARCH_HOUSE_OR_REST = 23;

	public const int SCR_HARVEST = 24;

	public const int SCR_BUILD = 25;

	public const int SCR_PLACE_ANIME = 26;

	public const int SCR_RESET_WORKER_SEB = 27;

	public const int SCR_HIDE = 28;

	public const int SCR_KYORO_KYORO = 29;

	public const int SCR_CHANGE_MOVE_STATE = 31;

	public const int SCR_SAILING_MOVE = 32;

	public const int SCR_SET_PROCESS_STEP = 33;

	public const int SCR_START_SEARCH = 34;

	public const int SCR_FIND_HARVEST_ICON = 35;

	public const int SCR_NO_HOUSE_REST = 36;

	public const int SCR_REST_HOUSE = 37;

	public const int SCR_ENEMY_REST_HEAL = 38;

	public const int SCR_GO_PORT = 39;

	public const int SCR_MEET_PORT = 40;

	public const int SCR_ISLAND_OUT = 41;

	public const int SCR_SAILING = 42;

	public const int SCR_ISLAND_IN = 43;

	public const int SCR_SET_MAP_MOVE_MODE = 44;

	public const int SCR_GO_AREA = 45;

	public const int SCR_WORK_CHIP_FRAME_RESET = 46;

	public const int SCR_REPAIR_SURVIVAL = 47;

	public const int SCR_FIRST_GET_HOUSE = 48;

	public const int SCR_DOJO = 49;

	public const int SCR_CARRY_HARVEST = 50;

	public const int SCR_BALLOON_FLOAT_TO_MOVE = 51;

	public const int SCR_MAP_MOVE_BALLOON = 52;

	public const int SCR_BALLOON_ARRIVE_DOWN = 53;

	public const int SCR_SET_VEHICLE = 54;

	public const int SCR_KAIROMAN_FLOAT_TO_MOVE = 55;

	public const int SCR_VISIT_QUEUE = 200;

	public const int SCR_VISIT_QUEUE_WAIT = 201;

	public const int SCR_VISIT_ACTION = 202;

	public const int SCR_VISIT_HOTEL = 203;

	public const int SCR_ADD_MONEY = 300;

	public const int SCR_ADD_HARVEST_MONEY = 301;

	public const int SCR_HARVEST_ALL_END_CHECK = 500;

	public Vector script_;

	private int insertScriptIndex_;

	private int positionIndex_;

	private int positionListNum_;

	private float[][] positionList_;

	public const float BASE_SPEED = 2.23f;

	public const float DEFAULT_SPEED = 2.23f;

	public static readonly float ONESTEP_MOVE_FRAMES;

	public const int SIDE_STEP = 4;

	private const int TOFF = 4;

	public static readonly int[] TJumpTable;

	private SubForm dialog_;

	private int[] drawInfoTmp_;

	public int[] paint_;

	private static readonly int[][] workDir;

	private int[] workerList_;

	private float odx_;

	private float ody_;

	private float ovx_;

	private float ovy_;

	private int[] moveStart_tmp;

	private int[] harvestAddTmp_;

	private int enemyModelIndexTmp_;

	private int mapIndexTmp_;

	private static int[] costList_;

	private static Vector[] lenList_;

	public Human()
	{
	}

	public Human(int type, int charaIndex)
	{
	}

	private void _init()
	{
	}

	private void _init(int type, int charaIndex)
	{
	}

	public void SetPosition(float x, float y, int dir)
	{
	}

	public void SetPosition(int[] pos, int dir)
	{
	}

	private void _setup()
	{
	}

	public void RecordPosition()
	{
	}

	public void Draw(Graphics g, int px, int py)
	{
	}

	private int[] GetDrawInfo()
	{
		return null;
	}

	public void DrawOpt(Graphics g, int ofX, int ofY)
	{
	}

	public void RegistZSort(int index, int ofX, int ofY)
	{
	}

	public bool Script(int thisIndex)
	{
		return false;
	}

	private bool CheckWorkChip()
	{
		return false;
	}

	private MapChip GetCircleShop()
	{
		return null;
	}

	public bool Update(int index)
	{
		return false;
	}

	public void Control(int index)
	{
	}

	public MapChip GetHouseChip()
	{
		return null;
	}

	public void MoveHPMax()
	{
	}

	public bool CheckMoveHPMax()
	{
		return false;
	}

	public int GetMoveHPMax()
	{
		return 0;
	}

	public int GetWorkPow()
	{
		return 0;
	}

	public int GetHealPow()
	{
		return 0;
	}

	private void ControlChar()
	{
	}

	private bool CheckBuildChip()
	{
		return false;
	}

	public void ClearWork()
	{
	}

	public void GoHome()
	{
	}

	public void GoHome(bool flag)
	{
	}

	public bool CheckSailing()
	{
		return false;
	}

	public bool CheckFloat()
	{
		return false;
	}

	private void GoArea()
	{
	}

	public int SetWorkPos()
	{
		return 0;
	}

	public int SetWorkPos(byte[][] area)
	{
		return 0;
	}

	public bool Visible()
	{
		return false;
	}

	public void ChangeState(int state)
	{
	}

	public void ClearScript()
	{
	}

	public void AddCommandMove(int x, int y)
	{
	}

	public void AddCommandMove(int x, int y, int rapid)
	{
	}

	public void AddCommandMove(int[] pos, int rapid)
	{
	}

	public void AddCommandMove(int[] pos)
	{
	}

	public void AddCommandMoveStep(int x, int y, int rapid, bool side)
	{
	}

	public void AddCommandMoveStep(int x, int y, int rapid)
	{
	}

	public void AddCommandMoveStep(int[] pos, bool side)
	{
	}

	public void AddCommandMoveStep(int[] pos)
	{
	}

	public void AddCommandMoveRoute(int x, int y, int rapid, int offset)
	{
	}

	public void AddCommandMoveRoute(int[] pos, int rapid, int offset)
	{
	}

	public void AddCommandMoveRoute(int[] pos)
	{
	}

	public void AddCommandMoveRoute(int x, int y)
	{
	}

	private void InsertCommandMoveRoute(int x, int y)
	{
	}

	public void AddCommandState(int state)
	{
	}

	public void AddCommandState(int state, bool init)
	{
	}

	public void AddCommandRemove()
	{
	}

	public void AddCommandWait(int wait, bool stopAnimation)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	private void InsertCommandwait(int wait)
	{
	}

	public void AddCommandRotate(int dir)
	{
	}

	public void AddCommandAnimation(int seb, int frame, int count)
	{
	}

	public void AddCommandFukidashi(int fukidashiNo, int time)
	{
	}

	private void AddCommandFindHarvestIcon(int reserve)
	{
	}

	private void AddCommandEnemyRestHeal()
	{
	}

	public void AddCommandWork(int time)
	{
	}

	public void AddCommandHarvest(int type, int num, int itemIndex, int height)
	{
	}

	public void AddCommandSearchHouseOrRest()
	{
	}

	public void AddCommandBuild(int time)
	{
	}

	public void AddCommandPlaceAnime(int place)
	{
	}

	public void AddCommandResetWorkerseb()
	{
	}

	public void AddCommandHide(sbyte flag)
	{
	}

	public void AddCommandKyoroKyoro(int frame)
	{
	}

	public void AddCommandChangeMoveState(int state)
	{
	}

	public void AddCommandSetProcessStep(int step)
	{
	}

	public void AddCommandStartSearch(int areaID)
	{
	}

	public void AddCommandNoHouseRest()
	{
	}

	public void AddCommandRestHouse()
	{
	}

	private void AddCommandGoPort()
	{
	}

	private void AddCommandMeetPort()
	{
	}

	private void AddCommandIslandOut()
	{
	}

	private void AddCommandSailing()
	{
	}

	private void AddCommandIslandIn()
	{
	}

	private void AddCommandSetMapMoveMode(int mode)
	{
	}

	private void AddCommandGoArea()
	{
	}

	private void AddCommandWorkChipFrameReset()
	{
	}

	public void AddCommandVisitQueue(int ax, int ay)
	{
	}

	private void AddCommandVisitQueueWait()
	{
	}

	private void AddCommandVisitAction()
	{
	}

	private void AddCommandVisitHotel()
	{
	}

	private void InsertCommandAddMoney(int money)
	{
	}

	private void InsertCommandHarvestMoney(int harvestModelID)
	{
	}

	private void AddCommandRepairSurvival(int index)
	{
	}

	private void AddCommandDojo()
	{
	}

	private void AddCommandFirstGetHouse()
	{
	}

	private void AddCommandCarryHarvest(int harvest, int orgX, int orgY)
	{
	}

	private void AddCommandBalloonFloatToMove(int x, int y)
	{
	}

	private void AddCommandMapMoveBalloon(int x, int y)
	{
	}

	private void AddCommandBalloonArriveDown(int x, int y)
	{
	}

	private void AddCommandHarvestAllEnd()
	{
	}

	private void AddCommandSetVehicle(int type)
	{
	}

	private void AddComamndKairoManFloatToMove(int celX, int celY)
	{
	}

	public void AddCommand(int[] script)
	{
	}

	public bool Move(float x, float y, float rapid)
	{
		return false;
	}

	public static int GetDirect(int x1, int y1, int x2, int y2)
	{
		return 0;
	}

	public void AddMoveCommand(int x1, int y1, int x2, int y2, int rapid, bool side)
	{
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public int SearchScript(int id)
	{
		return 0;
	}

	public int[] MoveStart(int x, int y, int rapid, int offset)
	{
		return null;
	}

	public static Vector MoveStart(Map map, bool isHuman, int moveType, int startX, int startY, int goalX, int goalY, int dir, int rapid, int offset)
	{
		return null;
	}

	private int[] MoveStartWorld(int x, int y, int rapid, int offset)
	{
		return null;
	}

	public static Vector MoveStartWorld(int startX, int startY, int goalX, int goalY, int rapid, int offset, int moveType)
	{
		return null;
	}

	private int ConvMoveType()
	{
		return 0;
	}

	public Character GetCharacter()
	{
		return null;
	}

	public static void Smooth(Vector lines, int x, int y)
	{
	}

	public float GetMoveSpeed()
	{
		return 0f;
	}

	public void SetFukidashi(int id, int time)
	{
	}

	public void SetFukidashi(int id, int time, bool draw)
	{
	}

	public void ClearFukidashi()
	{
	}

	public bool Check(int bit)
	{
		return false;
	}

	public void Dispose()
	{
	}

	private int GetHarvetstSeb(int place)
	{
		return 0;
	}

	private int[] GetHarvestAdd(int place)
	{
		return null;
	}

	private bool CheckOnWater()
	{
		return false;
	}

	private bool CheckOnSea()
	{
		return false;
	}

	public MapChip GetUnderChip()
	{
		return null;
	}

	public void SetMap(Map map)
	{
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream stream)
	{
	}

	public void DeserializeFinal()
	{
	}

	public void SetVistQueue(int ax, int ay)
	{
	}

	public void ClearVisitQueue()
	{
	}

	private bool ArriveVisitQueue()
	{
		return false;
	}

	private void ControlGuest()
	{
	}

	private MapChip GetVisitChip(Vector visitList, bool longCut)
	{
		return null;
	}

	private bool CheckSeaRoute(float fromXi, float fromYi, float toXi, float toYi)
	{
		return false;
	}

	private void ReturnVisitQueue()
	{
	}

	private bool VisitAction(int[] scr)
	{
		return false;
	}
}
