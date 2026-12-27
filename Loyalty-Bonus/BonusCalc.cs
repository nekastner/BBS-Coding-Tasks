namespace LoyaltyBonus;

public static class BonusCalc
{
	private const int FirstYearWithBonus = 3;
	private const int FirstYearWithIncrease = 10;
	private const decimal BaseBonus = 150m;
	private const decimal IncreasePerYear = 10m;

	public static decimal CalcYearlyBonus(int yearsOfService)
	{
		if (yearsOfService < FirstYearWithBonus)
		{
			return 0;
		}

		int yearsWithIncrease = Math.Max(0, yearsOfService - FirstYearWithIncrease + 1);

		return BaseBonus + yearsWithIncrease * IncreasePerYear;
	}
}
