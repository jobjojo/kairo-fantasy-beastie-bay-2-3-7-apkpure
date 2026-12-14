using System;
using java.lang;
using java.util;
using kairo.unity.ad;
using kairo.unity.ui;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private const int WAIT = 4;

	private int frame_;

	private int loop_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private int focus_;

	private InterstitialAd interstitial_;

	private byte[] regist_;

	private string error_;

	private JThread th_;

	private Exception e_;

	private const int RESLOAD_SEB_WAVE = 0;

	private const int RESLOAD_SEB_PARTS = 1;

	private const int RESLOAD_SEB_KAIRO = 2;

	private const int RESLOAD_SEB_MAN = 3;

	private const int PARTS_SIGNBOARD = 0;

	private const int PARTS_COMPANY = 1;

	private const int PARTS_BIG_CLOUD = 2;

	private const int PARTS_CLOUD = 3;

	private ResourceManager resLoad_;

	private const int STATE_BOOT = 0;

	private const int STATE_DOWNLOAD = 1;

	private const int STATE_LOAD = 2;

	private const int STATE_REGIST = 3;

	private const int STATE_ERROR = 4;

	private const int STATE_FINISH = 5;

	private const int STATE_VERSIONUP = 6;

	private const int STATE_OSUMAI = 7;

	private int state_;

	private bool httpErr_;

	private static readonly int[][] softLabels_;

	private int waveLoop_;

	private int waveFrame_;

	private int[][] cloud_;

	private static readonly string[][] linkListBase;

	private const int LINK_LIST_FOCUS = 1;

	private const int LINK_ACCESS = 0;

	private const int LINK_URL = 1;

	private const int LINK_WORD_0 = 2;

	private const int LINK_WORD_1 = 3;

	private const int LINK_WORD_2 = 4;

	private const int LINK_COUNT = 5;

	private string[] linkList;

	private static Vector classLoad_;

	public override string ToString()
	{
		return null;
	}

	public BootForm()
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

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public void LoadBox(Graphics g, string str, int cnt, int num, int fontOff)
	{
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	public void Run()
	{
	}

	public void Load()
	{
	}

	private void ClassLoad()
	{
	}

	private void DrawOsumaiLink(Graphics g)
	{
	}

	public static void FillGradationRect(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static int GetColorOfRGB(int r, int g, int b)
	{
		return 0;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
