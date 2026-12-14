using data;
using form;
using java.util;
using kairo.unity.ui;
using main;
using surface;

namespace game;

public class BattleCommand
{
	private int errFunc_;

	private int errLine_;

	public const int PROC_INIT = 0;

	public const int PROC_UPDATA = 1;

	public const int PROC_DRAW = 2;

	public const int PROC_FINISH = 3;

	public int procMode_;

	private static AppData apdat_;

	private static Canvas canvas_;

	private BattleForm form_;

	private Vector[] force_;

	private Vector playerAllForce_;

	public const int TYPE_MAIN_COMMAND = 0;

	public const int TYPE_ITEM_SELECT = 1;

	public const int TYPE_INPUT = 2;

	public const int TYPE_ITEM_EFFECT = 3;

	public const int TYPE_CHANGE_CHAR = 4;

	public const int TYPE_WIN = 5;

	public const int TYPE_SKILL = 6;

	public int type_;

	public int processStep_;

	public int focus_;

	public int target_;

	public int select_;

	public int result_;

	public int focusX_;

	public int focusY_;

	private int page_;

	private int frame_;

	private int value1_;

	private Vector[] dVec_;

	private Vector vec_;

	private BattleCommand command_;

	public Consumables item_;

	private SubForm dialog_;

	private Fighter targetFighter_;

	public int oldStep_;

	private int draw_;

	private static readonly object[][] commandList_;

	public Vector commandEffect_;

	public Vector focusPoint_;

	private GameView view_;

	private const int MAIN_COMMAND_STEP_SELECT = 0;

	private const int COMMAND_ATTACK = 0;

	private const int COMMAND_CHANGE = 1;

	private const int COMMAND_ITEM = 2;

	private const int COMMAND_ESCAPE = 3;

	private int[] useCommand_;

	private const int ITEM_SELECT_STEP_MAIN_SELECT = 0;

	private const int ITEM_SELECT_STEP_SELECT_TARGET = 1;

	private const int ITEM_SELECT_STEP_NO_ITEM = 2;

	private const int ITEM_SELECT_NO_CAPTURE = 3;

	public int inputChar_;

	public int inputSelect_;

	public int inputSubSelect_;

	private const int INPUT_STATE_INIT = 0;

	private const int INPUT_STATE_CHECK = 1;

	private const int INPUT_STATE_ERR = 2;

	public const int INPUT_STATE_INPUT = 3;

	public const int INPUT_STATE_SELECT_ATTACK = 4;

	private const int INPUT_STATE_SELECT_SKILL = 5;

	private const int INPUT_STATE_SELECT_DEFENCE = 6;

	private const int INPUT_STATE_SELECT_AURA = 7;

	private const int ITEM_EFFECT_INIT = 0;

	private const int ITEM_EFFECT_CHECK_EFFECT = 1;

	private const int ITEM_EFFECT_TELOPCHECK = 2;

	private Vector itemEffetEnd_;

	private const int WIN_TELOP = 0;

	private const int WIN_WINDOW_OPEN = 1;

	private const int WIN_APPEAR_CHAR = 2;

	private const int WIN_ADD_EXP = 3;

	private const int WIN_LVUP_WINDOW_OPEN = 4;

	private const int WIN_LVUP_CHECK = 5;

	private const int WIN_LOOK_LV = 6;

	private bool blink_;

	private const int SKILL_STEP_SELECT = 0;

	private const int SKILL_STEP_NO_MP = 1;

	private const int SKILL_STEP_SELECT_TARGET = 2;

	private const int SKILL_STEP_INPUT_CHECK = 3;

	private const int SKILL_STEP_NO_SKILL = 4;

	private const int BOTTOM_LIST_CONSUMABLES = 0;

	private const int BOTTOM_LIST_SKILL = 1;

	public override string ToString()
	{
		return null;
	}

	private void AddFocus(int type, int index)
	{
	}

	public BattleCommand()
	{
	}

	public BattleCommand(int type)
	{
	}

	public void Init()
	{
	}

	public bool Updata()
	{
		return false;
	}

	public void Draw(Graphics g, int ofx, int ofy)
	{
	}

	private void InitMainCommand()
	{
	}

	private bool ProMainCommand()
	{
		return false;
	}

	private void DrawMainCommand(Graphics g, int ofx, int ofy)
	{
	}

	private void InitSelectItem()
	{
	}

	private bool ProSelectItem()
	{
		return false;
	}

	private void DrawSelectItem(Graphics g, int ofx, int ofy)
	{
	}

	private void InitInput()
	{
	}

	private bool ProInput()
	{
		return false;
	}

	private void DrawInput(Graphics g, int ofx, int ofy)
	{
	}

	private void InitItemEffect()
	{
	}

	private bool ProItemEffect()
	{
		return false;
	}

	private void DrawItemEffect(Graphics g, int ofx, int ofy)
	{
	}

	private void InitChangeChar()
	{
	}

	private bool ProChangeChar()
	{
		return false;
	}

	private void DrawChangeChar(Graphics g, int x, int y)
	{
	}

	private void InitWin()
	{
	}

	private bool ProWin()
	{
		return false;
	}

	private void DrawWin(Graphics g, int ofx, int ofy)
	{
	}

	private static BattleCommand CreateSkillCommand(Fighter f, int inputChar)
	{
		return null;
	}

	private void InitSkill()
	{
	}

	private bool ProSkill()
	{
		return false;
	}

	private void DrawSkill(Graphics g, int ofx, int ofy)
	{
	}

	private void DrawBottomList(Graphics g, int type, int ofx, int ofy)
	{
	}

	private void DrawBottomTarget(Graphics g, int type, bool targetAll, int ofx, int ofy, string explain)
	{
	}

	private void DrawLvInfo(Graphics g, int x, int y, int w, Fighter f)
	{
	}

	public void AddTouchLR(Graphics g, int x, int y, int w)
	{
	}

	public void Finish()
	{
	}

	public bool SetTouchValue(int type, int value)
	{
		return false;
	}

	private bool CheckTouchTarget(int value)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
