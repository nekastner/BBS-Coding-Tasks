using ConsoleInput;

namespace Windchill;

public class TemperatureInput : NumberInput<TemperatureInput, double>, INumberInput<double>
{
	public static string Sign => "T";
	public static string? Unit => "°C";
	public static double Min => -50;
	public static double Max => 10;
}

public class WindInput : NumberInput<WindInput, double>, INumberInput<double>
{
	public static string Sign => "v";
	public static string? Unit => "km/h";
	public static double Min => 4.8;
	public static double Max => 80;
}
