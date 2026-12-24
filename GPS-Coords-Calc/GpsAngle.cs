namespace GpsCoordsCalc;

internal sealed record GpsAngle
{
	private const uint SecondsPerMinute = 60;
	private const uint MinutesPerDegree = 60;
	private const uint SecondsPerDegree = MinutesPerDegree * SecondsPerMinute;

	public GpsAngle(decimal degrees = 0, decimal minutes = 0, decimal seconds = 0)
	{
		TotalSeconds = degrees * SecondsPerDegree + minutes * SecondsPerMinute + seconds;
	}

	public decimal TotalSeconds { get; }
	public decimal TotalMinutes => TotalSeconds / SecondsPerMinute;
	public decimal TotalDegrees => TotalSeconds / SecondsPerDegree;

	public int Degrees => (int)TotalDegrees;
	public decimal DecimalMinutes => TotalSeconds % SecondsPerDegree / SecondsPerMinute;
	public int Minutes => (int)DecimalMinutes;
	public decimal Seconds => TotalSeconds % SecondsPerMinute;
}
