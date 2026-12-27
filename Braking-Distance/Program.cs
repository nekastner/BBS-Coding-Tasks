using ConsoleInput;

namespace BrakingDistance;

internal static class Program
{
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
						$"Braking distance at speed {speed} km/h: {BrakingDistanceCalc.CalcBrakingDistance(speed):F2} m"));
		}
	}
}
