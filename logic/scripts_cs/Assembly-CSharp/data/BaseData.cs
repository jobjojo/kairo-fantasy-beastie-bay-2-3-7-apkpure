using java.io;
using main;

namespace data;

public class BaseData
{
	internal static AppData apdat_;

	public int id_;

	public int flag_;

	public bool read_;

	public int GetTiming()
	{
		return 0;
	}

	public virtual bool CheckTerm()
	{
		return false;
	}

	public bool CheckNotFind()
	{
		return false;
	}

	public virtual void NewGame()
	{
	}

	public virtual void Save(OutputStream os)
	{
	}

	public virtual void Load(InputStream stream)
	{
	}
}
