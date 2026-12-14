using form;
using java.io;
using java.util;
using kairo.unity.ui;
using main;
using system.billing.ui;

namespace system.billing;

public class MyBilling : BillingManager
{
	internal static IApplication app_;

	internal static FormManager fm_;

	internal static AppData apdat_;

	public const int ITEM_AD_OFF = 0;

	public const int TICKET_MAX = 999;

	public const string TICKET_PRODUCT = "medal";

	public const string AD_OFF_PRODUCT = "ad";

	public Vector<ConsumeInfo> consumeInfoList_;

	public const int BILLING_VER3_YEAR = 2014;

	public const int BILLING_VER3_MONTH = 6;

	public const int BILLING_VER3_DATE = 15;

	private object UpdateConsumeInfo_lock;

	private string[][] GetBillingTable()
	{
		return null;
	}

	private MyBilling()
	{
	}

	public new static MyBilling GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public override void UpdateBillingItems(bool detail)
	{
	}

	public override bool ExecuteApplyTask(ApplyTask task)
	{
		return false;
	}

	public override void Provisioning(ApplyTask task)
	{
	}

	public override void Cancel(ApplyTask task)
	{
	}

	public override bool CheckPlayingGame()
	{
		return false;
	}

	public override void Load(byte[] data)
	{
	}

	public override byte[] Write()
	{
		return null;
	}

	public override void TakePurchaseItem(BillingItem item, bool take)
	{
	}

	public override string GetMarketPurchaseFooterParam()
	{
		return null;
	}

	public byte[] WriteConsumeInfo()
	{
		return null;
	}

	public void LoadConsumeInfo(byte[] data)
	{
	}

	private static bool ProductCheck(ConsumeInfo info)
	{
		return false;
	}

	private void SortConsumeInfoList()
	{
	}

	public void UpdateConsumeInfo()
	{
	}

	public int GetPurchaseMedal()
	{
		return 0;
	}

	public int GetConsumeInfoNum()
	{
		return 0;
	}

	public Vector<ConsumeInfo> GetConsumeInfoList()
	{
		return null;
	}

	public int GetPurchaseMedal(int aryId)
	{
		return 0;
	}

	public ConsumeInfo GetConsumeInfo(int aryId)
	{
		return null;
	}

	public int SubPurchaseMedal(int sub)
	{
		return 0;
	}

	public bool IsVer2BillingItem(long purchase_millsecond)
	{
		return false;
	}

	public void SerializeV3HikitsugiConsumeInfo(ByteArrayOutputStream baos)
	{
	}

	public void DeserializeV3HikitsugiConsumeInfo(byte[] data)
	{
	}

	public override bool CheckPaymentProduct_NonConsumable(int productType, string productID, string paymentProduct)
	{
		return false;
	}

	private void RestoreOrderId(ConsumeInfo info)
	{
	}
}
