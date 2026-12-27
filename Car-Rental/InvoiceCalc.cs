namespace CarRental;

public static class InvoiceCalc
{
	private const decimal NormalRate = 68m;
	private const decimal IncludedKilometers = 200m;
	private const decimal PricePerAdditionalKilometer = 0.65m;
	private const decimal VatRate = 0.19m;

	public static decimal CalcNetAmount(decimal drivenKilometers)
	{
		decimal additionalKilometers = Math.Max(0, drivenKilometers - IncludedKilometers);

		return NormalRate + additionalKilometers * PricePerAdditionalKilometer;
	}

	public static decimal CalcVatAmount(decimal netAmount) => netAmount * VatRate;
}
