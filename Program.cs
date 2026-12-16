using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> products = new HashSet<string>
        {
            "Хлеб",
            "Молоко",
            "Сыр",
            "Яблоки"
        };

        products.Remove("Молоко");

        Console.WriteLine($"Количество товаров: {products.Count}");

        foreach (string product in products)
        {
            Console.WriteLine(product);
        }
    }
}