using ConsoleInput;

namespace BodyMassIndex;

public class HeightInput : NumberInput<HeightInput, double>, INumberInput<double>
{
	public static string Sign => "Height";
	public static string? Unit => "m";
	public static double Min => 0.5;
	public static double Max => 2;
}

public class WeightInput : NumberInput<WeightInput, double>, INumberInput<double>
{
	public static string Sign => "Weight";
	public static string? Unit => "kg";
	public static double Min => 2;
	public static double Max => 700;
}
