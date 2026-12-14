using kairo.unity.util;

namespace market;

public class MarketConvert
{
	public class MarketConvertData
	{
		public const int TYPE_AD_OFF = 0;

		public const int TYPE_MEDAL_10 = 1;

		public const int TYPE_MEDAL_35 = 2;

		public const int TYPE_MEDAL_100 = 3;

		public const int TYPE_MEDAL_200 = 4;

		public const int TYPE_MEDAL_500 = 5;

		public const int TYPE_AD_OFF_DEBUG = 100;

		public const int TYPE_MEDAL_10_DEBUG = 101;

		public const int TYPE_MEDAL_35_DEBUG = 102;

		public const int TYPE_MEDAL_100_DEBUG = 103;

		public const int TYPE_MEDAL_200_DEBUG = 104;

		public const int TYPE_MEDAL_500_DEBUG = 105;

		public const int TYPE_AD_OFF_CHECK = 106;

		public const int TYPE_MEDAL_10_CHECK = 107;

		public const int TYPE_MEDAL_35_CHECK = 108;

		public const int TYPE_MEDAL_100_CHECK = 109;

		public const int TYPE_MEDAL_200_CHECK = 110;

		public const int TYPE_MEDAL_500_CHECK = 111;

		public sbyte debug_;

		public int type_;

		public int managed_;

		private string showNameJapanese_;

		private string showNameEnglish_;

		private int priceYen_;

		private int priceDollar_;

		public string explain_;

		public static int GetTypeToMedal(int type)
		{
			return 0;
		}

		public static bool IsAdOfftype(int type)
		{
			return false;
		}

		private MarketConvertData()
		{
		}

		public static MarketConvertData UnPack(string dat)
		{
			return null;
		}

		public string GetName()
		{
			return null;
		}

		public int GetPraice()
		{
			return 0;
		}
	}

	public class MarketConvertList
	{
		public string productID_;

		public int dataIndex_;

		public int itemID_;

		public string DeveloperPayload()
		{
			return null;
		}

		public MarketConvertData GetData()
		{
			return null;
		}

		private MarketConvertList()
		{
		}

		public static MarketConvertList UnPack(string dat)
		{
			return null;
		}
	}

	public static MarketConvertList[][] listAry;

	public static MarketConvertData[] dataAry;

	public static string[] csvInfo_;

	public static bool csvListEnable_;

	public const int SAVE_P_END = 0;

	public static readonly Property[] defSaveP_;

	public const int SAVE_I_CSV_VERSION = 0;

	private static int[] defSaveI_;

	private static long[] defSaveL_;

	public const int SAVE_S_CSV_DATA = 0;

	private static string[] defSaveS_;

	public const int SAVEB_END = 0;

	private static readonly byte[][] defSaveB_;

	public static Property save_;

	private const int CSV_INFO_VERSION = 0;

	private const int CSV_INFO_STATE_JP = 1;

	private const int CSV_INFO_STATE_EN = 2;

	private static string[] infoCommad;

	public static void Setup()
	{
	}

	public static void InitSaveData()
	{
	}

	public static void InitParams()
	{
	}

	public static bool SetCsvInfo(string info)
	{
		return false;
	}

	private static int GetCommandIndex(string[] list, string str)
	{
		return 0;
	}

	public static void SaveMarketListInfo()
	{
	}

	public static bool LoadMarketListInfo()
	{
		return false;
	}

	public static bool IsDataNone()
	{
		return false;
	}

	public static MarketConvertData GetMarketConvertData(int type, int id)
	{
		return null;
	}

	public static void AnalyzeMarketItems(string dat, bool force)
	{
	}
}
