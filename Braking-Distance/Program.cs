using ConsoleInput;

namespace BrakingDistance;

internal static class Program
{
	private const double DryRoadBrakingDeceleration = 8;    // km / (s^2)
	private const double KmhToMetersPerSecondDivisor = 3.6; // 3.6 [kmh] = 1 [ms]

	private static void Main()
	{
		double[] speeds = new double[SpeedCountInput.ReadFromUser()];

		for (int i = 0; i < speeds.Length; i++)
		{
			Console.Write($"Input {i + 1}: ");
			speeds[i] = SpeedInput.ReadFromUser();
		}

		foreach (double speed in speeds)
		{
			Console.WriteLine(string.Create(CultureInfos.German,
						$"Braking distance at speed {speed} km/h: {CalcBrakingDistance(speed):F2} m"));
		}
	}

	private static double CalcBrakingDistance(double speedInKmh)
	{
		double speedInMps = speedInKmh / KmhToMetersPerSecondDivisor;
		double timeUntilStanding = speedInMps / DryRoadBrakingDeceleration;
		double averageSpeedWhileBraking = speedInMps / 2;
		double brakingDistance = timeUntilStanding * averageSpeedWhileBraking;

		return brakingDistance;
	}
}
