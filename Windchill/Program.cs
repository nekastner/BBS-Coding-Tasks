using ConsoleInput;

namespace Windchill;

internal static class Program
{
	private static void Main()
	{
		double temperature = TemperatureInput.ReadFromUser();
		double windSpeed = WindInput.ReadFromUser();

		double windchill = WindchillCalc.Calc(temperature, windSpeed);

		Console.WriteLine(string.Create(CultureInfos.German,
					$"Windchill temperature (WCT): {windchill:F2} °C"));
	}
}

