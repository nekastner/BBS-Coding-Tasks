using ConsoleInput;

namespace PremiumWage;

public class PieceCountInput : NumberInput<PieceCountInput, int>, INumberInput<int>
{
	public static string Sign => "Number of pieces";
	public static int Min => 0;
	public static int Max => 100_000;
}
