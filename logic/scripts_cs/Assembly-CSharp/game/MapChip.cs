using data;
using java.io;
using kairo.unity.ui;
using main;

namespace game;

public class MapChip
{
	private static AppData apdat_;

	private short address_;

	private int modelId_;

	public int frame_;

	public sbyte height_;

	public int areaID_;

	public sbyte areaParent_;

	public Building building_;

	public const int NROUTE_DFS = 0;

	public const int NROUTE_DIJKSTRA = 1;

	public const int NROUTE_END = 2;

	public short[][] neighborRouteCost_;

	public byte[] angleSea_;

	public sbyte hide_;

	public MapChip()
	{
	}

	public MapChip(Map map, int xi, int yi)
	{
	}

	public void UnPack(string dat, bool createBuild)
	{
	}

	public void Draw(Graphics g, int ofX, int ofY, sbyte unLock)
	{
	}

	public void Build(int modelID)
	{
	}

	public void Destruct(Map map, int modelID, bool buildRoad)
	{
	}

	public void _initParam(bool createBuild, int modelID, sbyte build)
	{
	}

	public ChipModel GetModel()
	{
		return null;
	}

	public int GetModelID()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public int GetFrame()
	{
		return 0;
	}

	public void SetFrame(int frame)
	{
	}

	public void InitSetFrame(int frame)
	{
	}

	public Area GetArea()
	{
		return null;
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

	public int GetDrawHeightY()
	{
		return 0;
	}

	public string GetName()
	{
		return null;
	}

	public bool IsBeach()
	{
		return false;
	}

	public bool IsSelectChip()
	{
		return false;
	}

	public bool CheckSearchEnd()
	{
		return false;
	}

	public void UpdateNeighborRouteCost(Map map)
	{
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream var_in)
	{
	}

	public bool CheckBuild(ChipModel m)
	{
		return false;
	}

	public bool CheckReplace(ChipModel m)
	{
		return false;
	}
}
