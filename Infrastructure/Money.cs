using System.Globalization;

namespace Nouri.Web.Infrastructure;

/// <summary>The API counts money in cents, so amounts are whole numbers and never get rounding errors.</summary>
public static class Money
{
    /// <summary>1250 becomes "$12.50".</summary>
    public static string Format(long cents) => (cents / 100m).ToString("$0.00", CultureInfo.InvariantCulture);

    /// <summary>12.50 becomes 1250.</summary>
    public static long ToCents(decimal dollars) => (long)decimal.Round(dollars * 100m, MidpointRounding.AwayFromZero);
}
