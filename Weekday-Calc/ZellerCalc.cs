namespace WeekdayCalc;

public static class ZellerCalc
{
	private const int DaysPerWeek = 7;
	private const int MonthsPerYear = 12;
	private const int YearsPerCentury = 100;
	private const int February = 2;

	private static readonly string[] Weekdays =
		["Saturday", "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday"];

	public static string CalcWeekday(int year, int month, int day)
	{
		bool belongsToPreviousYear = month <= February;
		int zellerMonth = belongsToPreviousYear ? month + MonthsPerYear : month;
		int zellerYear = belongsToPreviousYear ? year - 1 : year;

		int century = zellerYear / YearsPerCentury;
		int yearOfCentury = zellerYear % YearsPerCentury;

		int monthShift = (zellerMonth + 1) * 26 / 10;
		int yearShift = yearOfCentury + yearOfCentury / 4;
		int centuryShift = century / 4 - 2 * century;

		int weekday = (day + monthShift + yearShift + centuryShift) % DaysPerWeek;

		if (weekday < 0)
		{
			weekday += DaysPerWeek;
		}

		return Weekdays[weekday];
	}
}
