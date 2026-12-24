using System.Globalization;
using System.Numerics;

namespace ConsoleInput;

public interface INumberInput<TNumber> where TNumber : struct, INumber<TNumber>, IMinMaxValue<TNumber>
{
	static virtual string Sign => "x";
	static virtual string? Unit => null;
	static virtual TNumber Min => TNumber.MinValue;
	static virtual TNumber Max => TNumber.MaxValue;
	static virtual bool IsMaxExclusive => false;
	static virtual DecimalSeparator DecimalSeparator => DecimalSeparator.COMMA;
}

public abstract class NumberInput<TSelf, TNumber>
	where TSelf : INumberInput<TNumber>
	where TNumber : struct, INumber<TNumber>, IMinMaxValue<TNumber>
{
	private static CultureInfo Culture =>
		TSelf.DecimalSeparator == DecimalSeparator.COMMA
		? CultureInfos.German
		: CultureInfos.British;

	private static string UnitSuffix => TSelf.Unit != null ? $" in {TSelf.Unit}" : "";
	private static string MaxPrefix => TSelf.IsMaxExclusive ? "below " : "";
	private static string Prompt => string.Create(Culture, $"{TSelf.Sign}{UnitSuffix} [{TSelf.Min} to {MaxPrefix}{TSelf.Max}]: ");

	public static TNumber ReadFromUser()
	{
		while (true)
		{
			Console.Write(Prompt);
			string input = Console.ReadLine() ?? throw new EndOfStreamException();

			bool isInputParsable = TNumber.TryParse(input, NumberStyles.Float, Culture, out TNumber number);

			if (isInputParsable && IsInRange(number))
			{
				return number;
			}

			Console.WriteLine(string.Create(Culture, $"Invalid input. Please enter a number within the range {TSelf.Min} to {TSelf.Max}, using the format {5.5}."));
		}
	}

	private static bool IsInRange(TNumber number)
	{
		bool isBelowUpperLimit = TSelf.IsMaxExclusive ? number < TSelf.Max : number <= TSelf.Max;

		return number >= TSelf.Min && isBelowUpperLimit;
	}
}
