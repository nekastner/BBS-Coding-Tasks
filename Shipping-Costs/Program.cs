using ConsoleInput;

namespace ShippingCosts;

internal static class Program
{
	private static void Main()
	{
		decimal[] shippingCosts = [2.99m, 3.99m, 4.99m, 5.99m, 6.99m, 8.99m, 10.99m, 14.99m, 19.99m, 29.99m];

		int productGroup = ProductGroupInput.ReadFromUser();
		decimal shippingCost = shippingCosts[productGroup - 1];

		Console.WriteLine(string.Create(CultureInfos.German,
					$"The shipping costs for product group {productGroup} are {shippingCost:F2} €."));
	}
}
