using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace data;

public class SkillEffect
{
	private static AppData apdat_;

	public int[][] scriptData_;

	public float x_;

	public float y_;

	public float z_;

	public bool hitTiming_;

	public int hitType_;

	public int hitIndex_;

	public int userType_;

	public int userIndex_;

	public int userSkillID_;

	public float userX_;

	public float userY_;

	public float userZ_;

	public const int SCRDATA_SEB = 0;

	public const int SCRDATA_WAIT = 1;

	public const int SCRDATA_SEB_STOP_MOVE = 2;

	public const int SCRDATA_FLASH = 3;

	public const int SCRDATA_SEB_MOVE = 4;

	public const int SCRDATA_BEZIER = 5;

	private Vector script_;

	private Vector effect_;

	private const int SCR_SEB = 0;

	private const int SCR_WAIT = 1;

	private const int SCR_SEB_STOP_MOVE = 2;

	private const int SCR_FLASH = 3;

	private const int SCR_SEB_MOVE = 4;

	private const int SCR_BEZIER = 5;

	private const int EFF_TYPE_SEB = 0;

	private const int EFF_TYPE_STOP_MOVE = 1;

	private const int EFF_TYPE_SEB_MOVE = 2;

	private const int EFF_TYPE_BEZIER = 3;

	public static SkillEffect UnPack(string s)
	{
		return null;
	}

	public SkillEffect GetCopy()
	{
		return null;
	}

	public void SetTarget(int type, int index, float x, float y, float z)
	{
	}

	public void SetUserInfo(int type, int index, int skillID, float x, float y, float z)
	{
	}

	public void PushScript()
	{
	}

	public void AddCommandSeb(int seb, int x, int y)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandSebStopMove(int seb, int sebFrame, int moveFrame, int startX, int startY, int endX, int endY)
	{
	}

	public void AddCommandFlash()
	{
	}

	public void AddCommandSebMove(int seb, int moveFrame, int startX, int startY, int endX, int endY)
	{
	}

	public void AddCommandBezier(int seb, int moveFrame, int startX, int startY, int powX, int powY, int endX, int endY)
	{
	}

	public void InsertCommandWait(int wait)
	{
	}

	private bool Script()
	{
		return false;
	}

	public bool Updata()
	{
		return false;
	}

	public void AddEffectSeb(int seb, int x, int y)
	{
	}

	public void AddEffectStopMove(int seb, int sebFrame, int moveFrame, int startX, int startY, int endX, int endY)
	{
	}

	public void AddEffectSebMove(int seb, int moveFrame, int startX, int startY, int endX, int endY)
	{
	}

	public void AddEffectBezier(int seb, int moveFrame, int startX, int startY, int powX, int powY, int endX, int endY)
	{
	}

	private void UpdataEffect()
	{
	}

	public void DrawEffect(Graphics g)
	{
	}

	public void DrawEffect(Graphics g, int ofx, int ofy)
	{
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream stream)
	{
	}
}
