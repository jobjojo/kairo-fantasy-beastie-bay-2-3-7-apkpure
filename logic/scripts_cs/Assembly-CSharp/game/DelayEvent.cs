using java.io;

namespace game;

public class DelayEvent
{
	public int eventID_;

	public int exeLine_;

	public sbyte active_;

	public int delayFrame_;

	public int charType_;

	public int charIndex_;

	public string repParam_;

	public DelayEvent()
	{
	}

	public DelayEvent(int eventID)
	{
	}

	public DelayEvent(int eventID, int charType, int charIndex, string repPara)
	{
	}

	private void _init(int eventID, int charType, int charIndex, string repPara)
	{
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream stream)
	{
	}
}
