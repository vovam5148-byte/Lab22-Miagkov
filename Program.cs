using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, int> scores = new Dictionary<string, int>
        {
            { "Анна", 90 },
            { "Иван", 75 },
            { "Олег", 82 }
        };

        scores.Add("Мария", 95);

        Console.WriteLine($"Оценка Ивана: {scores["Иван"]}");
        Console.WriteLine($"Количество записей: {scores.Count}");
    }
}

// Варинт 1