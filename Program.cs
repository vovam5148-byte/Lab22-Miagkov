using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>
        {
            5, 10, 5, 15, 10, 20, 5
        };

        HashSet<int> uniqueNumbers = new HashSet<int>(numbers);

        Console.WriteLine($"Элементов в списке: {numbers.Count}");
        Console.WriteLine($"Уникальных значений: {uniqueNumbers.Count}");

        foreach (int number in uniqueNumbers)
        {
            Console.WriteLine(number);
        }
    }
}