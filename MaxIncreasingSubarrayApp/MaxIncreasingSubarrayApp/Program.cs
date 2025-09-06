using System;
using System.Collections.Generic;
using System.Linq;

public class SubarrayFinder
{
    public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
    {
        if (numbers == null || numbers.Count == 0)
            return "[]";

        var bestSubarray = new List<int>();
        var currentSubarray = new List<int>();

        foreach (var number in numbers)
        {
            if (currentSubarray.Count == 0 || number > currentSubarray.Last())
            {
                currentSubarray.Add(number);
            }
            else
            {
                if (currentSubarray.Sum() > bestSubarray.Sum())
                    bestSubarray = new List<int>(currentSubarray);

                currentSubarray.Clear();
                currentSubarray.Add(number);
            }
        }

        if (currentSubarray.Sum() > bestSubarray.Sum())
            bestSubarray = new List<int>(currentSubarray);

        // Burada JsonSerializer yerine kendimiz basit JSON formatı döndürüyoruz
        return "[" + string.Join(",", bestSubarray) + "]";
    }
}

class Program
{
    static void Main()
    {
        var input1 = new List<int> { 1, 2, 3, 1, 2 };
        var input2 = new List<int> { 2, 5, 4, 3, 2, 1 };
        var input3 = new List<int> { 1, 2, 2, 3 };
        var input4 = new List<int> { 1, 3, 5, 4, 7, 8, 2 };
        var input5 = new List<int>();

        Console.WriteLine(SubarrayFinder.MaxIncreasingSubarrayAsJson(input1)); // [1,2,3]
        Console.WriteLine(SubarrayFinder.MaxIncreasingSubarrayAsJson(input2)); // [2,5]
        Console.WriteLine(SubarrayFinder.MaxIncreasingSubarrayAsJson(input3)); // [2,3]
        Console.WriteLine(SubarrayFinder.MaxIncreasingSubarrayAsJson(input4)); // [4,7,8]
        Console.WriteLine(SubarrayFinder.MaxIncreasingSubarrayAsJson(input5)); // []
    }
}
