namespace WeekdayCalc;

internal static class Program
{
	private static void Main()
	{
		int year = YearInput.ReadFromUser();
		int month = MonthInput.ReadFromUser();
		int day = DayInput.ReadFromUser(year, month);

		Console.WriteLine($"Weekday: {ZellerCalc.CalcWeekday(year, month, day)}");
	}
}
