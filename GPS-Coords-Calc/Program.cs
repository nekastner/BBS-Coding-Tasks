using ConsoleInput;

namespace GpsCoordsCalc;

internal static class Program
{
	private static void Main()
	{
		GpsAngle angle = new(minutes: DecimalMinutesInput.ReadFromUser());

		Console.WriteLine(string.Create(CultureInfos.German, $"Seconds: {angle.Seconds:F2}\""));
	}
}
