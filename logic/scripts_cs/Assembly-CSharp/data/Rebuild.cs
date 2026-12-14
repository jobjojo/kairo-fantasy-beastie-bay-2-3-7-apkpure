using game;
using java.io;

namespace data;

public class Rebuild : BaseData
{
	public int srcChip_;

	public int dstChip_;

	public int[] requirePoint_;

	public int[] requireChips_;

	public int[] useChar_;

	public const int USE_RESIDENT = 0;

	public const int USE_ENEMY = 1;

	public const int USE_CHINPAN = 2;

	public const int USE_PAMPUKIN = 3;

	public const int USE_WAIRO = 4;

	public const int USE_RESIDENT_ALL = 5;

	public const int USE_ENEMY_ALL = 6;

	public sbyte find_;

	public sbyte new_;

	public static Rebuild UnPack(string s)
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

	public bool CheckRebuild(Human human, Map map, MapChip chip, bool setEvent, int modelID)
	{
		return false;
	}
}
