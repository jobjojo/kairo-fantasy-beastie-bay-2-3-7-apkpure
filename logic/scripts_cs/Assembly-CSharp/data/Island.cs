using java.io;
using java.util;
using kairo.unity.ui;

namespace data;

public class Island : BaseData
{
	public const int COL_COURSE_CLEAR = 0;

	public const int COL_KILL_ENEMY = 1;

	public const int COL_FIND_CASKET = 2;

	public const int COL_BREAK_ROCK = 3;

	public const int COL_BREAK_WOOD = 4;

	public const int COL_BREAK_GRASS = 5;

	public const int COL_EVENT = 6;

	public const int INVEST_TYPE_POPULATION = 0;

	public const int INVEST_TYPE_TRADE = 1;

	public const int INVEST_TYPE_MONEY = 2;

	public const int INVEST_TYPE_TRAFFIC = 3;

	public const int INVEST_TYPE_END = 4;

	public static string[] investNames_;

	public static string[] investExplain_;

	private string name_;

	public sbyte defHide_;

	public sbyte defHideSea_;

	public sbyte homeIsland_;

	public sbyte noHuman_;

	public sbyte pirateShipFlag_;

	public sbyte colosseumFlag_;

	public int mapIndex_;

	public int[] area_;

	public int achieveMax_;

	public int[][] achieveCol_;

	public int[][] achieveEvent_;

	public int eventClientID_;

	public int[] defGuestNum_;

	public int[] defGuestMove_;

	public int[][][] investEnvent_;

	public int[][] frontierEvent_;

	public byte[] exeAchieveEvent_;

	public int achieveNow_;

	public byte[] getGold_;

	public sbyte hide_;

	public sbyte hideSea_;

	public int addGuestNum_;

	public int addGuestMove_;

	public int[] investEnventStep_;

	public sbyte firstArrive_;

	public byte[] exeFrontierEvent_;

	public int visitShipLv_;

	public int visitCarLv_;

	public int visitTrainLv_;

	public int visitSkyLv_;

	public byte[] investOk_;

	public int seaLv_;

	public int[][] seaEnemy_;

	public int skyLv_;

	public int[][] skyEnemy_;

	public static Island UnPack(string s)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream stream)
	{
	}

	public int GetClearAreaRatio()
	{
		return 0;
	}

	public string GetClearInfoStr()
	{
		return null;
	}

	public int GetAchievePoint(Vector v)
	{
		return 0;
	}

	public int GetAchieveRatio()
	{
		return 0;
	}

	public void StartAchieveEvent()
	{
	}

	public void StartFrontierEvent(bool skip)
	{
	}

	public bool IsHide()
	{
		return false;
	}

	public bool IsHideSea()
	{
		return false;
	}

	public string GetName()
	{
		return null;
	}

	public int GetTotalInvestMoney()
	{
		return 0;
	}

	public bool IsInvestMax(int type)
	{
		return false;
	}

	public Vector GetGuest()
	{
		return null;
	}

	public Vector GetFindGuest()
	{
		return null;
	}

	public void AddLvInvest(int type)
	{
	}

	public void AddNewVehicle(int type)
	{
	}

	public int GetVehicleGuestNum()
	{
		return 0;
	}

	public int GetGuestMoveCount()
	{
		return 0;
	}

	public bool CheckInvest()
	{
		return false;
	}

	public Vector GetOpenInvest()
	{
		return null;
	}

	public bool IsFindIsland()
	{
		return false;
	}

	public void DrawClearAreaRatio(Graphics g, int x, int y)
	{
	}

	public int GetTotalInvestRatio()
	{
		return 0;
	}
}
