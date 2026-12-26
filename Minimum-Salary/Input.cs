using ConsoleInput;

namespace MinimumSalary;

public class YearsOfServiceInput : NumberInput<YearsOfServiceInput, int>, INumberInput<int>
{
	public static string Sign => "Previous service time";
	public static string? Unit => "years";
	public static int Min => 0;
	public static int Max => 70;
}
