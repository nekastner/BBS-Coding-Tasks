using System.Globalization;

namespace Windchill;

public interface IDoubleInput
{
	static virtual string Sign => "x";
	static virtual string? Unit => null;
	static virtual double Min => double.MinValue;
	static virtual double Max => double.MaxValue;
	static virtual DecimalSeparator DecimalSeparator => DecimalSeparator.COMMA;
}

public abstract class DoubleInput<TSelf> where TSelf : IDoubleInput
{
	private static CultureInfo Culture =>
		TSelf.DecimalSeparator == DecimalSeparator.COMMA
		? CultureInfos.German
		: CultureInfos.British;

	private static string UnitSuffix => TSelf.Unit != null ? $" in {TSelf.Unit}" : "";
	private static string Prompt => string.Create(Culture,
			$"{TSelf.Sign}{UnitSuffix} [{TSelf.Min} to {TSelf.Max}]: ");

	public static double ReadFromUser()
	{
		while (true)
		{
			Console.Write(Prompt);
			string input = Console.ReadLine() ?? throw new EndOfStreamException();

			bool isInputParsable = double.TryParse(input, NumberStyles.Float, Culture, out double number);
			bool isInputInRange = number >= TSelf.Min && number <= TSelf.Max;

			if (isInputParsable && isInputInRange)
			{
				return number;
			}

			Console.WriteLine("Invalid input. Please use a decimal comma, e.g. 5,5.");
		}
	}
}

public class TemperatureInput : DoubleInput<TemperatureInput>, IDoubleInput
{
	public static string Sign => "T";
	public static string? Unit => "°C";
	public static double Min => -50;
	public static double Max => 10;
}

public class WindInput : DoubleInput<WindInput>, IDoubleInput
{
	public static string Sign => "v";
	public static string? Unit => "km/h";
	public static double Min => 4.8;
	public static double Max => 80;
}
