using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<int> visitedRooms = new HashSet<int>();

        visitedRooms.Add(101);
        visitedRooms.Add(102);
        visitedRooms.Add(103);

        bool firstResult = visitedRooms.Add(102);
        bool secondResult = visitedRooms.Add(104);

        Console.WriteLine($"Повторное добавление 102: {firstResult}");
        Console.WriteLine($"Добавление 104: {secondResult}");
        Console.WriteLine($"Количество комнат: {visitedRooms.Count}");

        Console.WriteLine(visitedRooms.Contains(103));
        Console.WriteLine(visitedRooms.Contains(999));
    }
}