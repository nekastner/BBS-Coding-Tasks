using ConsoleInput;

namespace BodyMassIndex;

internal static class Program
{
	private const double NormalWeightMin = 18.5;
	private const double OverweightMin = 25;

	private static void Main()
	{
		double heightInMeters = HeightInput.ReadFromUser();
		double weight = WeightInput.ReadFromUser();

		double bodyMassIndex = weight / (heightInMeters * heightInMeters);

		Console.WriteLine(string.Create(CultureInfos.German,
					$"BMI: {bodyMassIndex:F2} ({GetWeightCategory(bodyMassIndex)})"));
	}

	private static string GetWeightCategory(double bodyMassIndex) => bodyMassIndex switch
	{
		< NormalWeightMin => "Underweight",
		>= OverweightMin => "Overweight",
		_ => "Normal weight"
	};
}
