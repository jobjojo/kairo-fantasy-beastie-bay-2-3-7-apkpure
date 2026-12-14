using System.Collections.Generic;
using java.io;
using java.util;
using kairo.unity.form;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace ext.util;

public class Lib
{
	public delegate double SortJudge(object obj);

	public const int ANCHOR_WIDTH_CENTER = 256;

	public const int ANCHOR_HEIGHT_CENTER = 512;

	private static AppData apdat_;

	public const sbyte ERR_NUM = -1;

	public const sbyte NO = 1;

	public const sbyte YES = 0;

	public static SecureString host_;

	public static Vector<Image[]> lifeImg_;

	private static Vector<long[]> calTime_;

	private static int[] getTimeSplit_;

	public const int COMPARA_OVER_UP = 0;

	public const int COMPARA_OVER = 1;

	public const int COMPARA_UNDER = 2;

	public const int COMPARA_LESS = 3;

	public const int COMPARA_EQUAL = 4;

	public const int COMPARA_NOT_EQUAL = 5;

	public const int COL_RND = 0;

	public const int COL_ADD = 1;

	public const int COL_SUB = 2;

	public const int COL_MUL = 3;

	public const int COL_DIV = 4;

	public const int COL_MOD = 5;

	public const sbyte DIR_UP = 0;

	public const sbyte DIR_RIGHT = 1;

	public const sbyte DIR_DOWN = 2;

	public const sbyte DIR_LEFT = 3;

	public static readonly int[][] DIR_LIST;

	public static readonly string[] DIR_STR;

	public const sbyte DIR_EX_RIGHT_UP = 0;

	public const sbyte DIR_EX_RIGHT_DOWN = 1;

	public const sbyte DIR_EX_LEFT_DOWN = 2;

	public const sbyte DIR_EX_LEFT_UP = 3;

	public static int[][] DIR_EX_LIST;

	private static readonly int[] sin_angle;

	private static JRandom random;

	private static int[] clipAreaTmp_;

	private static int[] getGradationColorTmp_;

	private static int[] ancPos_;

	private static int[] anchor_tmp;

	private static long nextTime_;

	private static int fpsCount_;

	private static int skipFps_;

	private static int fpsAveFocus_;

	private static int[] fpsAve_;

	private static bool frameSkip_;

	private static int aveFps_;

	private static int frameSkipCount_;

	private static int[] frameSkipList_;

	public static void Setup(AppData apdat)
	{
	}

	public static List<T> Sort<T>(bool upsort, List<T> list, SortJudge judge)
	{
		return null;
	}

	public static void AddLifeImage(string folder, ResourceManager res)
	{
	}

	public static void AllUnuseImage()
	{
	}

	public static void StartCalTime()
	{
	}

	public static void CheckCalTime()
	{
	}

	public static void OpenNotesPage(FormBase form)
	{
	}

	public static string GetApplicationName()
	{
		return null;
	}

	public static string GetNotesUrl()
	{
		return null;
	}

	public static string GetFaqUrl()
	{
		return null;
	}

	public static void SetHost(string host)
	{
	}

	public static byte[] ConnectPHP(string cgi)
	{
		return null;
	}

	public static void SetFontSize(Graphics g, Font f, int size)
	{
	}

	public static string GetYesNoStr(sbyte flag)
	{
		return null;
	}

	public static int TagStringWidth(Graphics g, string value)
	{
		return 0;
	}

	public static int TagStringWidth(Graphics g, string value, string args)
	{
		return 0;
	}

	public static string GetEraseTagStr(string value, string args)
	{
		return null;
	}

	public static int DrawTagString(Graphics g, string s, int x, int y, int color, int anchor)
	{
		return 0;
	}

	public static int[] GetTimeSplit(long time)
	{
		return null;
	}

	public static string GetTimeStr(long time)
	{
		return null;
	}

	public static string GetRealTimeStr(long time)
	{
		return null;
	}

	public static bool Comp(long num1, int sign, long num2)
	{
		return false;
	}

	public static int Col(int ope, int original, int value)
	{
		return 0;
	}

	public static string GetDIRString(int dir)
	{
		return null;
	}

	public static int Pow(int loop, int value)
	{
		return 0;
	}

	public static void Gc()
	{
	}

	public static int Bezier(long x1, long x2, long x3, int t)
	{
		return 0;
	}

	public static int Easing2(int v0, int v1, int length, int frame, int edging)
	{
		return 0;
	}

	public static bool CheckHitPointRect2(int x, int y, int rcx, int rcy, int rcw, int rch)
	{
		return false;
	}

	public static void ShowDialog(string str)
	{
	}

	public static void Log(object obj)
	{
	}

	public static void Log(long val)
	{
	}

	public static void Log()
	{
	}

	public static void Log(string str)
	{
	}

	public static sbyte GetDir(int x, int y)
	{
		return 0;
	}

	public static bool BitCheck(long value, long bit)
	{
		return false;
	}

	public static int BitON(int value, int bit)
	{
		return 0;
	}

	public static int BitOFF(int value, int bit)
	{
		return 0;
	}

	public static int GetPageMax(int size, int onePageMax)
	{
		return 0;
	}

	public static int GetRatioValue(int value, int minRatio, int maxRatio)
	{
		return 0;
	}

	public static int GetRatio(double now, double max)
	{
		return 0;
	}

	public static int GetRatio(long now, long max)
	{
		return 0;
	}

	public static int GetRatio(double now, double max, int range)
	{
		return 0;
	}

	public static int GetRatio(long now, long max, int range)
	{
		return 0;
	}

	public static int GetNumWidth(long num)
	{
		return 0;
	}

	public static long Length(long x1, long y1, long x2, long y2)
	{
		return 0L;
	}

	public static float Length(float x1, float y1, float x2, float y2)
	{
		return 0f;
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public static int[] GetCopyIntArray(int[] ary)
	{
		return null;
	}

	public static float Sin(int angle)
	{
		return 0f;
	}

	public static float Cos(int angle)
	{
		return 0f;
	}

	private static int GetRand(int range)
	{
		return 0;
	}

	public static int Random(int range)
	{
		return 0;
	}

	public static int GetRand(int range1, int range2)
	{
		return 0;
	}

	public static int[] GetRandTable(int max)
	{
		return null;
	}

	public static int[] GetRandTable(int min, int max)
	{
		return null;
	}

	public static bool CheckLength(object[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(int[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(short[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(byte[] ary, int index)
	{
		return false;
	}

	public static bool CheckLength(byte[][] ary, int ix, int iy)
	{
		return false;
	}

	public static bool CheckLength(Vector ary, int index)
	{
		return false;
	}

	public static bool CheckLength(object[][] ary, int ix, int iy)
	{
		return false;
	}

	public static void DrawStringBold(Graphics g, string text, float x, float y, int anchor, int[] color)
	{
	}

	public static void DrawAnchorSeb(Graphics g, ResourceManager res, int x, int y, int seb, int anchor)
	{
	}

	public static void DrawAnchorSeb(Graphics g, ResourceManager res, int x, int y, int seb, int frame, int anchor)
	{
	}

	public static void DrawAnchorSeb(Graphics g, ResourceManager res, int x, int y, int seb, int frame, int layer, int anchor)
	{
	}

	public static void DrawBox(Graphics g, int x, int y, int w, int h, int[] color)
	{
	}

	public static void DrawBox(Graphics g, int x, int y, int w, int h, int[] color, int shadow)
	{
	}

	public static void DrawLine(Graphics g, float x1, float y1, float x2, float y2)
	{
	}

	public static void DrawSlashShining(Graphics g, ResourceManager res, int x, int y, int seb, int frame, int shineW, int moveX)
	{
	}

	public static void DrawSlashShiningImg(Graphics g, Image img, int x, int y, int u, int v, int w, int h, int shineW, int moveX)
	{
	}

	public static void DrawScaleSeb(Graphics g, ResourceManager res, float x, float y, int seb, int frame, float scale)
	{
	}

	public static void DrawScaleSeb(Graphics g, ResourceManager res, float x, float y, int seb, int frame, float scaleW, float scaleH)
	{
	}

	public static void DrawScaleSeb(Graphics g, ResourceManager res, float x, float y, int seb, int frame, int layer, float scaleW, float scaleH)
	{
	}

	public static void DrawCenterSeb(Graphics g, ResourceManager res, int x, int y, int w, int h, int seb, int frame)
	{
	}

	public static int[] ClipArea(Graphics g, int x, int y, int w, int h)
	{
		return null;
	}

	public static int[] ClipArea(int clipX, int clipY, int clipW, int clipH, int x, int y, int w, int h)
	{
		return null;
	}

	public static void SetAlpha(Graphics g, int alpha)
	{
	}

	public static void SetHalfDarkAlpha(Graphics g)
	{
	}

	public static void ClearAlpha(Graphics g)
	{
	}

	public static void SetCenterOrigin(Graphics g)
	{
	}

	public static void SetCenterOrigin(Graphics g, int width, int height)
	{
	}

	public static void FillGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static void FillGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step, int maxRatio)
	{
	}

	public static void FillGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step, int maxRatio, bool reverse)
	{
	}

	public static void FillCenterGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static void FillCenterGradationRectV(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step, int maxRatio)
	{
	}

	public static void FillGradationRectU(Graphics g, int x, int y, int w, int h, int startColor, int endColor, int step)
	{
	}

	public static int[] GetGradationColor(int startColor, int endColor, int ratio)
	{
		return null;
	}

	public static void DrawBrokenLine(Graphics g, int x, int y, int w, int step)
	{
	}

	public static int GetColorOfRGB(int r, int g, int b)
	{
		return 0;
	}

	public static void FillAlpha(Graphics g, bool force, int color, int x, int y, int w, int h, int alpha)
	{
	}

	public static void FillAlpha(Graphics g, int color, int x, int y, int w, int h)
	{
	}

	public static void FillAlpha(Graphics g, int color, int x, int y, int w, int h, int alpha)
	{
	}

	public static void FillAlpha(Graphics g, bool force, int color, int x, int y, int w, int h)
	{
	}

	public static void DrawMater(Graphics g, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawMater(Graphics g, ResourceManager res, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawMaterReverse(Graphics g, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawMaterReverse(Graphics g, ResourceManager res, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawMaterV(Graphics g, ResourceManager res, int sebID, int x, int y, int ratio)
	{
	}

	public static void DrawNumAnime(Graphics g, long value, int x, int y, int anchor, int seb)
	{
	}

	public static void DrawNumAnime(Graphics g, long value, int x, int y, int anchor, int seb, int signFrame)
	{
	}

	public static void DrawNumAnime(Graphics g, long value, int x, int y, int anchor, int seb, int signFrame, int[] table, int frame, int interval)
	{
	}

	public static void DrawSignNum(Graphics g, long value, int x, int y, int anchor, int seb, int signFrame)
	{
	}

	public static void DrawWide(Graphics g, ResourceManager res, int seb, int x, int y, int width)
	{
	}

	public static void DrawWide(Graphics g, ResourceManager res, int seb, int x, int y, int width, int anchor)
	{
	}

	public static void DrawRepeat(Graphics g, ResourceManager res, int seb, int x, int y, int w)
	{
	}

	public static void DrawRepeat(Graphics g, Image[] img, Seb seb, int x, int y, int imgOff, int imgH, int cenW)
	{
	}

	public static int[] FillString(Graphics g, string s, int fontColor, int backColor, int x, int y, int anchor)
	{
		return null;
	}

	public static int[] GetAnchorPos(int x, int y, int objW, int objH, int anchor)
	{
		return null;
	}

	public static int[] GetAnchorPos(int object_w, int object_h, int offSet_x, int offSet_y, int drawArea_w, int drawArea_h, int anchor)
	{
		return null;
	}

	public static void SetOffsetPos(Graphics g, int x, int y)
	{
	}

	public static void DrawGradationBox(Graphics g, int x, int y, int w, int h, int borderColor1, int borderColor2, int startColor, int endColor, int step)
	{
	}

	public static void DrawString2(Graphics g, string text, int x, int y, int anchor, int lineSpace)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2, int size)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2, int ofx, int ofy)
	{
	}

	public static void FillCheck(Graphics g, int x, int y, int w, int h, int color1, int color2, int ofx, int ofy, int size)
	{
	}

	public static void FillCross(Graphics g, int x, int y, int w, int h, int lineColor, int startColor, int endColor)
	{
	}

	public static void DrawMoveBack(Graphics g, int x, int y, int w, int h, ResourceManager res, int seb, int frame, int sx, int sy)
	{
	}

	public static void SetGraphicsColor(Graphics g, int color)
	{
	}

	public static void WriteIntArray(OutputStream os, int[] ary)
	{
	}

	public static void WriteExIntArray(OutputStream os, ExInt[] ary)
	{
	}

	public static int[] ReadIntArray(InputStream var_in)
	{
		return null;
	}

	public static ExInt[] ReadExIntArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteIntDoubleArray(OutputStream var_out, int[][] array)
	{
	}

	public static int[][] ReadIntDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteLongArray(OutputStream var_out, long[] ary)
	{
	}

	public static void WriteExLongArray(OutputStream var_out, ExLong[] ary)
	{
	}

	public static long[] ReadLongArray(InputStream var_in)
	{
		return null;
	}

	public static ExLong[] ReadExLongArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteLongDoubleArray(OutputStream var_out, long[][] ary)
	{
	}

	public static long[][] ReadLongDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteByteArray(OutputStream os, byte[] ary)
	{
	}

	public static byte[] ReadByteArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteByteDoubleArray(OutputStream os, byte[][] ary)
	{
	}

	public static byte[][] ReadByteDoubleArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteShortArray(OutputStream os, short[] ary)
	{
	}

	public static short[] ReadShortArray(InputStream var_in)
	{
		return null;
	}

	public static void WriteIntArrayLength(OutputStream os, int[] ary)
	{
	}

	public static int[] ReadIntArrayLength(InputStream var_in, int[] def)
	{
		return null;
	}

	public static string ConvBlockWord(string str)
	{
		return null;
	}

	public static void InitFpsBoost()
	{
	}

	public static int GetFpsSkipNum()
	{
		return 0;
	}

	public static bool CheckFpsBoost()
	{
		return false;
	}
}
