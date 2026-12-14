using ext.util;
using java.io;
using kairo.unity.util;

namespace system.billing.ui;

public class ConsumeInfo
{
	public const int FLAG_LOG_ADDED = 2;

	public const int FLAG_LOG_SEVER_DATA = 4;

	public static int BONUS_RATIO;

	public BillingItem parent_;

	private ExInt consumeLifeNow_;

	private ExInt consumeLifeMax_;

	private ExInt bonusValue_;

	private ExByte apply_;

	private ExLong purchaseTime_;

	private ExInt flag_;

	private SecureString productId_;

	private SecureString orderId_;

	public static bool IsIndefinitePeriod()
	{
		return false;
	}

	public ConsumeInfo()
	{
	}

	public ConsumeInfo(BillingItem parent, int bonus, long purchaseTime)
	{
	}

	public string GetProductId()
	{
		return null;
	}

	public string GetOrderId()
	{
		return null;
	}

	public void BitOn(int flag)
	{
	}

	public bool Check(int flag)
	{
		return false;
	}

	public bool IsValidityPeriod()
	{
		return false;
	}

	public long GetValidityPeriod()
	{
		return 0L;
	}

	public string GetValidityPeriodStr()
	{
		return null;
	}

	public long GetPurchaseTime()
	{
		return 0L;
	}

	public void SetPurchaseTime(long purchageTime)
	{
	}

	public int GetConsumeLife()
	{
		return 0;
	}

	public int GetConsumeLife(bool invalidIsZero)
	{
		return 0;
	}

	public int SubConsumeLife(int sub)
	{
		return 0;
	}

	public int GetConsumeMax()
	{
		return 0;
	}

	public int GetConsumeBonus()
	{
		return 0;
	}

	public void AddConsumeBonus(int value)
	{
	}

	public bool IsConsume()
	{
		return false;
	}

	public bool IsAppli()
	{
		return false;
	}

	public void Apply()
	{
	}

	internal void Serialize(OutputStream os)
	{
	}

	internal void Deserialize(InputStream stream, bool bInGame)
	{
	}

	public bool IsSetOrderId()
	{
		return false;
	}

	public void SetOrderId(string orderId)
	{
	}
}
