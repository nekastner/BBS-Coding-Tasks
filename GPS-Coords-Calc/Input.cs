using ConsoleInput;

namespace GpsCoordsCalc;

public class DecimalMinutesInput : NumberInput<DecimalMinutesInput, decimal>, INumberInput<decimal>
{
	public static string Sign => "Decimal minutes";
	public static decimal Min => 0;
	public static decimal Max => 60;
	public static bool IsMaxExclusive => true;
}
