using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, int> scores = new Dictionary<string, int>
        {
            { "Анна", 90 },
            { "Иван", 75 },
            { "Олег", 82 },
            { "Мария", 95 }
        };

        foreach (KeyValuePair<string, int> pair in scores)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }
    }
}