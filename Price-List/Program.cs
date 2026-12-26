using ConsoleInput;

namespace PriceList;

internal static class Program
{
	private const decimal VatRate = 0.19m;

	private static void Main()
	{
		decimal[] netPrices = [4.99m, 19.90m, 149.00m];

		foreach (decimal netPrice in netPrices)
		{
			decimal grossPrice = netPrice * (1 + VatRate);

			Console.WriteLine(string.Create(CultureInfos.German,
						$"Net: {netPrice,10:F2} €   Gross: {grossPrice,10:F2} €"));
		}
	}
}
