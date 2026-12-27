using ConsoleInput;

namespace PremiumWage;

internal static class Program
{
	private static void Main()
	{
		int pieceCount = PieceCountInput.ReadFromUser();

		decimal premium = WageCalc.CalcPremium(pieceCount);
		decimal totalWage = WageCalc.CalcTotalWage(premium);

		Console.WriteLine(string.Create(CultureInfos.German,
					$"Total wage: {totalWage:N3} €"));
		Console.WriteLine(string.Create(CultureInfos.German,
					$"Premium: {premium:N3} €"));
	}
}
