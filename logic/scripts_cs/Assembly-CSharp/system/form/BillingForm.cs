using form;
using java.lang;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;
using system.billing.ui;

namespace system.form;

public class BillingForm : MyFormBase, JRunnable
{
	private enum HistoryPageId
	{
		Buy = 0,
		Increase = 1,
		Max = 2
	}

	public const int FORMID_BILLING = 900;

	public const int TYPE_MARKET_NOTES = 0;

	public const int TYPE_HTTP_CONNECT_ERR = 1;

	public const int TYPE_RECEIVED_MARKET = 2;

	public const int TYPE_GOLD_SHOP = 3;

	public const int TYPE_BILLING_ITEM = 4;

	public const int TYPE_MEDAL_HISTORY = 5;

	public const int TYPE_PURCHASE_CANCELLED = 6;

	public const int TYPE_RECEIVED_MARKET_NEW_GAME = 7;

	public const int TYPE_SUPPORT = 8;

	public const int TYPE_COIN_SHOP = 9;

	public const int TYPE_GET_COIN_CHOICE = 10;

	public int type_;

	public bool bAutoPop_;

	public bool bForcePop_;

	private static readonly int[][] configData_;

	private int scrollValue_;

	public bool untilActiveHide_;

	private int select_;

	private int select2_;

	private int x_;

	private int y_;

	private int loopCounter_;

	private int frame_;

	private int frame2_;

	private int page_;

	private int mode_;

	private TextLayout textLay_;

	public int value1_;

	public int value2_;

	public int value3_;

	private BillingForm bform_;

	public ApplyTask task_;

	public BillingItem item_;

	public BillingItem[] sales_;

	public string[] marketNotes_;

	private bool skipUpdateSales_;

	private string password_;

	private HistoryPageId eHistoryPageId_;

	public Vector ary1_;

	public FastVector aryIncrease_;

	private string text_;

	private int processStep_;

	private float camX_;

	private float camY_;

	public bool backAlpha_;

	private bool bUpdateLabel_;

	private bool bRequestUpdateLabel_;

	public static bool admobSkipPurchase_;

	private int wipeRatio_;

	private const int SHOW_SALE_H = 6;

	private const int MAKET_ITEM_GET_END_FRAME = 25;

	private const int MAKET_ITEM_GET_END_FRAME2 = 50;

	public int dialogId_;

	private const int THTYPE_GETLIST = 0;

	private const int THTYPE_PURCHASE = 1;

	private const int THTYPE_GIFT = 2;

	private int threadType_;

	private const int THSTATE_NONE = 0;

	private const int THSTATE_RUN = 1;

	private const int THSTATE_SUCCESS = 2;

	private const int THSTATE_FAILURE = 3;

	private int threadState_;

	private long threadBeginTime_;

	private int threadFrame_;

	private string error_;

	private JThread th_;

	private string[] gift_;

	internal static readonly int RESBILLING_SEB_OWNER_L;

	internal static readonly int RESBILLING_SEB_OWNER_R;

	internal static readonly int RESBILLING_SEB_TICKET;

	internal static readonly int RESBILLING_SEB_TALK_ASSIST00R;

	internal static readonly int RESBILLING_SEB_TALK_ASSIST01R;

	internal static readonly int RESBILLING_SEB_FOUNDATION;

	internal static readonly int RESBILLING_SEB_JUMP_ASSIST00;

	internal static readonly int RESBILLING_SEB_JUMP_ASSIST01;

	internal static readonly int RESBILLING_SEB_GET;

	internal static readonly int RESBILLING_SEB_EFFECT00;

	internal static readonly int RESBILLING_SEB_AD_OFF;

	internal static ResourceManager resBilling_;

	private const int GET_COIN_CHOICE_SELECT_BUY_COIN = 0;

	private const int GET_COIN_CHOICE_SELECT_COIN_SHOP = 1;

	private const int GET_COIN_CHOICE_SELECT_INSTALL_BONUS = 2;

	private const int GOLD_SHOP_GET_LIST = 0;

	private const int GOLD_SHOP_GREETING = 1;

	private const int GOLD_SHOP_BUY = 2;

	private const int COIN_HISTORY_DATE = 0;

	private const int COIN_HISTORY_TYPE = 1;

	private const int COIN_HISTORY_OLD_NUM = 2;

	private const int COIN_HISTORY_NEW_NUM = 3;

	private const int MiniBoxX = 8;

	private const int MiniBoxY = 178;

	private const int MiniBoxWidth = 214;

	private static int[] drawAdOffButtoan_result;

	public override string ToString()
	{
		return null;
	}

	public bool IsShopType()
	{
		return false;
	}

	public BillingForm()
		: base(0)
	{
	}

	public BillingForm(int type, bool bUpdateLabel = true)
		: base(0)
	{
	}

	public BillingForm(int type, ApplyTask provide)
		: base(0)
	{
	}

	internal static void LoadResource()
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update()
	{
		return false;
	}

	private bool UpdateGetCoinChoice()
	{
		return false;
	}

	public bool CheckPassWordState()
	{
		return false;
	}

	public void CallPassWord()
	{
	}

	private void InitGoldShop()
	{
	}

	private bool ProGoldShop()
	{
		return false;
	}

	private void GotoExchangeMoney(long price)
	{
	}

	private void ProSupport()
	{
	}

	private void DrawGoldShop(Graphics g)
	{
	}

	private void DrawFAQFrame(Graphics g, int x, int y)
	{
	}

	private void RefreshMarketList(bool force)
	{
	}

	private void RefreshShopBalloon(bool reflect)
	{
	}

	private void SetShopBalloon(string text)
	{
	}

	private void InitBillingItem()
	{
	}

	private bool ProBillingItem()
	{
		return false;
	}

	private void DrawBillingItem(Graphics g)
	{
	}

	private void InitMedalHistory()
	{
	}

	private bool ProMedalHistory()
	{
		return false;
	}

	private void ChangeMedalHistory(int mode)
	{
	}

	private void DrawMedalHistory(Graphics g)
	{
	}

	private void DrawMedalHistoryIncrease(Graphics g, int clipX, int clipY, int clipW, int clipH, int bx, int by, int bw, int bh, int width)
	{
	}

	private void DrawMedalHistoryBuy(Graphics g, int clipX, int clipY, int clipW, int clipH, int bx, int by, int bw, int bh, int width)
	{
	}

	private void InitPurchaseCancelled()
	{
	}

	private bool ProPurchaseCancelled()
	{
		return false;
	}

	private void DrawPurchaseCancelled(Graphics g)
	{
	}

	public static void DrawMiniBox(Graphics g, int x, int y, int w)
	{
	}

	private void InitRecivedMarketNewGame()
	{
	}

	private bool ProRecivedMarketNewGame()
	{
		return false;
	}

	private void DrawRecivedMarketNewGame(Graphics g)
	{
	}

	public static void DrawRepeat(Graphics g, Image[] img, Seb seb, int x, int y, int imgOff, int imgH, int cenW)
	{
	}

	private void DrawScroll(Graphics g, int x, int y, int height, int num, int showMax)
	{
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int[] touch)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int color, int[] touch)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, int[] touch)
	{
		return null;
	}

	private void ScrollControl(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax, int value)
	{
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public override bool CheckMainWindow()
	{
		return false;
	}

	public void SetSoftlabel()
	{
	}

	public void UpdateSaleList()
	{
	}

	public void ThreadStart(int type)
	{
	}

	public void Run()
	{
	}

	public static void DrawLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawDotLine(Graphics g, int x1, int y1, int x2, int y2, int color)
	{
	}

	public static void DrawRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void DrawRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect(Graphics g, int x, int y, int width, int height, int color)
	{
	}

	public static void FillRect2(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void FillRect3(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void FillRect4(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3, int color4)
	{
	}

	public static void FillRectShadow(Graphics g, int x, int y, int width, int height, int color1, int color2, int color3)
	{
	}

	public static void DrawObi(Graphics g, int x, int y, int width, int height, int color1, int color2)
	{
	}

	public static void DrawGradation(Graphics g, int dx, int dy, int sx, int sy, int w, int h, int sr, int sg, int sb, int dr, int dg, int db)
	{
	}

	internal new static string Comma(long value)
	{
		return null;
	}

	public static int[] DrawAdOffButtoan(Graphics g, int dx, int dy, int dw, int dh, int frame)
	{
		return null;
	}

	private void DrawGetCoinChoice(Graphics g)
	{
	}

	private static void DrawCoinBox(Graphics g, int x, int y, int w, int h, int color1, int color2, int graStart, int graEnd)
	{
	}

	private void DrawButton(Graphics g, string str, int x, int y, int index, int anchor)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
