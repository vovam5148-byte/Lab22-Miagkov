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

        string name = "Мария";

        if (scores.ContainsKey(name))
        {
            Console.WriteLine($"Оценка: {scores[name]}");
        }
        else
        {
            Console.WriteLine("Студент не найден");
        }
    }
}