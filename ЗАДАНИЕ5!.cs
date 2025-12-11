using System;
using System.Collections.Generic;

// Задание 5: Библиотека — книга уже выдана
class BookAlreadyTakenException : Exception
{
    public string BookName { get; }
    public string Reader { get; }

    public BookAlreadyTakenException(string bookName, string reader)
        : base($"Книга '{bookName}' уже выдана читателю: {reader}")
    {
        BookName = bookName;
        Reader = reader;
    }
}

class Library
{
    private Dictionary<string, string> books = new Dictionary<string, string>
    {
        ["Как отчислиться и получать стипендию"] = null,
        ["Как подружиться с Огурцовым"] = null,
        ["Бебра"] = "Бараняк",
        ["Как аккуратно прогуливать пары"] = null,
        ["Огурцы"] = "Максим Сергеевич"
    };

    public void ShowBooks()
    {
        Console.WriteLine("\nКНИГИ В БИБЛИОТЕКЕ");
        foreach (var book in books)
        {
            string status = book.Value == null ? "Доступна" : $"Выдана: {book.Value}";
            Console.WriteLine($"{book.Key} - {status}");
        }
    }

    public void TakeBook(string bookName, string reader)
    {
        Console.WriteLine($"\nЧитатель '{reader}' берет книгу '{bookName}'");

        if (!books.ContainsKey(bookName))
        {
            Console.WriteLine($"Книги '{bookName}' нет в библиотеке");
            return;
        }

        if (books[bookName] != null)
        {
            throw new BookAlreadyTakenException(bookName, books[bookName]);
        }

        books[bookName] = reader;
        Console.WriteLine($"Книга '{bookName}' выдана читателю: {reader}");
    }

    public void ReturnBook(string bookName)
    {
        Console.WriteLine($"\nВозвращаем книгу '{bookName}'");

        if (!books.ContainsKey(bookName))
        {
            Console.WriteLine($"Книги '{bookName}' нет в библиотеке");
            return;
        }

        if (books[bookName] == null)
        {
            Console.WriteLine($"Книга '{bookName}' уже в библиотеке");
            return;
        }

        string reader = books[bookName];
        books[bookName] = null;
        Console.WriteLine($"Книга '{bookName}' возвращена от читателя: {reader}");
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("ЗАДАНИЕ 5: БИБЛИОТЕКА");
        Console.WriteLine("Управление книгами в библиотеке\n");

        Library library = new Library();
        bool libraryOpen = true;

        while (libraryOpen)
        {
            library.ShowBooks();

            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1 Взять книгу");
            Console.WriteLine("2 Вернуть книгу");
            Console.WriteLine("0 Выйти из библиотеки");

            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.Write("Введите название книги: ");
                        string bookToTake = Console.ReadLine();

                        Console.Write("Введите ваше имя: ");
                        string readerName = Console.ReadLine();

                        if (!string.IsNullOrEmpty(bookToTake) && !string.IsNullOrEmpty(readerName))
                        {
                            library.TakeBook(bookToTake, readerName);
                        }
                        else
                        {
                            Console.WriteLine("Некорректный ввод!");
                        }
                        break;

                    case "2":
                        Console.Write("Введите название книги для возврата: ");
                        string bookToReturn = Console.ReadLine();

                        if (!string.IsNullOrEmpty(bookToReturn))
                        {
                            library.ReturnBook(bookToReturn);
                        }
                        else
                        {
                            Console.WriteLine("Некорректный ввод!");
                        }
                        break;

                    case "0":
                        Console.WriteLine("До свидания!");
                        libraryOpen = false;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
            catch (BookAlreadyTakenException e)
            {
                Console.WriteLine($"Ошибка: {e.Message}");
            }

            if (libraryOpen)
            {
                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();
                Console.Clear();
                Console.WriteLine("БИБЛИОТЕКА");
            }
        }
    }
}