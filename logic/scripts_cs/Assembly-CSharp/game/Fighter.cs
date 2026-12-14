using data;
using form;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Fighter
{
	private int errFunc_;

	private int errLine_;

	public const int COMMAND_ATTACK = 0;

	public const int COMMAND_SKILL = 1;

	public const int COMMAND_DEFENCE = 2;

	public static readonly object[][] command_;

	private static AppData apdat_;

	public const int TYPE_PLAYER = 0;

	public const int TYPE_ENEMY = 1;

	public Enemy model_;

	public int type_;

	public float x_;

	public float y_;

	public float z_;

	public int motion_;

	public int overwriteMotion_;

	public int frame_;

	public sbyte hide_;

	public int actionAI_;

	public const int PARAM_HP = 0;

	public const int PARAM_MP = 1;

	public const int PARAM_ATK = 2;

	public const int PARAM_DEF = 3;

	public const int PARAM_SPD = 4;

	public const int PARAM_KNOW = 5;

	public const int PARAM_END = 6;

	public int[] paramNow_;

	public int[] paramMax_;

	private bool dead_;

	public bool itemUseActNone_;

	public bool actNoneDecide_;

	public bool poisonDamageCheck_;

	public int actionStep_;

	public const int BODY_STATE_POISON = 0;

	public const int BODY_STATE_SLEEP = 1;

	public const int BODY_STATE_PARALYSIS = 2;

	public const int BODY_STATE_CONFU = 3;

	private const int BODY_STATE_END = 4;

	public int[] bodyStateErrTime_;

	public Vector script_;

	public bool inputCommand_;

	public int mainCommand_;

	public int subCommand_;

	public int commandTarget_;

	public int inputFocusChar_;

	private Vector playerForce_;

	private Vector enemyForce_;

	public const int DAMAGE_NORMAL = 0;

	public const int DAMAGE_SKILL = 1;

	public const int DAMAGE_POISON = 2;

	public const int DAMAGE_CRITICAL = 3;

	public const int DAMAGE_GOOD_ATTRIBUTE = 4;

	public const int DAMAGE_BAD_ATTRIBUTE = 5;

	public const int AURA_VALUE_MAX = 100;

	public int auraValue_;

	public const int AURA_TIME = 3;

	public int auraTime_;

	public sbyte defence_;

	private const int ACTION_WAIT = 10;

	private int nameNum_;

	public int throwItemIndex_;

	public float throwItemX_;

	public float throwItemY_;

	public float throwItemZ_;

	public int throwItemEatRatio_;

	private int emotionBalloon_;

	private int captureRatio_;

	public int oldForceID_;

	public sbyte enterBattle_;

	public sbyte escapeFlag_;

	private sbyte weakWord_;

	private sbyte allHitFlag_;

	private BattleForm form_;

	public static int stateErrWaveFrame_;

	private static readonly int[] stateErrWaveTable_;

	private const int ADD_AURA_TYPE_DAMAGE = 0;

	private const int ADD_AURA_TYPE_ATTACK = 1;

	public const int ERR_ACT_TYPE_DEAD = 0;

	public const int ERR_ACT_TYPE_SLEEP = 1;

	public const int ERR_ACT_TYPE_PARALYSIS = 2;

	public const int ERR_ACT_TYPE_CONFU = 3;

	public const int ERR_ACT_TYPE_POISON = 4;

	private int insertScriptIndex_;

	private const int SCR_ATTACK = 0;

	private const int SCR_WAIT = 1;

	private const int SCR_DAMAGE = 2;

	private const int SCR_DEAD_CHECK = 3;

	private const int SCR_PLAY_MOTION = 4;

	private const int SCR_DEFENCE = 5;

	private const int SCR_START_AURA = 6;

	private const int SCR_DELETE_TELOP = 7;

	private const int SCR_HEAL = 8;

	private const int SCR_REVIVE = 9;

	private const int SCR_HEAL_MP = 10;

	private const int SCR_ANTI_STATE_ERR = 11;

	private const int SCR_CAPTURE = 12;

	private const int SCR_NOT_EAT = 13;

	private const int SCR_CAPUTRE_OK = 14;

	private const int SCR_MOVE_X = 15;

	private const int SCR_SKILL = 16;

	private const int SCR_STATE_ERR = 17;

	private const int SCR_STATE_UP = 18;

	private const int SCR_STATE_ALL_HEAL = 19;

	private const int SCR_AURA_UP = 20;

	private const int SCR_ENDWAIT = 21;

	private const int SCR_FADE_IN = 22;

	private const int SCR_EMOTION = 23;

	private const int SCR_MOTION_TO_MOTION = 24;

	private const int SCR_ENEMY_ESCAPE = 25;

	private const int SCR_WEAKNESS = 26;

	private const int SCR_DEAD_POP_ENEMY = 27;

	public const int ACTION_AI_ATTACK = 0;

	public const int ACTION_AI_DEFENCE = 1;

	public const int ACTION_AI_SKILL = 2;

	public const int ACTION_AI_TECHNICAL = 3;

	public const int ACTION_AI_HEAL = 4;

	public const int ACTION_ESCAPE = 5;

	public const int ACTION_AI_END = 6;

	private const int GET_SKILL_TYPE_ATTACK = 0;

	private const int GET_SKILL_TYPE_HEAL = 1;

	private const int GET_SKILL_TYPE_TECHNICAL = 2;

	private const int GET_SKILL_TYPE_PARAM_UP = 3;

	public override string ToString()
	{
		return null;
	}

	public Fighter()
	{
	}

	public Fighter(int type, Enemy model, int nameNum, BattleForm form)
	{
	}

	public void SetForce(Vector player, Vector enemy)
	{
	}

	public void Updata(int thisIndex, bool endWaitSkip)
	{
	}

	public void Draw(Graphics g, int ofx, int ofy, bool shadow)
	{
	}

	private void DrawHPMater(Graphics g, int x, int y, int now, int max, int type)
	{
	}

	public void DrawHPMater(Graphics g, int x, int y, int type)
	{
	}

	public bool IsAllAttack()
	{
		return false;
	}

	public bool BodyStateCheck(int state)
	{
		return false;
	}

	public bool BodyStateCheck(int[] state)
	{
		return false;
	}

	public bool IsAuraTime()
	{
		return false;
	}

	public bool StartAuraTime()
	{
		return false;
	}

	public void SubAuraTime()
	{
	}

	public void AddStartAuraTelop()
	{
	}

	public bool IsAuraMax()
	{
		return false;
	}

	public void AddAuraValue(int type)
	{
	}

	public int GetNowParam(int type)
	{
		return 0;
	}

	public void AddNowParam(int type, int val)
	{
	}

	public void SetNowParam(int type, int val)
	{
	}

	public int GetParamRatio(int type)
	{
		return 0;
	}

	public int GetMaxParam(int type)
	{
		return 0;
	}

	public bool IsDead()
	{
		return false;
	}

	public bool ActCheck()
	{
		return false;
	}

	public string GetActErrStr()
	{
		return null;
	}

	public string GetActErrStr(int type)
	{
		return null;
	}

	public string GetActErrReturnStr()
	{
		return null;
	}

	public string GetActErrReturnStr(int type)
	{
		return null;
	}

	public string GetName()
	{
		return null;
	}

	public string GetActErrAllName(bool _short)
	{
		return null;
	}

	public void Frame()
	{
	}

	public int[][] GetSprite()
	{
		return null;
	}

	public Seb GetSeb()
	{
		return null;
	}

	public int GetMotion()
	{
		return 0;
	}

	public void SetOverwriteMotion(int motion)
	{
	}

	public bool Action()
	{
		return false;
	}

	private void Script(int thisIndex, bool endWaitSkip)
	{
	}

	private string GetNotEffectStr()
	{
		return null;
	}

	public int GetDamage(Fighter target)
	{
		return 0;
	}

	public int GetDamage(Fighter target, int skillPow, int skillAttribute)
	{
		return 0;
	}

	private bool CriticalCheck()
	{
		return false;
	}

	public bool HitCheck(Fighter target)
	{
		return false;
	}

	public int GetExp()
	{
		return 0;
	}

	public void Dispose()
	{
	}

	private void AddCommandAttack(int targetType, int target)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandEndWait()
	{
	}

	public void AddCommandDamage(int damage, int damageType)
	{
	}

	private void AddCommandDeadCheck()
	{
	}

	public void AddCommandPlayMotion(int motion)
	{
	}

	public void AddCommandDefence()
	{
	}

	public void AddCommandStartAura()
	{
	}

	public void AddCommandDeleteTelop()
	{
	}

	public void AddCommandHeal(int point)
	{
	}

	public void AddCommandHealMP(int point)
	{
	}

	public void AddCommandRevive(int ratio)
	{
	}

	public void AddCommandAntiStateErr(int state)
	{
	}

	public void AddCommandCapture(int itemIndex, int scrType, int scrIndex)
	{
	}

	private void AddCommandNotEat(int itemIndex)
	{
	}

	private void AddCommandCaptureOk()
	{
	}

	public void AddCommandMoveX(int dest, int goalFrame)
	{
	}

	public void AddCommandSkill(int skillIndex, int target)
	{
	}

	public void AddCommandStateErr(int type, int time)
	{
	}

	public void AddCommandStateUp(int type, int val)
	{
	}

	public void AddCommandStateAllHeal()
	{
	}

	public void AddCommandAuraUp(int val)
	{
	}

	private void AddCommandFadeIn()
	{
	}

	public void AddCommandEmotion(int type, int time)
	{
	}

	public void AddCommandMotionToMotion(int before, int after)
	{
	}

	public void AddCommandEnemyEscape()
	{
	}

	public void AddCommandWeakness()
	{
	}

	public void AddCommandDeadPopEnemy()
	{
	}

	private void AddCommand(int[] script)
	{
	}

	private bool FoodEatCheck(Consumables item)
	{
		return false;
	}

	private bool CheckCapture(Consumables item)
	{
		return false;
	}

	public void SetActionAI(int targetType, Vector targetForce)
	{
	}

	private void SetAIRandomAttack(int targetType, Vector targetForce)
	{
	}

	private void SetAISkill(Vector v)
	{
	}

	private int GetRandomTarget(Vector force)
	{
		return 0;
	}

	private Vector GetSkillType(int type)
	{
		return null;
	}

	private bool ForceDeadCheck()
	{
		return false;
	}

	private Vector GetMyForce()
	{
		return null;
	}

	private int[] GetCasketInfo()
	{
		return null;
	}

	public void Save(OutputStream os)
	{
	}

	public void Load(InputStream stream, BattleForm form)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
