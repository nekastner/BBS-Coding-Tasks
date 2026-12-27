using ConsoleInput;

namespace CarRental;

internal static class Program
{
	private static void Main()
	{
		decimal drivenKilometers = DrivenKilometersInput.ReadFromUser();

		decimal netAmount = InvoiceCalc.CalcNetAmount(drivenKilometers);
		decimal vatAmount = InvoiceCalc.CalcVatAmount(netAmount);
		decimal grossAmount = netAmount + vatAmount;

		Console.WriteLine(string.Create(CultureInfos.German,
					$"Invoice amount incl. VAT: {grossAmount:N2} €"));
		Console.WriteLine(string.Create(CultureInfos.German,
					$"VAT: {vatAmount:N2} €"));
	}
}
