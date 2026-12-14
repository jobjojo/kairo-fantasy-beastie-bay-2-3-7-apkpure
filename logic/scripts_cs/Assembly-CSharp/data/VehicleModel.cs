using kairo.unity.ui;

namespace data;

public class VehicleModel : BaseData
{
	public const int MOVE_TYPE_SEA = 0;

	public const int MOVE_TYPE_ROAD = 1;

	public const int MOVE_TYPE_RAILROAD = 2;

	public const int MOVE_TYPE_SKY = 3;

	public const int TYPE_SHIP = 0;

	public const int TYPE_CAR = 1;

	public const int TYPE_TRAIN = 2;

	public const int TYPE_HELI = 3;

	public const int TYPE_BALLOON = 4;

	public const int TYPE_KAIROMAN = 5;

	public const int ANGLE_UP = 0;

	public const int ANGLE_RIGHT = 1;

	public const int ANGLE_DOWN = 2;

	public const int ANGLE_LEFT = 3;

	public static readonly int[][] angle;

	public string name_;

	public int moveType_;

	public int lv_;

	public int vehicleType_;

	public int seb_;

	public static VehicleModel UnPack(string dat)
	{
		return null;
	}

	public void DrawMap(Graphics g, int x, int y, int height, int frame, int dir)
	{
	}

	public void DrawMap(Graphics g, int x, int y, int height, int frame, int dir, int layer)
	{
	}

	public void DrawMain(Graphics g, int x, int y, int height, int frame, int dir)
	{
	}

	public void DrawMain(Graphics g, int x, int y, int height, int frame, int dir, int opt)
	{
	}

	public int GetPortType()
	{
		return 0;
	}
}
