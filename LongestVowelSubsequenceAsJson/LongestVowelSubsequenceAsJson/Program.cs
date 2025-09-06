using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class Program
{
    public static void Main()
    {
        // Test örnekleri
        var input1 = new List<string> { "aeiou", "bcd", "aaa" };
        Console.WriteLine(LongestVowelSubsequenceAsJson(input1));

        var input2 = new List<string> { "miscellaneous", "queue", "sky", "cooperative" };
        Console.WriteLine(LongestVowelSubsequenceAsJson(input2));

        var input3 = new List<string> { "sequential", "beautifully", "rhythms", "encyclopaedia" };
        Console.WriteLine(LongestVowelSubsequenceAsJson(input3));

        var input4 = new List<string> { "algorithm", "education", "idea", "strength" };
        Console.WriteLine(LongestVowelSubsequenceAsJson(input4));

        var input5 = new List<string>();
        Console.WriteLine(LongestVowelSubsequenceAsJson(input5));
    }

    public static string LongestVowelSubsequenceAsJson(List<string> words)
    {
        if (words == null || words.Count == 0)
            return "[]";

        var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };

        var results = words.Select(word =>
        {
            string longestSeq = "";
            string currentSeq = "";

            foreach (char c in word.ToLower())
            {
                if (vowels.Contains(c))
                {
                    currentSeq += c;
                    if (currentSeq.Length > longestSeq.Length)
                        longestSeq = currentSeq;
                }
                else
                {
                    currentSeq = "";
                }
            }

            return new
            {
                word = word,
                sequence = longestSeq,
                length = longestSeq.Length
            };
        }).ToList();

        return JsonSerializer.Serialize(results);
    }
}
