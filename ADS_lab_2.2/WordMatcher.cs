using System.Text.RegularExpressions;

public static class WordMatcher
{
    private static readonly string pattern = @"^[\+\-][5-9]+[5-9A-G]*-$";

    public static bool IsMatch(string word)
    {
        if (string.IsNullOrWhiteSpace(word))
            return false;

        return Regex.IsMatch(word, pattern);
    }
}