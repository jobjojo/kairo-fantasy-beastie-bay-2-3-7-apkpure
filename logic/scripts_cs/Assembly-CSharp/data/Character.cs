using java.io;
using kairo.unity.ui;

namespace data;

public class Character : BaseData
{
	public const int IMG_HEAD = 0;

	public const int IMG_BODY = 1;

	public const int IMG_ACCIDENT = 2;

	public const int IMG_FIRE = 3;

	public const int IMG_FISHING = 4;

	public const int IMG_HATCHET = 5;

	public const int IMG_SHOVEL = 6;

	public const int IMG_BUILD = 7;

	public const int IMG_HARVEST = 8;

	public const int IMG_IMG_SICKLE = 9;

	public const int IMG_INSECT = 10;

	public const int IMG_WATER = 11;

	public const int IMG_SWIM_WALK = 12;

	public const int IMG_SLEEP = 13;

	public const int IMG_RAFT = 14;

	public const int IMG_EAT = 15;

	public const int IMG_CAUGHT = 16;

	public const int IMG_END = 17;

	public string name_;

	public int islandID_;

	public sbyte firstFind_;

	public int occupationID_;

	public int[] imgID_;

	public int workPowDef_;

	public int workPowMax_;

	private int workDef_;

	public int workMax_;

	public sbyte find_;

	public static Character UnPack(string dat)
	{
		return null;
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream stream)
	{
	}

	public override void NewGame()
	{
	}

	public void DrawOpt(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public void Draw(Graphics g, int x, int y, int seb)
	{
	}

	public void Draw(Graphics g, int x, int y, int seb, int frame)
	{
	}

	public void Draw(Graphics g, int x, int y, int seb, int frame, bool opt)
	{
	}

	public int GetWorkPow()
	{
		return 0;
	}

	public Island GetIsland()
	{
		return null;
	}
}
