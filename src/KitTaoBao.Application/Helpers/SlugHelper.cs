using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace KitTaoBao.Application.Helpers;

public static class SlugHelper
{
    private static readonly Dictionary<char, char> VietnameseCharMap = BuildVietnameseCharMap();

    public static string GenerateSlug(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        var normalized = RemoveDiacritics(input.Trim().ToLowerInvariant());

        normalized = Regex.Replace(normalized, "[^a-z0-9\\s-]", "");
        normalized = Regex.Replace(normalized, "[\\s-]+", "-");
        normalized = normalized.Trim('-');

        return normalized;
    }

    private static string RemoveDiacritics(string input)
    {
        var builder = new StringBuilder(input.Length);

        foreach (var c in input)
        {
            if (VietnameseCharMap.TryGetValue(c, out var replacement))
            {
                builder.Append(replacement);
                continue;
            }

            builder.Append(c);
        }

        var normalized = builder.ToString().Normalize(NormalizationForm.FormD);
        var result = new StringBuilder(normalized.Length);

        foreach (var c in normalized)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(c);
            if (category != UnicodeCategory.NonSpacingMark)
            {
                result.Append(c);
            }
        }

        return result.ToString().Normalize(NormalizationForm.FormC);
    }

    private static Dictionary<char, char> BuildVietnameseCharMap()
    {
        const string source =
            "àáạảãâầấậẩẫăằắặẳẵèéẹẻẽêềếệểễìíịỉĩòóọỏõôồốộổỗơờớợởỡùúụủũưừứựửữỳýỵỷỹđ";
        const string target =
            "aaaaaaaaaaaaaaaaaeeeeeeeeeeeiiiiioooooooooooooooooouuuuuuuuuuuyyyyyd";

        var map = new Dictionary<char, char>();
        for (var i = 0; i < source.Length; i++)
        {
            map[source[i]] = target[i];
        }

        return map;
    }
}
