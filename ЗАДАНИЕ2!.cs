using System;
using System.Collections.Generic;

//Задание 2: Интернет-магазин
class ProductOutOfStockException : Exception
{
    public string ProductName { get; }
    public int StockLeft { get; }

    public ProductOutOfStockException(string productName, int stockLeft)
        : base($"Товар '{productName}' закончился! Осталось: {stockLeft}")
    {
        ProductName = productName;
        StockLeft = stockLeft;
    }
}

class OnlineShop
{
    private Dictionary<string, int> products = new Dictionary<string, int>
    {
        ["Ноутбук"] = 3,
        ["Телефон"] = 5,
        ["Наушники"] = 2,
        ["Клавиатура"] = 4,
        ["Монитор"] = 1
    };

    public void ShowProducts()
    {
        Console.WriteLine("\nТОВАРЫ В МАГАЗИНЕ");
        foreach (var product in products)
        {
            Console.WriteLine($"{product.Key}: {product.Value} шт.");
        }
    }

    public void Buy(string product, int quantity)
    {
        Console.WriteLine($"\nПокупаем '{product}' в количестве {quantity}...");

        if (!products.ContainsKey(product))
        {
            Console.WriteLine($"Ошибка: Товара '{product}' нет в магазине");
            return;
        }

        int available = products[product];

        if (available >= quantity)
        {
            products[product] -= quantity;
            Console.WriteLine($"Успешно! Куплено {quantity} шт.");
            Console.WriteLine($"Осталось на складе: {products[product]}");
        }
        else
        {
            throw new ProductOutOfStockException(product, available);
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("ИНТЕРНЕТ-МАГАЗИН");
        Console.WriteLine("Выберите товар и количество для покупки");

        OnlineShop shop = new OnlineShop();

        bool continueShopping = true;

        while (continueShopping)
        {
            shop.ShowProducts();

            Console.Write("\nВведите название товара (или 'выход' для завершения): ");
            string product = Console.ReadLine();

            if (product.ToLower() == "выход")
            {
                Console.WriteLine("Спасибо за покупки!");
                continueShopping = false;
                break;
            }

            Console.Write($"Введите количество товара '{product}': ");

            if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
            {
                try
                {
                    shop.Buy(product, quantity);
                }
                catch (ProductOutOfStockException e)
                {
                    Console.WriteLine($"Ошибка: {e.Message}");
                }
            }
            else
            {
                Console.WriteLine("Ошибка: нужно ввести положительное число!");
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();
            Console.Clear();
            Console.WriteLine("ИНТЕРНЕТ-МАГАЗИН");
        }
    }
}