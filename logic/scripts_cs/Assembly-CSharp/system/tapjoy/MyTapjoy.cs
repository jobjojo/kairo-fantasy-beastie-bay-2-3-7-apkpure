using system.tapjoy.ui;

namespace system.tapjoy;

public class MyTapjoy : Tapjoy
{
	private const string SDK_KEY = "yyTjPF-qTWyXwsGNP4bDdgECBRnKTJ0HwYW5sq8X8zQM8GqW0KpwKcaRzIYU";

	private const string OFFEREALL_NAME = "GetFreeCoin";

	public MyTapjoy()
		: base(null, null, log: false)
	{
	}

	public new static MyTapjoy GetInstance()
	{
		return null;
	}
}
