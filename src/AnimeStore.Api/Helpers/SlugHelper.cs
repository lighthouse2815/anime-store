using System.Globalization;
using System.Text;

namespace AnimeStore.Api.Helpers;

public static class SlugHelper
{
    /// <summary>
    /// Chuyển tên tiếng Việt thành slug ASCII, ví dụ "Figure Gojo Satoru" → "figure-gojo-satoru".
    /// </summary>
    public static string Generate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var normalized = value.Trim().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var character in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);

            if (category == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            builder.Append(character switch
            {
                'đ' or 'Đ' => 'd',
                _ => character,
            });
        }

        var ascii = builder
            .ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();

        var slug = new StringBuilder(ascii.Length);
        var lastWasDash = false;

        foreach (var character in ascii)
        {
            if (char.IsLetterOrDigit(character))
            {
                slug.Append(character);
                lastWasDash = false;
            }
            else if (!lastWasDash)
            {
                slug.Append('-');
                lastWasDash = true;
            }
        }

        return slug.ToString().Trim('-');
    }
}
