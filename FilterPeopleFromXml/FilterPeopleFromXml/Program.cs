using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        // Test 1
        string xml1 = @"<People>
            <Person><Name>Ali</Name><Age>35</Age><Department>IT</Department><Salary>6000</Salary><HireDate>2018-06-01</HireDate></Person>
            <Person><Name>Ayşe</Name><Age>28</Age><Department>HR</Department><Salary>4500</Salary><HireDate>2020-04-15</HireDate></Person>
        </People>";
        Console.WriteLine(FilterPeopleFromXml(xml1));

        // Test 2
        string xml2 = @"<People>
            <Person><Name>Mehmet</Name><Age>40</Age><Department>IT</Department><Salary>7500</Salary><HireDate>2017-02-01</HireDate></Person>
        </People>";
        Console.WriteLine(FilterPeopleFromXml(xml2));

        // Test 3
        string xml3 = @"<People>
            <Person><Name>Zeynep</Name><Age>45</Age><Department>IT</Department><Salary>9000</Salary><HireDate>2010-01-10</HireDate></Person>
            <Person><Name>Ahmet</Name><Age>50</Age><Department>IT</Department><Salary>8000</Salary><HireDate>2015-05-20</HireDate></Person>
        </People>";
        Console.WriteLine(FilterPeopleFromXml(xml3));

        // Test 4
        string xml4 = @"<People>
            <Person><Name>Fatma</Name><Age>33</Age><Department>Finance</Department><Salary>6000</Salary><HireDate>2018-11-01</HireDate></Person>
        </People>";
        Console.WriteLine(FilterPeopleFromXml(xml4));

        // Test 5
        string xml5 = @"<People>
            <Person><Name>Selim</Name><Age>32</Age><Department>IT</Department><Salary>5500</Salary><HireDate>2018-08-05</HireDate></Person>
        </People>";
        Console.WriteLine(FilterPeopleFromXml(xml5));
    }

    public static string FilterPeopleFromXml(string xmlData)
    {
        if (string.IsNullOrWhiteSpace(xmlData))
            return "{}";

        var doc = XDocument.Parse(xmlData);

        var people = doc.Descendants("Person")
            .Select(p => new
            {
                Name = (string)p.Element("Name"),
                Age = (int)p.Element("Age"),
                Department = (string)p.Element("Department"),
                Salary = (int)p.Element("Salary"),
                HireDate = DateTime.Parse((string)p.Element("HireDate"))
            })
            .Where(p =>
                p.Age > 30 &&
                p.Department == "IT" &&
                p.Salary > 5000 &&
                p.HireDate.Year < 2019
            )
            .OrderBy(p => p.Name)
            .ToList();

        var result = new
        {
            Names = people.Select(p => p.Name).ToList(),
            TotalSalary = people.Sum(p => (int?)p.Salary) ?? 0,
            AverageSalary = people.Any() ? (int)people.Average(p => p.Salary) : 0,
            MaxSalary = people.Any() ? people.Max(p => p.Salary) : 0,
            Count = people.Count
        };

        return JsonSerializer.Serialize(result);
    }
}
