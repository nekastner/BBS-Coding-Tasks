using ConsoleInput;

namespace ShippingCosts;

public class ProductGroupInput : NumberInput<ProductGroupInput, int>, INumberInput<int>
{
	public static string Sign => "Product group";
	public static int Min => 1;
	public static int Max => 10;
}
