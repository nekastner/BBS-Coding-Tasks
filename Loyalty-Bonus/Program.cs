using ConsoleInput;

namespace LoyaltyBonus;

internal static class Program
{
	private static void Main()
	{
		int yearsOfService = YearsOfServiceInput.ReadFromUser();

		Console.WriteLine(string.Create(CultureInfos.German,
					$"Loyalty bonus: {BonusCalc.CalcYearlyBonus(yearsOfService):N2} € per year"));
	}
}
