using ConsoleInput;

namespace BodyMassIndex;

internal static class Program
{
	private static void Main()
	{
		double heightInMeters = HeightInput.ReadFromUser();
		double weight = WeightInput.ReadFromUser();

		double bodyMassIndex = BodyMassIndexCalc.CalcBodyMassIndex(heightInMeters, weight);
		string weightCategory = BodyMassIndexCalc.GetWeightCategory(bodyMassIndex);

		Console.WriteLine(string.Create(CultureInfos.German,
					$"BMI: {bodyMassIndex:F2} ({weightCategory})"));
	}
}
