using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

class Program
{
    static string currentText = "";
    static readonly object locker = new object();
    static bool running = true;

    static void Main()
    {
        Console.WriteLine("Enter text (type 'exit' to quit):");

        while (running)
        {
            string input = Console.ReadLine();

            if (input.ToLower() == "exit")
            {
                running = false;
                break;
            }

            currentText = input;

            new Thread(CountWords).Start();
            new Thread(CountNumbers).Start();
            new Thread(CountPunctuation).Start();
            new Thread(MostFrequentWord).Start();
            new Thread(AverageWordLength).Start();
        }
    }

    static void CountWords()
    {
        var words = Regex.Matches(currentText, @"\b\w+\b");
        WriteToFile("Word count: " + words.Count);
    }

    static void CountNumbers()
    {
        var numbers = Regex.Matches(currentText, @"\b\d+\b");
        WriteToFile("Number count: " + numbers.Count);
    }

    static void CountPunctuation()
    {
        var punct = Regex.Matches(currentText, @"[.,!?;:()-]");
        WriteToFile("Punctuation count: " + punct.Count);
    }

    static void MostFrequentWord()
    {
        var words = Regex.Matches(currentText.ToLower(), @"\b[a-z0-9]+\b")
                         .Cast<Match>()
                         .Select(m => m.Value)
                         .Where(w => !int.TryParse(w, out _));

        if (!words.Any())
        {
            WriteToFile("Most frequent word: -");
            return;
        }

        var most = words.GroupBy(w => w)
                        .OrderByDescending(g => g.Count())
                        .First();

        WriteToFile("Most frequent word: " + most.Key + " (" + most.Count() + " times)");
    }

    static void AverageWordLength()
    {
        var words = Regex.Matches(currentText, @"\b[a-zA-Z]+\b")
                         .Cast<Match>()
                         .Select(m => m.Value);

        if (!words.Any())
        {
            WriteToFile("Average word length: 0");
            return;
        }

        double avg = words.Average(w => w.Length);
        WriteToFile("Average word length: " + avg.ToString("F2"));
    }

    static void WriteToFile(string text)
    {
        lock (locker)
        {
            File.AppendAllText(@"C:\Users\User\Desktop\stats.txt",
                DateTime.Now.ToLongTimeString() + " | " + text + Environment.NewLine);
        }
    }
}