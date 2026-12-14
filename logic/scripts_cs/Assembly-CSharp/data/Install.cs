using ext.util;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;

namespace data;

public class Install : BaseData
{
	public ExInt getNum_;

	public int gid_;

	public sbyte free_;

	private string[] appName_;

	private string[] appID_;

	public ExLong getTime_;

	public sbyte new_;

	public sbyte newDelete_;

	public sbyte isInstall_;

	public Image icon_;

	public void DataLoad(StringArrayStream sa)
	{
	}

	public bool IsCurrentLanguageApp()
	{
		return false;
	}

	public string GetAppID()
	{
		return null;
	}

	public string GetAppName()
	{
		return null;
	}

	public void LoadIcon(JarInflater jar)
	{
	}

	public bool IsGet()
	{
		return false;
	}

	public bool IsAddBonus()
	{
		return false;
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
}
