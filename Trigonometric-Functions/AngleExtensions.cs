namespace TrigonometricFunctions;

internal static class AngleExtensions
{
	private const double DegreesPerPi = 180;

	extension(double)
	{
		public static double CosDegrees(double degrees) => double.CosPi(degrees / DegreesPerPi);
		public static double SinDegrees(double degrees) => double.SinPi(degrees / DegreesPerPi);
		public static double TanDegrees(double degrees) => double.TanPi(degrees / DegreesPerPi % 1);
	}
}
