using data;
using main;

namespace game;

public class WorldChip
{
	private static AppData apdat_;

	private short address_;

	public int modelId_;

	public sbyte height_;

	public int islandID_;

	public sbyte areaParent_;

	public int drawX_;

	public int drawY_;

	public int[] clip_;

	public WorldChip()
	{
	}

	public WorldChip(int xi, int yi)
	{
	}

	public int GetAX()
	{
		return 0;
	}

	public int GetAY()
	{
		return 0;
	}

	public int GetDrawX()
	{
		return 0;
	}

	public int GetDrawY()
	{
		return 0;
	}

	public void UnPack(string s)
	{
	}

	public WorldChipModel GetModel()
	{
		return null;
	}

	public Island GetIsland()
	{
		return null;
	}

	public bool IsSelect(bool seaCheck)
	{
		return false;
	}
}
