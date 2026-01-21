using System.Text.RegularExpressions;

namespace TestTechnique.suggestions.Features.SuggestionsFinder;

public partial class WordValidator
{
    [GeneratedRegex(@"^[\p{L}0-9\-]+$")]
    private static partial Regex WordRegex();
    public static bool IsValid(string s) => WordRegex().IsMatch(s);
}