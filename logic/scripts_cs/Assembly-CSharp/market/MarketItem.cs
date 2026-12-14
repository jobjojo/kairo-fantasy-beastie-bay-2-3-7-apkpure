namespace market;

public class MarketItem
{
	public const int ITEM_TYPE_OFF_ADVERT = 0;

	public const int ITEM_TYPE_MEDAL_10 = 1;

	public const int ITEM_TYPE_MEDAL_35 = 2;

	public const int ITEM_TYPE_MEDAL_100 = 3;

	public const int ITEM_TYPE_MEDAL_200 = 4;

	public const int ITEM_TYPE_MEDAL_500 = 5;

	public static string[] marketType;

	public const int SCR_TYPE = 0;

	public const int SCR_ID = 1;

	public const int SCR_EXPLAIN = 2;

	private static string[] scr;

	public static MarketItem[] items;

	public string itemName_;

	public string productID_;

	public int managed_;

	private int price_;

	public object[] option_;

	public static int GetTypeToMedal(int type)
	{
		return 0;
	}

	public string DeveloperPayload()
	{
		return null;
	}

	public static MarketItem AnalyzeMarketItem(string dat)
	{
		return null;
	}

	public MarketItem(int managed, string name, string ID, int price, object[] option)
	{
	}

	public int GetIntOption(int scr)
	{
		return 0;
	}

	public string GetStrOption(int scr)
	{
		return null;
	}

	public int GetPrice()
	{
		return 0;
	}

	private static int GetID(string txt)
	{
		return 0;
	}

	private static int CheckStrList(string[] list, string str)
	{
		return 0;
	}

	public static void AnalyzeMarketItems(string dat)
	{
	}

	public static MarketItem GetMarketItem(int type, int ID)
	{
		return null;
	}
}
