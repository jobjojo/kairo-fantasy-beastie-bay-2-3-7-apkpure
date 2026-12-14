using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Vehicle
{
	public Vector routeCheck_;

	private static AppData apdat_;

	public int modelID_;

	public int islandID_;

	public int humanNum_;

	public int state_;

	public float mainX_;

	public float mainY_;

	public float mainH_;

	public float mapX_;

	public float mapY_;

	public float mapH_;

	public float mainVx_;

	public float mainVy_;

	public float mapVx_;

	public float mapVy_;

	public int dir_;

	public int frame_;

	public sbyte hide_;

	public Vector script_;

	private int insertScriptIndex_;

	private int processStep_;

	public int homeX_;

	public int homeY_;

	private float accele_;

	public int queueIndex_;

	public int queueX_;

	public int queueY_;

	public int queueModelID_;

	public int rideChar_;

	private int positionIndex_;

	private int positionListNum_;

	private float[][] positionList_;

	public int drawX_;

	public int drawY_;

	public const int STATE_GO_TOUR_ISLAND = 0;

	public const int STATE_GO_PORT = 1;

	public const int STATE_RETURN_HOME_ISLAND = 2;

	private const int SKY_HEIGHT = 60;

	private Vector mapTrack_;

	private Vector mainTrack_;

	private int[] balloonWave_;

	public const int SCR_MAP_MOVE_ROUTE = 0;

	public const int SCR_MAP_MOVE = 1;

	public const int SCR_CHANGE_STATE = 2;

	public const int SCR_SET_MAIN_POS = 3;

	public const int SCR_FLOAT_BALLOON = 4;

	public const int SCR_DOWN_BALLOON = 5;

	public const int SCR_MAIN_MOVE_ROUTE = 6;

	public const int SCR_MAIN_MOVE = 7;

	public const int SCR_MAIN_MOVE_STEP = 8;

	public const int SCR_SHIP_IN_QUAY = 9;

	public const int SCR_WAIT = 10;

	public const int SCR_QUEUE = 11;

	public const int SCR_QUEUE_WAIT = 12;

	public const int SCR_CLEAR_QUEUE = 13;

	public const int SCR_CAR_STOP = 14;

	public const int SCR_STATION = 15;

	public const int SCR_BALLOON_STOP = 16;

	public const int SCR_LV_UP_CHECK = 17;

	public const int SCR_ARRIVE_HELI = 18;

	private float oldMainVx_;

	private float oldMainVy_;

	private int[] getVisitOrderPosition_tmp;

	public Vehicle()
	{
	}

	public Vehicle(int modelID, int islandID)
	{
	}

	public bool Init()
	{
		return false;
	}

	public bool IsMap()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	public void RecordPosition()
	{
	}

	public VehicleModel GetModel()
	{
		return null;
	}

	public int GetMapMoveType()
	{
		return 0;
	}

	public int GetMainMoveType()
	{
		return 0;
	}

	public float GetMapMoveSpeed()
	{
		return 0f;
	}

	public float GetMainMoveSpeed()
	{
		return 0f;
	}

	public void RegistMapZSort(int ofx, int ofy)
	{
	}

	public void DrawMap(Graphics g, int ofx, int ofy)
	{
	}

	public void DrawMain(Graphics g, int ofx, int ofy)
	{
	}

	public void RegistMainZSort(int ofx, int ofy)
	{
	}

	public void Updata(int index)
	{
	}

	private void SetAngle()
	{
	}

	public void Control()
	{
	}

	private int[] GetPortCircleSea(WorldChip port)
	{
		return null;
	}

	private void Script()
	{
	}

	private void AddCommandMapMoveRoute(int x, int y)
	{
	}

	private void AddCommandMapMove(int x, int y, int mode)
	{
	}

	private void AddCommandChangeState(int state)
	{
	}

	private void AddCommandsetMainPos(int x, int y, int h)
	{
	}

	private void AddCommandFloatBalloon()
	{
	}

	private void AddCommandDownBalloon()
	{
	}

	private void AddCommandMainMoveRoute(int x, int y)
	{
	}

	private void AddCommandMainMove(int x, int y, int type)
	{
	}

	private void AddCommandMainMoveStep(int x, int y, int type)
	{
	}

	private void AddCommandShipInQuay()
	{
	}

	private void AddCommandWait(int wait)
	{
	}

	private void AddCommandQueue(int ax, int ay, int dir)
	{
	}

	private void AddCommandQueueWait(int dir)
	{
	}

	private void AddCommandClearQueue()
	{
	}

	private void AddCommandCarStop()
	{
	}

	private void AddCommandStation()
	{
	}

	private void AddCommandBalloonStop()
	{
	}

	private void AddCommandLvupCheck()
	{
	}

	private void AddCommandArriveHeli()
	{
	}

	public void AddMainMoveCommand(int x1, int y1, int x2, int y2, int rapid, bool side, int type)
	{
	}

	public void AddCommand(int[] script)
	{
	}

	public bool Move(float x, float y, int mode)
	{
		return false;
	}

	private int GetScriptID()
	{
		return 0;
	}

	private MapChip GetUnderChip()
	{
		return null;
	}

	private void AddGuest(Character model, int ax, int ay, int ofsX, int ofsY, int vehicleType)
	{
	}

	public void ClearScript()
	{
	}

	private void ArriveQueue()
	{
	}

	private void ClearQueue()
	{
	}

	private void ReturnQueue()
	{
	}

	public void SetQueue(int ax, int ay, int dir)
	{
	}

	private int GetLastLineQueueIndex(int ax, int ay)
	{
		return 0;
	}

	public int[] GetOrderPosition(int ax, int ay, int index)
	{
		return null;
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream stream)
	{
	}
}
