using java.io;
using java.util;
using system.billing.ui;

namespace system.billing;

public class MyItem : BillingItem
{
	public ConsumeInfo info_;

	public Vector<ConsumeInfo> consumeInfoList_;

	public override void Init(int id, int flag, string productId, string name, string price, int type, string explain)
	{
	}

	public override void Serialize(OutputStream os)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
