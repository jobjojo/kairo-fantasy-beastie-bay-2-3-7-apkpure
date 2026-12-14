using java.lang;
using kairo.unity.ad;
using kairo.unity.system.lineup.ui;

namespace system.lineup;

public class MyLineup : LineupManager
{
	private InterstitialAd interstitial_;

	private JThread th_;

	internal MyLineup()
	{
	}

	public new static MyLineup GetInstance()
	{
		return null;
	}

	public void Start()
	{
	}
}
