using java.io;
using kairo.unity.ui;

namespace data;

public class Course : BaseData
{
	public string name_;

	public sbyte hide_;

	public int attribute_;

	public int searchBackImg_;

	public int searchBackMove_;

	public int searchLength_;

	public int surpriseEnemy_;

	public int[] eventNum_;

	public int[] eventInterval_;

	public int[][] fixEvent_;

	public int[][] randomEvent_;

	public int battleBack_;

	public int[][] battleGroup_;

	public int[][] battleExtGroup_;

	public int[][] getPoint_;

	public int[][] getCasket_;

	public int[][] getRock_;

	public int[][] getWood_;

	public int[][] getGrass_;

	public int areaIndex_;

	public int clearNum_;

	public int areaTmpLv_;

	public const int GET_EVENT_TYPE_POINT = 0;

	public const int GET_EVENT_TYPE_ITEM = 1;

	public const int GET_EVENT_TYPE_EQUIP = 2;

	public const int GET_EVENT_TYPE_BUILD = 3;

	public const int GET_EVENT_TYPE_MONEY = 4;

	public const int GET_EVENT_TYPE_ENEMY = 5;

	public const int GET_EVENT_TYPE_RESEARCH = 6;

	public const int BACK_MOVE_TYPE_GROUND = 0;

	public const int BACK_MOVE_TYPE_WATER = 1;

	private const int LENGTH = 480;

	public static Course UnPack(string s)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream stream)
	{
	}

	public ResourceManager LoadResource()
	{
		return null;
	}

	public int[] ChoiceEnemyGroupIndex()
	{
		return null;
	}

	public int GetLength()
	{
		return 0;
	}

	public float GetMoveSpeed()
	{
		return 0f;
	}

	public int[] GetRockInfo()
	{
		return null;
	}

	public int[] GetWoodInfo()
	{
		return null;
	}

	public int[] GetCasketInfo()
	{
		return null;
	}

	public int[] GetGrassInfo()
	{
		return null;
	}

	public int[] GetInfo(int[][] info)
	{
		return null;
	}

	public static int[] GetInfo(int[] dat)
	{
		return null;
	}

	public Area GetArea()
	{
		return null;
	}
}
