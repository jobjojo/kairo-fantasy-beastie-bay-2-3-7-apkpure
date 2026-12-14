using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using data;
using form;
using java.io;
using java.util;
using kairo.unity.ui;
using kairo.unity.util;
using main;
using system.coin.ui;

namespace game;

public class Player
{
	public enum POINT
	{
		FOOD = 0,
		WOOD = 1,
		GOLD = 2,
		END = 3
	}

	[CompilerGenerated]
	private sealed class _003CEnumerateCoinLog_003Ed__128 : IEnumerable<CoinLogRecord>, IEnumerable, IEnumerator<CoinLogRecord>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private CoinLogRecord _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public Player _003C_003E4__this;

		private IEnumerator _003C_003E7__wrap1;

		CoinLogRecord IEnumerator<CoinLogRecord>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEnumerateCoinLog_003Ed__128(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		IEnumerator<CoinLogRecord> IEnumerable<CoinLogRecord>.GetEnumerator()
		{
			return null;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private byte[] moneyBytes_;

	private byte[][] researchPointBytes_;

	private static bool cheatCheck_;

	public const int COIN_HISTORY_MAX_NUM = 65536;

	public const int GAME_END_YEAR = 5;

	private static AppData apdat_;

	public const string defIslandName = "とこなつ島";

	public const string firstFriendName_ = "ペッタロウ";

	public string islandName_;

	public Human human_;

	public Vector delayEventStock_;

	private long money_;

	public const int MONEY_TYPE_GUEST = 0;

	public const int MONEY_TYPE_RUNNING = 1;

	public const int MONEY_TYPE_OTHER = 2;

	public const int MONEY_TYPE_END = 3;

	public long[][][] moneyTable_;

	private int[] researchPoint_;

	public const int START_GOLD_NUM = 5;

	public const int RESEARCH_ADD_HARVEST = 0;

	public const int RESEARCH_ADD_OTHER = 1;

	public int[][][] foodPointTable_;

	public int[][][] woodPointTable_;

	public int[][][] goldPointTable_;

	public const int ENEMY_BOX_MAX = 45;

	public Vector enemyBox_;

	public const int FORCE_LINE_MAX = 3;

	public const int FORCE_MAX = 3;

	public const int WORKER_MAX = 3;

	public int forceIndex_;

	public const int MAP_HOME = 0;

	public const int MAP_SEARCH = 1;

	public const int MAP_TMP = 2;

	public const int MAP_END = 3;

	public Map[] map_;

	public int currentMapIndex_;

	public const int MAP_TYPE_HOME = 0;

	public const int MAP_TYPE_WORLD = 1;

	public const int MAP_TYPE_SEARCH = 2;

	public const int STATE_NORMAL = 0;

	public const int STATE_GOING = 1;

	public const int STATE_SEARCH = 2;

	public int state_;

	public int searchIslandIndex_;

	public int searchAreaIndex_;

	public float sailingMoveLengthNow_;

	public float sailingMoveLengthMax_;

	public const int SAILING_BOTTOM_STATE_OPEN = 0;

	public const int SAILING_BOTTOM_STATE_CLOSE = 1;

	public int sailingBottomState_;

	public int sailingBottomHeight_;

	public int sailingBottomFrame_;

	public const int BOTTOM_HEIGHT = 41;

	public SearchCourse searchCourse_;

	public Vector captureEnemy_;

	public Vector reserveCasket_;

	public const int FLAG_RESEARCH_OK = 0;

	public const int FLAG_WORLD_MAP_OK = 1;

	public const int FLAG_ROAD_OK = 2;

	public const int FLAG_RAIL_ROAD_OK = 3;

	public const int FLAG_ITEM_SHOP_OK = 4;

	public const int FLAG_GACHA_OK = 5;

	public const int FLAG_GOLD_SHOP_OK = 6;

	public const int FLAG_MASTER_OK = 7;

	public const int FLAG_GOOD_BAY_OK = 8;

	public const int FLAG_SHOP_HARVEST_OK = 9;

	public const int FLAG_CAPTURE_EVENT_GROUP = 10;

	public const int FLAG_ENDING = 11;

	public const int FLAG_HIGH_SPEED = 12;

	public const int FLAG_HARD_MODE = 13;

	public const int FLAG_AUTO_BATTLE_OK = 14;

	public const int FLAG_SHOW_MENU_MARKET_HISTORY = 15;

	public const int FLAG_EXPL_CUSTOMER_FOLLOW = 16;

	public const int FLAG_END = 17;

	private byte[] eventFlag_;

	private int addFoodPointMax_;

	private int addWoodPointMax_;

	public int searchMapCursorX_;

	public int searchMapCursorY_;

	public int shoppingEquipLv_;

	public int shoppingItemLv_;

	public int shoppingChipLv_;

	public Vector tourVehicle_;

	public int searchIslandReturnTime_;

	public int allCaptureNum_;

	public int allGuestVisitNum_;

	public Vector trophyEvent_;

	public int playTime_;

	public int destroyTeam_;

	public const int MASTER_MAX_NUM = 30;

	public const int MASTER_PARAM_MODEL_ID = 0;

	public const int MASTER_PARAM_LV = 1;

	public const int MASTER_PARAM_PERSONALITY = 2;

	public const int MASTER_PARAM_WISE = 3;

	public const int MASTER_HOME_X = 4;

	public const int MASTER_HOME_Y = 5;

	public const int MASTER_ARY_ID = 6;

	public const int MASTER_END = 7;

	private Vector masterList_;

	public Vector mapEnemy_;

	public int mapApperEnemyCount_;

	public int[] guestNum_;

	public Vector marketHistory_;

	public sbyte autoBattleMode_;

	public sbyte autoCapture_;

	public BattleForm frmBattle_;

	public const int ENEMY_LV_FIRST_LIMIT = 20;

	public FastVector<long[]> coinHistory_;

	private int coinCheckTime_;

	private long realTime_;

	private bool checkCoinExpiration_;

	private int loadHumanTmpIndex_;

	private int[] getNextLoopFrameTmp_;

	public const int CASKET_TYPE_RED = 0;

	public const int CASKET_TYPE_WOOD = 1;

	public const int CASKET_TYPE_BAG = 2;

	public const int HELI_STATE_NONE = 0;

	public const int HELI_STATE_GO_ISLAND = 1;

	public const int HELI_STATE_RETURN_HOME = 2;

	public int heliState_;

	public int heliGoIsland_;

	public int heliStep_;

	public int heliPosX_;

	public int heliPosY_;

	public int heliHeight_;

	public int heliFrame_;

	public int heliWait_;

	public int heliGoalX_;

	public int heliGoalY_;

	public int heliGoalHeight_;

	public int heliInvestType_;

	private static int[] cursorTmp_;

	private int tmpHomeIslandID_;

	public const int MEET_SPEED_NORMAL = 0;

	public const int MEET_SPEED_HIGH = 1;

	public const int MEET_SPEED_FORCE = 2;

	public const int MEET_SPEED_WARP = 3;

	public bool Suspended { get; set; }

	private void UpdataPointBytes()
	{
	}

	public int GetGoldPoint()
	{
		return 0;
	}

	public void CheckPoints()
	{
	}

	public static string GetPointName(POINT type)
	{
		return null;
	}

	public bool[] GetEventFlag()
	{
		return null;
	}

	public Player(bool init)
	{
	}

	public Player()
	{
	}

	public void NewGame()
	{
	}

	public void InitHuman()
	{
	}

	public void AddCoinHistory(long time, SubForm.GET_COIN_TYPE eGetCoinType, POINT type, int addValue, bool prepend = true)
	{
	}

	public void AddCoinHistory(long time, SubForm.GET_COIN_TYPE eGetCoinType, int oldNum, int newNum, bool prepend = true)
	{
	}

	public void RemoveNullCoinHistory()
	{
	}

	[IteratorStateMachine(typeof(_003CEnumerateCoinLog_003Ed__128))]
	public IEnumerable<CoinLogRecord> EnumerateCoinLog()
	{
		return null;
	}

	public void AddMapResident(int index)
	{
	}

	public void AddMapEnemy(Enemy e)
	{
	}

	public void GoodBayEnemy(int index)
	{
	}

	public void AddMaster(int addIndex, string name, int modelID, int lv, int personality, int wise)
	{
	}

	public short[] GetMaster(int index)
	{
		return null;
	}

	public short[] GetMaster(int ax, int ay)
	{
		return null;
	}

	public Vector GetMaster()
	{
		return null;
	}

	public void RemoveMaster(int index)
	{
	}

	public int GetMasterSize()
	{
		return 0;
	}

	public long GetMoney()
	{
		return 0L;
	}

	public void AddMoney(int type, long val)
	{
	}

	public int GetResearchPoint(POINT type)
	{
		return 0;
	}

	public int GetResearchPointRatio(POINT type)
	{
		return 0;
	}

	public void AddResearchPoint(int addType, POINT type, int val, SubForm.GET_COIN_TYPE eGetCoinType = SubForm.GET_COIN_TYPE.IN_GAME)
	{
	}

	public int GetResearchPointMax(POINT type)
	{
		return 0;
	}

	public void AddEnemyBox(Enemy capture)
	{
	}

	public void LoadFinal()
	{
	}

	public Map GetMap(int index)
	{
		return null;
	}

	public Map GetHomeMap()
	{
		return null;
	}

	public Map GetSearchMap()
	{
		return null;
	}

	public Map GetCurrentMap()
	{
		return null;
	}

	public Island GetCurrentIsland()
	{
		return null;
	}

	public bool IsCurrentMapIsHome()
	{
		return false;
	}

	public bool IsCurrentMapIsHome(Map map)
	{
		return false;
	}

	public void GoSearchMap(int index)
	{
	}

	public Map LoadSearchMap()
	{
		return null;
	}

	public Island GetSearchIsland()
	{
		return null;
	}

	public void UpdataMapInfo()
	{
	}

	public bool IsReseachOk()
	{
		return false;
	}

	public int MapIndexOf(Map map)
	{
		return 0;
	}

	public Course GetSearchCourse()
	{
		return null;
	}

	public void GoSearchArea(Course course)
	{
	}

	public void ProSearch()
	{
	}

	public void DrawSearch(Graphics g, int ofx, int ofy, int areaW, int areaH, bool isBattle = false)
	{
	}

	public void ResetSearch()
	{
	}

	public void ChangeSailingBottomState(int state)
	{
	}

	public void ClearSailingBottomInfo()
	{
	}

	public bool IsSailing()
	{
		return false;
	}

	public void SailingBottomUpData()
	{
	}

	public void StartSearch()
	{
	}

	public int[] GetNextLoopFrame(int sebID, int frame)
	{
		return null;
	}

	public void Draw(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public Character GetCharacter()
	{
		return null;
	}

	public int GetForceMax()
	{
		return 0;
	}

	public bool CheckEnemyTruck()
	{
		return false;
	}

	public Survival GetSurvival(int type)
	{
		return null;
	}

	public Vector GetForce()
	{
		return null;
	}

	public bool SetEnemyFriend()
	{
		return false;
	}

	public void AddReserveCasket(int casketType, int[] info)
	{
	}

	public void RemoveReserveCasket()
	{
	}

	public bool CheckEventFlag(int index)
	{
		return false;
	}

	public void EventFlagOn(int index)
	{
	}

	public void EventFlagOff(int index)
	{
	}

	public bool OneHourProcess()
	{
		return false;
	}

	public void InitHeli()
	{
	}

	public void GoInvestHeli(WorldChip chip, int investType)
	{
	}

	public void ReturnInvestHeli()
	{
	}

	public bool ProHeli()
	{
		return false;
	}

	public void DrawHeli(Graphics g, int ofx, int ofy, bool shadow)
	{
	}

	public int[] GetCursor()
	{
		return null;
	}

	public void SetCursor(int x, int y)
	{
	}

	public void SetCursor(int type, int x, int y)
	{
	}

	public bool IsCharSearchMap()
	{
		return false;
	}

	public bool IsCharHomeMap()
	{
		return false;
	}

	public Island GetHomeIsland()
	{
		return null;
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream var_in)
	{
	}

	public bool CheckMarketHistory(string marketID)
	{
		return false;
	}

	public bool ProAutoBattle()
	{
		return false;
	}

	public int GetMeetingSpeed()
	{
		return 0;
	}

	public void RealTimeProcess()
	{
	}
}
