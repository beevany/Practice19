using System;

// Задание 4: Игра — герой мёртв
class HeroIsDeadException : Exception
{
    public int FinalHealth { get; }

    public HeroIsDeadException(int finalHealth)
        : base($"Герой погиб! Здоровье стало: {finalHealth}")
    {
        FinalHealth = finalHealth;
    }
}

class Game
{
    public int Health { get; private set; } = 100;

    public void ShowHealth()
    {
        Console.WriteLine($"Здоровье: {Health}");
    }

    public void TakeDamage(int damage)
    {
        Console.WriteLine($"Получаем урон: {damage}");

        Health -= damage;

        if (Health <= 0)
        {
            throw new HeroIsDeadException(Health);
        }

        Console.WriteLine($"Осталось здоровья: {Health}");
    }

    public void Heal(int amount)
    {
        if (amount > 0)
        {
            Health += amount;
            Console.WriteLine($"Вылечили {amount} здоровья");
            Console.WriteLine($"Теперь здоровье: {Health}");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("ЗАДАНИЕ 4: ИГРА — ГЕРОЙ МЁРТВ ");
        Console.WriteLine("Управляйте здоровьем героя\n");

        Game game = new Game();
        bool gameRunning = true;

        while (gameRunning)
        {
            game.ShowHealth();

            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1 Получить урон");
            Console.WriteLine("2 Лечиться");
            Console.WriteLine("0 Выйти из игры");

            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Введите урон: ");
                        if (int.TryParse(Console.ReadLine(), out int damage) && damage > 0)
                        {
                            game.TakeDamage(damage);
                        }
                        else
                        {
                            Console.WriteLine("Некорректный урон!");
                        }
                        break;

                    case "2":
                        Console.Write("Введите количество здоровья для лечения: ");
                        if (int.TryParse(Console.ReadLine(), out int healAmount) && healAmount > 0)
                        {
                            game.Heal(healAmount);
                        }
                        else
                        {
                            Console.WriteLine("Некорректное количество!");
                        }
                        break;

                    case "0":
                        Console.WriteLine("Игра завершена!");
                        gameRunning = false;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
            catch (HeroIsDeadException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
                Console.WriteLine("\nИгра окончена! Герой погиб.");
                gameRunning = false;
            }

            if (gameRunning)
            {
                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("ИГРА — ГЕРОЙ МЁРТВ");
            }
        }
    }
}