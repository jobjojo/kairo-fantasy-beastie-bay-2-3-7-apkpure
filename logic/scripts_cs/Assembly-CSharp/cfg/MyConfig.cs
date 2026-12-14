using kairo.common.cfg;

namespace cfg;

public class MyConfig : Config
{
	public new static int APPLI_TYPE;

	public new static bool DEBUG;

	public new static bool PTW;

	public new static bool COUNT_ENABLE;

	public new static bool PRINT;

	public new static bool USE_UNUSE_CHECK;

	public new static int LANGUAGE;

	public new static string BUILD_TIMESTAMP;

	public new static int APPLI_VERSION;

	public new static bool PURCHASE_CONSUMABLE;

	public new static bool LOWDEPTH_TEST;

	public new static bool FULLSCREEN;

	public new static int AD_SIZE;

	public new static bool LOCALIZE_FONT_SCALE;

	public new static bool ICLOUD;

	public new static string BASE64_PUBLIC_KEY;

	public new static string AD_UNIT_ID;

	public new static bool HTTPS;

	public new static bool TRACE_URL;

	public new static bool DEBUG_UID;

	public new static string UID;

	public new static bool REGIST_ENABLE;

	public new static bool TRIAL_VERSION;

	public new static bool ADMOB_ENABLE;

	public new static bool DEBUG_CMD;

	public new static bool SHOW_DEBUG;

	public new static bool SHOW_FPS;

	public new static bool SHOW_MEM;

	public new static bool USE_ADVERTISING_ID;

	public static bool ROOT;

	public static int PLAY_BONUS_MAX;

	public static int PLAY_BONUS_WAIT;

	public const int GAMESCREEN_WIDTH = 240;

	public const int GAMESCREEN_HEIGHT = 240;

	public static int COUNT_STATE_FULL;

	public static int COUNT_STATE_PHP;

	public static int COUNT_STATE_ANALYTICS;

	public static bool SOUND_LOAD_OK;

	public new static bool UNITY_EDITOR;

	public static int PAD_AD_OFF_H;

	public new static int PID;

	public static string URL_HOME;

	public static string URL_PHP_HOME;

	public static string URL_COUNTER;

	public static string URL_RANK;

	public static string URL_NEW_HOST;

	public new static string APPLI_NAME;

	public new static string OUTPUT_CSV_NAME;

	public static bool sebScaleDraw_;

	public static bool trueCapture_;

	public static bool mapHeight_;

	public static bool showCurFrame_;

	public static bool noBattle_;

	public static bool noTalk_;

	private static string strDebugResult_;

	public static int PHP_MODE_MARKET_VERSION;

	public static int PHP_MODE_MARKET_LIST_DL;

	public static int PHP_MODE_GET_TOTAL_RANK;

	public static int PHP_MODE_GET_WEEKLY_RANK;

	public static int PHP_MODE_COUNTER;

	private static bool useConnectPHP_;

	public static void ShowErrorDialog(string text)
	{
	}

	public static void ShowInfoDialog(string text)
	{
	}

	public static string GetDebugResult()
	{
		return null;
	}

	public static long[] GetRanking(bool total)
	{
		return null;
	}

	public static string SendWeeklyScore(long score)
	{
		return null;
	}

	public static string SendTotalScore(long score)
	{
		return null;
	}

	public static string SendRankScore(bool total, long score)
	{
		return null;
	}

	public static byte[] ConnectAccessCounter(string title)
	{
		return null;
	}

	public static byte[] ConnectAccessCounter(string title, int state)
	{
		return null;
	}

	public static byte[] ConnectShopAccessCounter(string itemName)
	{
		return null;
	}

	public static byte[] ConnectShopAccessCounter(string itemName, int state)
	{
		return null;
	}

	public static byte[] ConnectAccessCounter(string directory, string title, int state)
	{
		return null;
	}

	public static byte[] ConnectPHP(int mode)
	{
		return null;
	}

	public static byte[] ConnectPHP(int mode, string param)
	{
		return null;
	}
}
