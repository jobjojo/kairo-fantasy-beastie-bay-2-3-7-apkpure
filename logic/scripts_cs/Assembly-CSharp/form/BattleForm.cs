using data;
using game;
using java.io;
using java.util;
using kairo.unity.graphics;
using kairo.unity.ui;

namespace form;

public class BattleForm : MyFormBase
{
	private int errFunc_;

	private int errLine_;

	public Course course_;

	public Group group_;

	private ResourceManager resFar_;

	private ResourceManager resGround_;

	private ResourceManager resLeft_;

	private ResourceManager resNear_;

	public ResourceManager resBattle_;

	public const int RESBATTLE_SELECT_POINT = 0;

	public const int RESBATTLE_SELECT_PLAYER = 1;

	public const int RESBATTLE_DAMAGE_BACK = 2;

	public const int RESBATTLE_AURA = 3;

	public const int RESBATTLE_MENU_ICON = 4;

	public const int RESBATTLE_IMG_YOHAKU = 4;

	public Vector[] force_;

	public Vector process_;

	public Vector playerAllForce_;

	public const int STATE_BATTLE_IN = 0;

	public const int STATE_FIRST_CHECK = 1;

	public const int STATE_MAIN_INPUT = 2;

	public const int STATE_ENEMY_THINK = 3;

	public const int STATE_ACT_DECIDE = 4;

	public const int STATE_ACTION = 5;

	public const int STATE_TURN_END = 6;

	public const int STATE_STATE_ERR_RETURN = 7;

	public const int STATE_WIN = 8;

	public const int STATE_LOSE = 9;

	public const int STATE_ESCAPE = 10;

	public const int STATE_FADE_OUT = 11;

	public const int STATE_BATTLE_END = 12;

	public int state_;

	private int processStep_;

	private int farPos_;

	private int groundPos_;

	private int nearPos_;

	private const int FAR_INIT_POS = 20;

	private const int NEAR_INIT_POS = 180;

	public const int BATTILE_IN_MAX = 40;

	private Vector telop_;

	public int loopFrame_;

	public int totalExp_;

	public const int FADE_NONE = -1;

	public const int FADE_IN = 0;

	public const int FADE_OUT = 1;

	private int fadeFrame_;

	private int fadeType_;

	private const int FADE_MAX_FRAME = 5;

	public bool autoBattle_;

	private bool drawRefreshCansel_;

	public const int END_STATE_LOSE = 0;

	public const int END_STATE_WIN = 1;

	public const int END_STATE_ESCAPE = 2;

	public int endState_;

	private static int[][] SoundList;

	private const int BGM_INTORO = 0;

	private const int BGM_MAIN = 1;

	private int[] sound_;

	private bool battleIntroBgm_;

	private Vector effect_;

	private Vector enemyNumbar_;

	public Offscreen imgGameScreen_;

	private int insertScriptIndex_;

	private Vector script_;

	public Vector command_;

	public Vector skillEffect_;

	private const int PLAYER_BASE_POS = 157;

	private const int ENEMY_BASE_POS = 115;

	private const int ENEMY_BASE_Z = 42;

	private const int SCALE_CHANGE_DEPTH = 10;

	public Vector captureBox_;

	private bool friend_;

	private const int FIRST_ACTION_STATE_NONE = 0;

	private const int FIRST_ACTION_STATE_PLAYER = 1;

	private const int FIRST_ACTION_STATE_ENEMY = 2;

	private int firstActionState_;

	public bool frameSkip_;

	public static int flash_;

	private int timeZone_;

	public bool initCansel_;

	public const int MINI_SCREEN_OFFSET = 25;

	private const int TOP_HEIGHT = 52;

	public const int BOTTOM_HEIGHT = 76;

	private const int SCR_BATTLE_IN = 0;

	private const int SCR_CHANGE_STATE = 1;

	private const int SCR_INPUT_COMMAND = 2;

	private const int SCR_ITEM_EFFECT = 3;

	private const int SCR_CHANGE_CHAR = 4;

	private const int SCR_WIN = 5;

	private const int SCR_FIRST_SURPRISE = 6;

	private const int SCR_FIRST_TALK = 7;

	private const int SCR_END_TALK = 8;

	private const int SCR_CHECK_END_SCRIPT = 9;

	private const int SPACE_H_MAX = 30;

	private int highSpeedArrow_;

	private int battleInCount_;

	private const int MaxFrameBattleIn = 15;

	private int[] battleIn_;

	public int battleInFrame_;

	private int stateErrReturnchar_;

	public const int EFFECT_DAMAGE_NUM = 0;

	public const int EFFECT_NORMAL_EFFECT = 1;

	public const int EFFECT_POP_ENEMY = 2;

	public const int EFFECT_GET_CASKET = 3;

	private const int TOFF = 1;

	private const int TOFF2 = 4;

	private static readonly int[] TJumpTable;

	private static readonly int[] TJumpTable2;

	private static readonly int[] damageTable;

	private const int TELOP_HEIGHT = 16;

	private const int TELOP_SPEED = 2;

	private bool telopBlinkFlag_;

	private bool drawCancel_;

	public const int ZTYPE_PLAYER = 0;

	public const int ZTYPE_ENEMY = 1;

	public const int ZTYPE_SKILL_EFFECT = 2;

	public const int ZTYPR_COMMAND_EFFECT = 3;

	public const int ZTYPE_FOOD_ITEM = 4;

	public const int ZTYPE_EFFECT = 5;

	private const int ZOBJ_TYPE = 0;

	private const int ZOBJ_ID = 1;

	private const int ZOBJ_DEPTH = 2;

	private const int ZOBJ_X = 3;

	private const int ZOBJ_Y = 4;

	private const int ZOBJ_SCALE = 5;

	private const int ZOBJ_OPT = 6;

	private const int ZOBJ_END = 7;

	private int[][] zObj_;

	private int zSize_;

	public const int STAGE_FADE_NONE = 0;

	public const int STAGE_FADE_IN = 1;

	public const int STAGE_FADE_OUT = 2;

	private int stageFadeMode_;

	private int stageFadeFrame_;

	public override string ToString()
	{
		return null;
	}

	public BattleForm()
		: base(0)
	{
	}

	private void GetLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private bool DynamicRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public override bool Init()
	{
		return false;
	}

	public void SetArea(Course course, Group group, int timeZone)
	{
	}

	public void ChangeState(int state)
	{
	}

	private void _init()
	{
	}

	public char GetEnemyNumbar(int ID)
	{
		return '\0';
	}

	public char GetEnemyNumChar(int type, int ID)
	{
		return '\0';
	}

	private bool Script()
	{
		return false;
	}

	private void AddCommandBattleIn()
	{
	}

	public void AddCommandChangeState(int state)
	{
	}

	private void AddCommandInputCommand()
	{
	}

	public void AddCommandItemEffect(int itemID, int target)
	{
	}

	public void AddCommandChangeChar()
	{
	}

	public void AddCommandWin()
	{
	}

	private void AddCommandFirstSurprise(int type)
	{
	}

	private void AddCommandFirstTalk()
	{
	}

	private void AddCommandEndTalk()
	{
	}

	private void AddCommandCheckEndScript(int itemID)
	{
	}

	private void AddCommand(int[] script)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public bool _updata()
	{
		return false;
	}

	private object[] CheckAutoCapture()
	{
		return null;
	}

	public void ReflectionParam()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	private bool IsSide()
	{
		return false;
	}

	private int GetSkySpace()
	{
		return 0;
	}

	private void DrawStage(Graphics g, int ofx, int ofy)
	{
	}

	public void DrawRepeat(Graphics g, ResourceManager res, int seb, int x, int y)
	{
	}

	public void DrawUpinfo(Graphics g)
	{
	}

	private int GetPosByCos(int maxFrame, int counter, int startPos, int endPos)
	{
		return 0;
	}

	private void drawBattleInSub(Graphics g, bool isOpen, int red, int green, int blue)
	{
	}

	public bool ProBattleIn()
	{
		return false;
	}

	public bool DrawBattleIn(Graphics g, int ofy)
	{
		return false;
	}

	private bool ProStateErrReturn()
	{
		return false;
	}

	private void DrawBottomInfo(Graphics g)
	{
	}

	public void AddEffDamageNum(int type, int point, sbyte critical, int x, int y)
	{
	}

	public void AddEffect(int seb, int x, int y, int z)
	{
	}

	public void AddEffectPopEnemy(int type, int modelID, int seb, int x, int y, int z)
	{
	}

	public void AddEffectGetCasket(int x, int y, int z, int wait)
	{
	}

	private void UpdataEffect()
	{
	}

	private void RegistZsortEffect(int ofx, int ofy)
	{
	}

	private void DrawEffect(Graphics g, int index, int ofx, int ofy)
	{
	}

	public int GetEffectNum(int type)
	{
		return 0;
	}

	public void DeleteTelop()
	{
	}

	public bool CheckTelop()
	{
		return false;
	}

	public void AddTelop(string str)
	{
	}

	private void UpdataTelop()
	{
	}

	public void DrawTelop(Graphics g)
	{
	}

	public void DrawTelop(Graphics g, int x, int y, int w, int h)
	{
	}

	public bool PushBattleCommand(BattleCommand command)
	{
		return false;
	}

	public bool PopBattleCommand()
	{
		return false;
	}

	private bool ExecuteCommand()
	{
		return false;
	}

	private bool DrawCommand(Graphics g, int ofx, int ofy)
	{
		return false;
	}

	public void SetAutoBattle()
	{
	}

	public void AddZObj(int type, int id, float depth, float x, float y)
	{
	}

	public void AddZObj(int type, int id, float depth, float x, float y, int opt)
	{
	}

	public void AddZObj(int type, int id, float depth, float x, float y, sbyte scale)
	{
	}

	public void AddZObj(int type, int id, float depth, float x, float y, sbyte scale, int opt)
	{
	}

	public void ClearZSortObjects()
	{
	}

	private void ZSort()
	{
	}

	private void DrawZSort(Graphics g)
	{
	}

	public bool ScaleCheck(int depth)
	{
		return false;
	}

	private void UpdataSkill()
	{
	}

	public void SetStageFade(int type)
	{
	}

	private void UpdataStageFade()
	{
	}

	private void DrawStageFade(Graphics g, int x, int y, int w, int h)
	{
	}

	private void LoadResource()
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public bool IsHighSpeed()
	{
		return false;
	}

	public void DrawAutoBattle(Graphics g, int x, int y, int w, int h)
	{
	}

	private void DrawAutoBattleStage(Graphics g, int ofx, int ofy)
	{
	}

	public bool IsExAutoBattle()
	{
		return false;
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream stream)
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
