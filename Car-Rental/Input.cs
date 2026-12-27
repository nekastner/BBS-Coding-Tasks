using ConsoleInput;

namespace CarRental;

public class DrivenKilometersInput : NumberInput<DrivenKilometersInput, decimal>, INumberInput<decimal>
{
	public static string Sign => "Driven distance";
	public static string? Unit => "km";
	public static decimal Min => 0;
	public static decimal Max => 100_000;
}
