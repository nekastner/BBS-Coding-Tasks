using ConsoleInput;

namespace BrakingDistance;

public class SpeedCountInput : NumberInput<SpeedCountInput, int>, INumberInput<int>
{
	public static string Sign => "Number of speeds";
	public static int Min => 1;
	public static int Max => 100;
}

public class SpeedInput : NumberInput<SpeedInput, double>, INumberInput<double>
{
	public static string Sign => "Speed";
	public static string? Unit => "km/h";
	public static double Min => 0;
	public static double Max => 500;
}
