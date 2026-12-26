using ConsoleInput;

namespace MinimumSalary;

internal static class Program
{
	private static void Main()
	{
		decimal[] minimumSalaries = [2400m, 2500m, 2600m, 2700m, 2800m, 2950m, 3100m, 3250m, 3400m, 3600m];

		int yearsOfService = YearsOfServiceInput.ReadFromUser();
		int salaryLevel = Math.Clamp(yearsOfService, 1, minimumSalaries.Length);
		decimal minimumSalary = minimumSalaries[salaryLevel - 1];

		Console.WriteLine(string.Create(CultureInfos.German,
					$"The minimum salary at salary level {salaryLevel} is {minimumSalary:N2} €."));
	}
}
