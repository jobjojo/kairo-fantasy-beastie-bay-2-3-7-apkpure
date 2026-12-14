using java.io;
using java.util;
using kairo.unity.util;

namespace market;

public class Market
{
	public class PurchaseSaveData
	{
		public string productID_;

		public long buyTime_;

		public string developerPayload_;

		public int purchaseState_;

		public PurchaseSaveData(string ID, long time, string developerPayload, int purchaseState)
		{
		}

		public void Save(OutputStream os)
		{
		}

		public static PurchaseSaveData Load(InputStream var_in)
		{
			return null;
		}

		public bool Equals(PurchaseSaveData dat)
		{
			return false;
		}

		public string[] GetSplitDeveloperPayload()
		{
			return null;
		}
	}

	public enum PurchaseState
	{
		PURCHASED = 0,
		CANCELED = 1,
		REFUNDED = 2
	}

	public class OrderItemData
	{
		public string productID_;

		public string developerPayload_;

		private OrderItemData()
		{
		}

		public OrderItemData(string productID, string developerPayload)
		{
		}

		public void Save(OutputStream os)
		{
		}

		public static OrderItemData Load(InputStream var_in)
		{
			return null;
		}

		public bool Equals(OrderItemData dat)
		{
			return false;
		}
	}

	public const int MARKET_VERSION = 100;

	private static string TAG;

	private static Market instance_;

	public const bool CONVERT_LIST_MODE = true;

	private const int SUPPORT_NONE = 0;

	private const int SUPPORT_YES = 1;

	private const int SUPPORT_NO = 2;

	private int isBillingSupported_;

	private int isSubscription_;

	public const int PURCHASE_RESPONSE_NONE = 0;

	public const int PURCHASE_RESPONSE_BUY = 1;

	public const int PURCHASE_RESPONSE_CANCEL = 2;

	public int purchaseResponseState_;

	public bool marketRespons_;

	public Vector<OrderItemData> orderItemList_;

	private Vector<PurchaseSaveData> purchaseList_;

	internal static readonly int RSMARKET_BUY;

	internal static readonly int RSMARKET_LIST;

	public const int MANAGED = 0;

	public const int UNMANAGED = 1;

	public const int SUBSCRIPTION = 2;

	public static long checkRestoreTime_;

	public static long checkOrderRestoreTime_;

	public static readonly Property[] defSysSaveP_;

	public const int SAVE_P_END = 0;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_VERSION = 0;

	public const int SAVEI_RESTORE_FLAG = 1;

	private int[] defSaveI_;

	public const int SAVEL_RESTORE_TIME = 0;

	public const int SAVEL_ORDER_TIME = 1;

	private long[] defSaveL_;

	private string[] defSaveS_;

	public const int SAVEB_PURCHASE_DATA = 0;

	public const int SAVEB_ORDER_DATA = 1;

	public const int SAVEB_END = 2;

	private static readonly byte[][] defSaveB_;

	private Property save_;

	private object SaveMarket_lock;

	private static bool saveLockFlag_;

	public const int TEST_PURCHASED = 0;

	public const int TEST_CANCELED = 1;

	public const int TEST_REFUNDED = 2;

	public const int TEST_ITEM_UNAVAILABLE = 3;

	public static string[] testCode;

	private string debugDeveloperPayload_;

	private static object DownloadMarketList_lock;

	private static bool downloadMarketList_;

	private object OrderItemDataToByteArray_lock;

	private object LoadOrderItemData_lock;

	private object AddOrderItemData_lock;

	private object RemoveOrderItem_lock;

	private object RemoveAllOrderItem_lock;

	private bool CreateRecordStore()
	{
		return false;
	}

	private void InitSaveData()
	{
	}

	public void SaveMarket()
	{
	}

	private bool LoadMarket()
	{
		return false;
	}

	public static bool CheckOsVersion()
	{
		return false;
	}

	public static void AdMobInvisible()
	{
	}

	public static bool IsTestCode(string ID)
	{
		return false;
	}

	public static Market CreateInstance()
	{
		return null;
	}

	public static Market GetInstance()
	{
		return null;
	}

	private Market()
	{
	}

	public static void Setup()
	{
	}

	public Vector<PurchaseSaveData> GetPurchaseList()
	{
		return null;
	}

	public void RemovePurchaseList()
	{
	}

	private byte[] PurchaseSaveDataToByteArray()
	{
		return null;
	}

	private void LoadPurchaseSaveData(byte[] dat)
	{
	}

	public bool CheckBuy(MarketItem item)
	{
		return false;
	}

	public bool CheckBuy(MarketConvert.MarketConvertList item)
	{
		return false;
	}

	public string GetPurchaseStringList()
	{
		return null;
	}

	private bool AddPurchaseData(PurchaseSaveData data)
	{
		return false;
	}

	private byte[] OrderItemDataToByteArray()
	{
		return null;
	}

	private void LoadOrderItemData(byte[] dat)
	{
	}

	private void AddOrderItemData(OrderItemData dat)
	{
	}

	public bool CheckOrder(MarketConvert.MarketConvertList item)
	{
		return false;
	}

	public bool CheckOrder(string productID, string developerPayload)
	{
		return false;
	}

	public bool RemoveOrderItem(string productID, string developerPayload, bool save)
	{
		return false;
	}

	public void RemoveAllOrderItem()
	{
	}
}
