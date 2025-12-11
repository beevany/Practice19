using System;
// Задание 1: Банкомат
class NotEnoughMoneyException : Exception
{
    public decimal Balance { get; }
    public decimal Amount { get; }

    public NotEnoughMoneyException(decimal balance, decimal amount)
        : base($"Недостаточно средств! Баланс: {balance}, нужно: {amount}")
    {
        Balance = balance;
        Amount = amount;
    }
}

class WrongPinException : Exception
{
    public int AttemptsLeft { get; }

    public WrongPinException(int attemptsLeft)
        : base($"Неверный PIN! Осталось попыток: {attemptsLeft}")
    {
        AttemptsLeft = attemptsLeft;
    }
}

class ATM
{
    private decimal balance = 500;
    private const int CorrectPin = 1234;
    private int pinAttempts = 3;

    public void ShowBalance()
    {
        Console.WriteLine($"Текущий баланс: {balance}");
    }

    public void Withdraw(decimal amount)
    {
        Console.WriteLine($"\nПытаемся снять {amount}");

        if (amount <= 0)
        {
            throw new Exception("Сумма должна быть больше 0!");
        }

        if (amount > balance)
        {
            throw new NotEnoughMoneyException(balance, amount);
        }

        balance -= amount;
        Console.WriteLine($"Успешно! Снято: {amount}");
        
    }

    public bool EnterPin()
    {
        while (pinAttempts > 0)
        {
            Console.Write($"\nВведите PIN (попыток осталось: {pinAttempts}): ");

            if (int.TryParse(Console.ReadLine(), out int enteredPin))
            {
                Console.WriteLine($"Ввод PIN: {enteredPin:0000}");

                if (enteredPin == CorrectPin)
                {
                    Console.WriteLine("PIN верный!");
                    pinAttempts = 3; 
                    return true;
                }
                else
                {
                    pinAttempts--;
                    if (pinAttempts > 0)
                    {
                        throw new WrongPinException(pinAttempts);
                    }
                    else
                    {
                        throw new Exception("Карта заблокирована!");
                    }
                }
            }
            else
            {
                Console.WriteLine("✗ Ошибка: нужно ввести число!");
                pinAttempts--;
                if (pinAttempts == 0)
                {
                    throw new Exception("Карта заблокирована!");
                }
            }
        }

        throw new Exception("Карта заблокирована!");
    }
}

class Program
{
    static void Main()
    {
        ATM atm = new ATM();

        Console.WriteLine("БАНКОМАТ");
        atm.ShowBalance();

        Console.WriteLine("\nВВОД PIN");
        bool pinCorrect = false;

        try
        {
            while (!pinCorrect)
            {
                try
                {
                    pinCorrect = atm.EnterPin();
                }
                catch (WrongPinException e)
                {
                    Console.WriteLine($"Ошибка: {e.Message}");
                }
                catch (Exception e) when (e.Message == "Карта заблокирована!")
                {
                    Console.WriteLine($"Ошибка: {e.Message}");
                    return;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Ошибка: {e.Message}");
            return;
        }

        
        Console.WriteLine("\nОПЕРАЦИИ СО СЧЕТОМ");

        bool continueOperations = true;
        while (continueOperations)
        {
            atm.ShowBalance();
            Console.Write("\nВведите сумму для снятия (или 0 для выхода): ");

            if (decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                if (amount == 0)
                {
                    Console.WriteLine("Спасибо, что воспользовались нашим банкоматом!");
                    continueOperations = false;
                }
                else
                {
                    try
                    {
                        atm.Withdraw(amount);
                    }
                    catch (NotEnoughMoneyException e)
                    {
                        Console.WriteLine($"Ошибка: {e.Message}");
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine($"Ошибка: {e.Message}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Ошибка: нужно ввести число!");
            }
        }
    }
}