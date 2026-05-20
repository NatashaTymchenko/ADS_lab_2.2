using System.Collections.Generic;
using System.IO;

public static class FileProcessor
{
    public static List<string> FindMatchingWords(string filePath)
    {
        List<string> matchedWords = new List<string>();

        using (StreamReader reader = new StreamReader(filePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string word = line.Trim();
                if (WordMatcher.IsMatch(word))
                {
                    matchedWords.Add(word);
                }
            }
        }

        return matchedWords;
    }
}