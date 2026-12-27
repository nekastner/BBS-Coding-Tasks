using ConsoleInput;

namespace LoyaltyBonus;

public class YearsOfServiceInput : NumberInput<YearsOfServiceInput, int>, INumberInput<int>
{
	public static string Sign => "Length of employment";
	public static string? Unit => "years";
	public static int Min => 0;
	public static int Max => 70;
}
