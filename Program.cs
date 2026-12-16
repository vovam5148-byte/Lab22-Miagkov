using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, int> visits = new Dictionary<string, int>
        {
            { "Анна", 3 },
            { "Иван", 2 },
            { "Олег", 5 }
        };

        visits.Add("Мария", 4);
        visits["Иван"] = 6;

        Console.WriteLine($"Олег в словаре: {visits.ContainsKey("Олег")}");

        foreach (KeyValuePair<string, int> pair in visits)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        Console.WriteLine($"Количество записей: {visits.Count}");

        HashSet<string> uniqueNames = new HashSet<string>
        {
            "Анна", "Иван", "Анна", "Олег", "Мария", "Иван"
        };

        Console.WriteLine($"Уникальных имён: {uniqueNames.Count}");
    }
}