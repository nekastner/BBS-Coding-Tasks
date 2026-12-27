using ConsoleInput;

namespace TrigonometricFunctions;

public class MenuInput : NumberInput<MenuInput, int>, INumberInput<int>
{
	public static string Sign => "Function";
	public static int Min => 1;
	public static int Max => 3;
}

public class AngleInput : NumberInput<AngleInput, double>, INumberInput<double>
{
	public static string Sign => "Angle";
	public static string? Unit => "degrees";
	public static double Min => 0;
	public static double Max => 360;
}
