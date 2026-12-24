using System.Globalization;

namespace ConsoleInput;

public enum DecimalSeparator
{
	COMMA,
	DOT
}

public static class CultureInfos
{
	public static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
	public static readonly CultureInfo British = CultureInfo.GetCultureInfo("en-GB");
}
