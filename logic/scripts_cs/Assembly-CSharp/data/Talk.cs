namespace data;

public class Talk : BaseData
{
	public const sbyte TALK_DEFAULT = -99;

	public const sbyte TYPE_OPERATOR = 0;

	public const sbyte TYPE_HERO = 1;

	public const sbyte TYPE_CHINPAN = 2;

	public const sbyte TYPE_CLIENT = 3;

	public const sbyte TYPE_CHARACTER = 4;

	public const sbyte TYPE_ENEMY = 5;

	public const sbyte TYPE_RESIDENT_ENEMY = 6;

	public const sbyte TYPE_WAIRO = 7;

	public const string operatorName = "北上川ひつじ";

	public const string chinpanName = "ﾁﾝﾊﾟﾝ少年";

	public int[] charIndex_;

	public string txt_;

	public static Talk UnPack(string s)
	{
		return null;
	}

	public int GetTalkType()
	{
		return 0;
	}
}
