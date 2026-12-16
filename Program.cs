using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<int> numbers = new HashSet<int>
        {
            101, 104, 107, 104, 110, 101
        };

        Console.WriteLine($"Количество уникальных чисел: {numbers.Count}");

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}