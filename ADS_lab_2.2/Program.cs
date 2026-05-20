using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string filePath = "words.txt";

        CreateTestFile(filePath);

        List<string> results = FileProcessor.FindMatchingWords(filePath);

        Console.WriteLine("Знайдені слова, що відповідають критеріям:");
        Console.WriteLine(new string('-', 45));

        foreach (string word in results)
        {
            Console.WriteLine(word);
        }

        Console.ReadLine();
    }

    private static void CreateTestFile(string path)
    {
        string[] testWords =
        {
            "+567-",
            "-99A-",
            "+123-",
            "-888G5-",
            "+5-",
            "A55-",
            "-7C-",
            "+999ABC-"
        };

        File.WriteAllLines(path, testWords);
    }
}