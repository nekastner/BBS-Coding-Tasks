using ConsoleInput;

namespace CarRental;

internal static class Program
{
	private const decimal NormalRate = 68m;
	private const decimal IncludedKilometers = 200m;
	private const decimal PricePerAdditionalKilometer = 0.65m;
	private const decimal VatRate = 0.19m;

	private static void Main()
	{
		decimal drivenKilometers = DrivenKilometersInput.ReadFromUser();
		decimal additionalKilometers = Math.Max(0, drivenKilometers - IncludedKilometers);

		decimal netAmount = NormalRate + additionalKilometers * PricePerAdditionalKilometer;
		decimal vatAmount = netAmount * VatRate;
		decimal grossAmount = netAmount + vatAmount;

		Console.WriteLine(string.Create(CultureInfos.German,
					$"Invoice amount incl. VAT: {grossAmount:N2} €"));
		Console.WriteLine(string.Create(CultureInfos.German,
					$"VAT: {vatAmount:N2} €"));
	}
}
