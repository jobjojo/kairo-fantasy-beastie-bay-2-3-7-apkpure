namespace data;

public class Stage : BaseData
{
	public const int TYPE_GRASSLAND = 0;

	public const int TYPE_WATER_SIDE = 1;

	public const int TYPE_BEACH = 2;

	public const int TYPE_SNOW = 3;

	public const int TYPE_MARSH = 4;

	public const int TYPE_MOUNTAIN = 5;

	public const int TYPE_JUNGLE = 6;

	public const int TYPE_DESERT = 7;

	public const int TYPE_VOLCANO = 8;

	public const int TYPE_CAVE = 9;

	public const int TYPE_PIRATE = 10;

	public const int TYPE_COLOSSEUM = 11;

	public const int TYPE_SEA = 12;

	public const int TYPE_SKY = 13;

	public static readonly string[] typeName;

	public int farID_;

	public int groundID_;

	public int nearID_;

	public int leftID_;

	public int type_;

	public static Stage UnPack(string s)
	{
		return null;
	}

	public bool IsShadow()
	{
		return false;
	}
}
