using java.io;

namespace data;

public class Group : BaseData
{
	public sbyte eventGroup_;

	public sbyte changeBgm_;

	public int[][] data_;

	private int groupLeader_;

	public int[][] talkEvent_;

	public int[][] endTalkEvent_;

	public sbyte exeEvent_;

	public static Group UnPack(string s)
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

	public int GetGroupLeader()
	{
		return 0;
	}
}
