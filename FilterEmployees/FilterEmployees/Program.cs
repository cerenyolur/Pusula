using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class Program
{
    public static void Main()
    {
        // Test 1
        var employees1 = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Ali", 30, "IT", 6000m, new DateTime(2018, 5, 1)),
            ("Ayşe", 35, "Finance", 8500m, new DateTime(2019, 3, 15)),
            ("Veli", 28, "IT", 7000m, new DateTime(2020, 1, 1))
        };
        Console.WriteLine(FilterEmployees(employees1));

        // Test 2
        var employees2 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Mehmet", 26, "Finance", 5000m, new DateTime(2021, 7, 1)),
            ("Zeynep", 39, "IT", 9000m, new DateTime(2018, 11, 20))
        };
        Console.WriteLine(FilterEmployees(employees2));

        // Test 3
        var employees3 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Burak", 41, "IT", 6000m, new DateTime(2018, 6, 1))
        };
        Console.WriteLine(FilterEmployees(employees3));

        // Test 4
        var employees4 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Canan", 29, "Finance", 8000m, new DateTime(2019, 9, 1)),
            ("Okan", 35, "IT", 7500m, new DateTime(2020, 5, 10))
        };
        Console.WriteLine(FilterEmployees(employees4));

        // Test 5
        var employees5 = new List<(string, int, string, decimal, DateTime)>
        {
            ("Elif", 27, "Finance", 6500m, new DateTime(2017, 12, 31))
        };
        Console.WriteLine(FilterEmployees(employees5));
    }

    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        var filtered = employees
            .Where(e =>
                e.Age >= 25 && e.Age <= 40 &&
                (e.Department == "IT" || e.Department == "Finance") &&
                e.Salary >= 5000 && e.Salary <= 9000 &&
                e.HireDate > new DateTime(2017, 1, 1)
            )
            .ToList();

        var orderedNames = filtered
            .OrderByDescending(e => e.Name.Length)   // uzunluğa göre azalan
            .ThenBy(e => e.Name)                     // sonra alfabetik
            .Select(e => e.Name)
            .ToList();

        var result = new
        {
            Names = orderedNames,
            TotalSalary = filtered.Sum(e => (decimal?)e.Salary) ?? 0,
            AverageSalary = filtered.Any() ? Math.Round(filtered.Average(e => e.Salary), 2) : 0,
            MinSalary = filtered.Any() ? filtered.Min(e => e.Salary) : 0,
            MaxSalary = filtered.Any() ? filtered.Max(e => e.Salary) : 0,
            Count = filtered.Count
        };

        return JsonSerializer.Serialize(result);
    }
}
