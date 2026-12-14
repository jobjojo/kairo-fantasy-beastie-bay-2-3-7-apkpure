using java.lang;
using kairo.unity.ui;

namespace form;

public class PrintForm : MyFormBase
{
	private JRuntime runtime_;

	private int loop_;

	private int screenWidth_;

	private int screenHeight_;

	private int mode_;

	public static long drawMSec_;

	public static long updateMSec_;

	public static long skipCount_;

	private int[] pos_;

	public PrintForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public void DrawInfo(Graphics g, long value, int[] pos, int w, int color, bool percent, string text)
	{
	}

	public void DrawNum(Graphics g, long value, int x, int y, int w)
	{
	}

	public void DrawNum(Graphics g, long value, int x, int y, int w, bool percent)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool CheckMainWindow()
	{
		return false;
	}
}
