using ConsoleInput;

namespace WeekdayCalc;

public class YearInput : NumberInput<YearInput, int>, INumberInput<int>
{
	private const int FirstFullGregorianYear = 1583;

	public static string Sign => "Year";
	public static int Min => FirstFullGregorianYear;
	public static int Max => 9999;
}

public class MonthInput : NumberInput<MonthInput, int>, INumberInput<int>
{
	public static string Sign => "Month";
	public static int Min => 1;
	public static int Max => 12;
}

public class DayInput : NumberInput<DayInput, int>, INumberInput<int>
{
	public static string Sign => "Day";
	public static int Min => 1;
	public static int Max => 31;

	public static int ReadFromUser(int year, int month)
	{
		int daysInMonth = DateTime.DaysInMonth(year, month);
		int day = ReadFromUser();

		while (day > daysInMonth)
		{
			Console.WriteLine($"Invalid input. This month has only {daysInMonth} days.");
			day = ReadFromUser();
		}

		return day;
	}
}
