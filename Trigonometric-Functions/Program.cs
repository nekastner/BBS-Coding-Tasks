using ConsoleInput;

namespace TrigonometricFunctions;

internal static class Program
{
	private static void Main()
	{
		Console.WriteLine("1: Cosine");
		Console.WriteLine("2: Sine");
		Console.WriteLine("3: Tangent");

		int selectedFunction = MenuInput.ReadFromUser();
		double angleInDegrees = AngleInput.ReadFromUser();

		double result = selectedFunction switch
		{
			1 => double.CosDegrees(angleInDegrees),
			2 => double.SinDegrees(angleInDegrees),
			_ => double.TanDegrees(angleInDegrees)
		};

		Console.WriteLine(double.IsInfinity(result)
				? "Result: undefined"
				: string.Create(CultureInfos.German, $"Result: {result:F4}"));
	}
}
