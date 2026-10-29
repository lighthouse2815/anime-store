using System.Globalization;

namespace AnimeStore.Api.Helpers;

public static class PriceFormatter
{
    private static readonly CultureInfo VietnameseCulture = CultureInfo.GetCultureInfo("vi-VN");

    public static string Format(decimal price)
        => string.Format(VietnameseCulture, "{0:N0} ₫", price);
}
