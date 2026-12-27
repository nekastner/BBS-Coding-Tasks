namespace BodyMassIndex;

public static class BodyMassIndexCalc
{
	private const double NormalWeightMin = 18.5;
	private const double OverweightMin = 25;

	public static double CalcBodyMassIndex(double heightInMeters, double weight) =>
		weight / (heightInMeters * heightInMeters);

	public static string GetWeightCategory(double bodyMassIndex) => bodyMassIndex switch
	{
		< NormalWeightMin => "Underweight",
		>= OverweightMin => "Overweight",
		_ => "Normal weight"
	};
}
