using System.Globalization;

namespace ConsoleInput;

public enum DecimalSeparator
{
	COMMA,
	DOT
}

public static class CultureInfos
{
	public static CultureInfo German => CultureInfo.GetCultureInfo("de-DE");
	public static CultureInfo British => CultureInfo.GetCultureInfo("en-GB");
}
