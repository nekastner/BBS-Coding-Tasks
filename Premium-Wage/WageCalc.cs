namespace PremiumWage;

public static class WageCalc
{
	private const decimal HourlyBaseWage = 5m;
	private const int HoursPerShift = 8;
	private const int NormalOutput = 150;
	private const int PiecesPerTier = 10;
	private const decimal PremiumPerTier = 0.002m;

	public static decimal CalcPremium(int pieceCount)
	{
		int reachedTiers = Math.Max(0, pieceCount - NormalOutput) / PiecesPerTier;

		return reachedTiers * PremiumPerTier;
	}

	public static decimal CalcTotalWage(decimal premium) => HourlyBaseWage * HoursPerShift + premium;
}
