using System;
using System.Collections.Generic;

// Задание 3: Регистрация — логин занят и слабый пароль
class LoginAlreadyExistsException : Exception
{
    public string Login { get; }

    public LoginAlreadyExistsException(string login)
        : base($"Логин '{login}' уже занят!")
    {
        Login = login;
    }
}

class WeakPasswordException : Exception
{
    public WeakPasswordException()
        : base("Слабый пароль! Минимум 6 символов")
    {
    }
}

class UserService
{
    private List<string> registeredUsers = new List<string> { "пипка", "пупка", "пуська" };

    public void Register(string login, string password)
    {
        Console.WriteLine($"\nРегистрация: {login}, {password}");

        if (password.Length < 6)
        {
            throw new WeakPasswordException();
        }

        if (registeredUsers.Contains(login))
        {
            throw new LoginAlreadyExistsException(login);
        }

        registeredUsers.Add(login);
        Console.WriteLine($"Успешная регистрация: {login}");
    }

    public void ShowUsers()
    {
        Console.WriteLine("\nЗАРЕГИСТРИРОВАННЫЕ ПОЛЬЗОВАТЕЛИ");
        foreach (var user in registeredUsers)
        {
            Console.WriteLine($"- {user}");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("РЕГИСТРАЦИЯ");
        Console.WriteLine("Создайте новый аккаунт");

        UserService userService = new UserService();

        bool continueRegistration = true;

        while (continueRegistration)
        {
            userService.ShowUsers();

            Console.Write("\nВведите логин (или 'выход' для завершения): ");
            string login = Console.ReadLine();

            if (login.ToLower() == "выход")
            {
                Console.WriteLine("Регистрация завершена!");
                continueRegistration = false;
                break;
            }

            Console.Write("Введите пароль (минимум 6 символов): ");
            string password = Console.ReadLine();

            try
            {
                userService.Register(login, password);
            }
            catch (WeakPasswordException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }
            catch (LoginAlreadyExistsException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();
            Console.Clear();
            Console.WriteLine("РЕГИСТРАЦИЯ");
        }
    }
}