namespace BrakingDistance;

public static class BrakingDistanceCalc
{
	private const double DryRoadBrakingDeceleration = 8;    // m / (s^2)
	private const double KmhToMetersPerSecondDivisor = 3.6; // 3.6 [kmh] = 1 [ms]

	public static double CalcBrakingDistance(double speedInKmh)
	{
		double speedInMps = speedInKmh / KmhToMetersPerSecondDivisor;
		double timeUntilStanding = speedInMps / DryRoadBrakingDeceleration;
		double averageSpeedWhileBraking = speedInMps / 2;
		double brakingDistance = timeUntilStanding * averageSpeedWhileBraking;

		return brakingDistance;
	}
}
