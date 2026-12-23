namespace Windchill;

public static class WindchillCalc
{
	private const double BaseOffset = 13.12;
	private const double TemperatureFactor = 0.6215;
	private const double WindFactor = 11.37;
	private const double TemperatureWindFactor = 0.3965;
	private const double WindExponent = 0.16;

	public static double Calc(double temperature, double windSpeed)
	{
		double scaledWindSpeed = Math.Pow(windSpeed, WindExponent);

		return BaseOffset
			+ TemperatureFactor * temperature
			- WindFactor * scaledWindSpeed
			+ TemperatureWindFactor * temperature * scaledWindSpeed;
	}
}
