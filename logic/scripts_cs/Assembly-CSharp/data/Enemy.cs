using java.io;
using java.util;
using kairo.unity.ui;

namespace data;

public class Enemy : BaseData
{
	public static bool scaleDraw_;

	private const int DRAW_W = 80;

	private const int DRAW_H = 60;

	public const int ATTRIBUTE_NONE = 0;

	public const int ATTRIBUTE_FLAME = 1;

	public const int ATTRIBUTE_WATER = 2;

	public const int ATTRIBUTE_WIND = 3;

	public const int ATTRIBUTE_STONE = 4;

	public const int ATTRIBUTE_THUNDER = 5;

	public static string[] attributeStrList_;

	public string name_;

	public sbyte firstFriend_;

	public int imgID_;

	public int size_;

	public int attribute_;

	public int captureRatio_;

	public int exp_;

	private int defWise_;

	public const int RACIAL_WISE_ADD = 2;

	public const int PARAM_WISE = -1;

	public const int PARAM_HP_MAX = 0;

	public const int PARAM_HP_LIMIT = 1;

	public const int PARAM_MP_MAX = 2;

	public const int PARAM_MP_LIMIT = 3;

	public const int PARAM_ATK_MAX = 4;

	public const int PARAM_ATK_LIMIT = 5;

	public const int PARAM_DEF_MAX = 6;

	public const int PARAM_DEF_LIMIT = 7;

	public const int PARAM_SPD_MAX = 8;

	public const int PARAM_SPD_LIMIT = 9;

	public const int PARAM_WORK_MAX = 10;

	public const int PARAM_WORK_LIMIT = 11;

	public const int PARAM_WORK_HP_MAX = 12;

	public const int PARAM_WORK_HP_LIMIT = 13;

	public static int PARAM_END;

	private int[] defParam_;

	public string explain_;

	public string criticalWord_;

	public string deadWord_;

	public int[][] casket_;

	public int skillType_;

	public sbyte AIType_;

	public int[] auraDef_;

	public int boxID_;

	public sbyte work_;

	private sbyte forceID_;

	public int Lv_;

	public int personality_;

	public const int RACIAL_MAX_LV = 5;

	public int racialLv_;

	private int addWise_;

	private int[] addParam_;

	public int battleHP_;

	public int battleMP_;

	public int battleAura_;

	public int equipMax_;

	private Vector equip_;

	private Vector skill_;

	public int captureIsland_;

	public int captureArea_;

	public int lastFindIsland_;

	public int lastFindArea_;

	public int lastFindLv_;

	public int lastFindRacialLv_;

	public sbyte otherFind_;

	public sbyte isCapture_;

	public short downMaxLv_;

	private int[] originParam;

	public const int EQUIP_MAX = 5;

	public const int LV_MAX = 99;

	public int workSeb_;

	public int workFrame_;

	public int workFlash_;

	public int workExp_;

	public int battleGetExp_;

	public sbyte friend_;

	public sbyte battleAI_;

	public int growStart_;

	public int growEnd_;

	public const int NAME_HP = 0;

	public const int NAME_MP = 1;

	public const int NAME_ATK = 2;

	public const int NAME_DEF = 3;

	public const int NAME_SPD = 4;

	public const int NAME_WISE = 5;

	public const int NAME_WORK = 6;

	public const int NAME_LV = 7;

	public const int SIZE_S = 0;

	public const int SIZE_M = 1;

	public const int SIZE_L = 2;

	private static int[][] shadowSp_;

	public const int EQUIP_ERR_NO = 0;

	public const int EQUIP_ERR_NULL = 1;

	public const int EQUIP_ERR_WEPON_OVER = 2;

	public const int EQUIP_ERR_SLOT_OVER = 3;

	private int[] HIT_DEF_EFFECT;

	public static readonly string[] combiAttributeList_;

	private int[] colorTable_;

	public const int SKILL_ID = 0;

	public const int SKILL_EQUIP = 1;

	public const int PARAM_RANK_EXP = 0;

	public const int PARAM_RANK_HP = 1;

	public const int PARAM_RANK_MP = 2;

	public const int PARAM_RANK_ATK = 3;

	public const int PARAM_RANK_DEF = 4;

	public const int PARAM_RANK_SPD = 5;

	public const int PARAM_RANK_WORK = 6;

	private static readonly int[][] paramRankList_;

	public const int PERSONALITY_TYPE_NONE = 0;

	public const int PERSONALITY_TYPE_SPEEDY = 1;

	public const int PERSONALITY_TYPE_WORK = 2;

	public const int PERSONALITY_TYPE_DEFENCE = 3;

	public const int PERSONALITY_TYPE_WISE = 4;

	public const int PERSONALITY_TYPE_ATTACK = 5;

	public const int PERSONALITY_TYPE_EXP = 6;

	public static string[] personalityStr;

	public const int PERSONALITY_ADD_HP = 0;

	public const int PERSONALITY_ADD_MP = 1;

	public const int PERSONALITY_ADD_ATK = 2;

	public const int PERSONALITY_ADD_DEF = 3;

	public const int PERSONALITY_ADD_SPD = 4;

	public const int PERSONALITY_ADD_WORK = 5;

	public const int PERSONALITY_ADD_WISE = 6;

	public const int PERSONALITY_ADD_EXP = 7;

	public const int PERSONALITY_ADD_AURA = 8;

	public static string GetParamName(int type, bool _short)
	{
		return null;
	}

	public static string GetParamVeryShortName(int type)
	{
		return null;
	}

	public static Enemy UnPack(string s)
	{
		return null;
	}

	public override void NewGame()
	{
	}

	public override void Save(OutputStream os)
	{
	}

	public override void Load(InputStream var_in)
	{
	}

	public Enemy GetInitEnemy(int lv)
	{
		return null;
	}

	public int GetSizeHeight(bool scale)
	{
		return 0;
	}

	public static int GetSizeHeight(int size, bool scale)
	{
		return 0;
	}

	public void RemoveForce()
	{
	}

	public void SetForceID(int num)
	{
	}

	public int GetForceID()
	{
		return 0;
	}

	public bool IsDown()
	{
		return false;
	}

	public bool IsForce()
	{
		return false;
	}

	public bool IsDead()
	{
		return false;
	}

	public bool IsMainForce()
	{
		return false;
	}

	public static void ForceIDSort(Vector v)
	{
	}

	public void SetFlash(bool flash)
	{
	}

	public void DrawOpt(Graphics g, int x, int y, int height, int seb, int frame)
	{
	}

	public void Draw(Graphics g, int x, int y, int height)
	{
	}

	public void Draw(Graphics g, int x, int y, int height, int seb, int frame)
	{
	}

	public void Draw(Graphics g, int x, int y, int height, int seb, int frame, bool shadow, bool battle)
	{
	}

	public void Draw(Graphics g, int x, int y, int height, int seb, int frame, bool flash, bool shadow, bool battle)
	{
	}

	public void Draw(Graphics g, int x, int y, int height, int seb, int frame, bool flash, bool shadow, bool battle, bool opt)
	{
	}

	public void BoxSave(OutputStream os)
	{
	}

	public void BoxLoad(InputStream var_in)
	{
	}

	public void SetSeb(int seb)
	{
	}

	public void Frame()
	{
	}

	public void Reset()
	{
	}

	public bool IsLifeMax()
	{
		return false;
	}

	public int GetParam(int type)
	{
		return 0;
	}

	public int GetParam(int type, bool equip)
	{
		return 0;
	}

	public int[] GetParamPlane()
	{
		return null;
	}

	public void SetAddParam(int type, int val)
	{
	}

	public int GetAddParam(int type)
	{
		return 0;
	}

	public void AddParam(int type, int val)
	{
	}

	public static int GetRacialLv(int areaLv)
	{
		return 0;
	}

	public static int GetLvExp(int Lv)
	{
		return 0;
	}

	public int AddExp(int add)
	{
		return 0;
	}

	private int GetExpLv()
	{
		return 0;
	}

	public void ItemLvUp()
	{
	}

	public bool DojoLvup(int exp)
	{
		return false;
	}

	public void AdjustParam(int lv)
	{
	}

	public bool IsGrowUp()
	{
		return false;
	}

	public int CheckEquip(Equip equip)
	{
		return 0;
	}

	public int CheckEquip(Equip equip, int changeIndex)
	{
		return 0;
	}

	public int GetEquipSlot()
	{
		return 0;
	}

	public int GetEquipSlot(int changeIndex)
	{
		return 0;
	}

	public int GetEquipEmptySlot()
	{
		return 0;
	}

	public int GetEquipEmptySlot(int changeIndex)
	{
		return 0;
	}

	public Vector GetEquip()
	{
		return null;
	}

	public Equip GetEquip(int index)
	{
		return null;
	}

	public bool Equip(Equip equip)
	{
		return false;
	}

	public void RemoveEquip(int removeIndex)
	{
	}

	public void ChangeEquip(Equip newEquip, int changeIndex)
	{
	}

	public int GetHitEffectSkl()
	{
		return 0;
	}

	public int GetAttackAttribute()
	{
		return 0;
	}

	public int CheckAttribute(int giveAtt)
	{
		return 0;
	}

	public int SubAttackAttribute(int giveAtt)
	{
		return 0;
	}

	public void DrawFeature(Graphics g, int x, int y, int color, int limitWidth)
	{
	}

	public void DrawAttribute(Graphics g, int x, int y)
	{
	}

	public void Goodbay()
	{
	}

	public bool AddEquipSkill(Equip equip)
	{
		return false;
	}

	public bool AddSkill(Skill skill, bool find)
	{
		return false;
	}

	private bool _addSkill(Skill skill, bool find, int itemIndex)
	{
		return false;
	}

	public void ClearSkill()
	{
	}

	public Vector GetSkillIndex()
	{
		return null;
	}

	public bool CheckSkill(Skill targetSkill)
	{
		return false;
	}

	public bool IsFind()
	{
		return false;
	}

	public int GetParamRank(int type)
	{
		return 0;
	}

	public Enemy GetGachaEnemy(int lv, int racialLv)
	{
		return null;
	}

	public void LearnSkill(bool find)
	{
	}

	public void FindSkill()
	{
	}

	public string GetPersonalityStr()
	{
		return null;
	}

	public int GetPersonalityRatio(int type)
	{
		return 0;
	}

	public bool IsLvLimit()
	{
		return false;
	}

	public bool IsLvMax()
	{
		return false;
	}

	public bool ChekcLimit()
	{
		return false;
	}
}
