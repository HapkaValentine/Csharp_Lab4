using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("===== Лабораторная работа №4. Задания 1-5 =====");
            Console.WriteLine("1. Задание 1.3 - List: вставка упорядоченного списка");
            Console.WriteLine("2. Задание 2.3 - LinkedList: элементы с равными соседями");
            Console.WriteLine("3. Задание 3.3 - HashSet: блюда и посетители");
            Console.WriteLine("4. Задание 4.3 - HashSet: согласные, входящие ровно в одно слово (файл)");
            Console.WriteLine("5. Задание 5.3 - Dictionary: многоборье (файл)");
            Console.WriteLine("0. Выход");

            int choice = ReadInt("Выберите пункт", 0, 5);
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case 1:
                        RunInsertSorted();
                        break;
                    case 2:
                        RunCountEqualNeighbors();
                        break;
                    case 3:
                        RunOrders();
                        break;
                    case 4:
                        RunConsonants();
                        break;
                    case 5:
                        RunParticipants();
                        break;
                    default:
                        isRunning = false;
                        Console.WriteLine("Работа завершена.");
                        break;
                }
            }
            catch (Exception exception) when (
                exception is IOException
                or UnauthorizedAccessException
                or InvalidDataException)
            {
                Console.WriteLine($"Ошибка работы с файлом: {exception.Message}");
            }
        }
    }

    private static void RunInsertSorted()
    {
        Console.WriteLine("--- Задание 1.3. Вставка L2 в L1 с сохранением порядка ---");

        List<int> l1 = ReadIntList("Список L1 (по возрастанию)", CollectionTasks.MaxListLength, true);
        List<int> l2 = ReadIntList("Список L2 (по возрастанию)", CollectionTasks.MaxListLength, true);

        CollectionTasks.InsertSorted(l1, l2);

        Console.WriteLine($"Результат L1: {string.Join(" ", l1)}");
    }

    private static void RunCountEqualNeighbors()
    {
        Console.WriteLine("--- Задание 2.3. Элементы с равными соседями ---");

        LinkedList<int> list = new(ReadIntList("Список L", CollectionTasks.MaxListLength, false));

        Console.WriteLine($"Количество элементов с равными соседями: {CollectionTasks.CountEqualNeighbors(list)}");
    }

    private static void RunOrders()
    {
        Console.WriteLine("--- Задание 3.3. Блюда и посетители ---");

        HashSet<string> menu = ReadDishes("Меню (блюда через запятую)", null, CollectionTasks.MaxMenuSize, false);
        int visitorsCount = ReadInt("Количество посетителей", 1, CollectionTasks.MaxVisitors);
        List<HashSet<string>> orders = [];

        for (int i = 1; i <= visitorsCount; i++)
        {
            orders.Add(ReadDishes(
                $"Посетитель {i}: заказанные блюда через запятую (Enter - ничего)",
                menu,
                menu.Count,
                true));
        }

        Console.WriteLine();
        Console.WriteLine($"Заказывали все посетители:   {FormatSet(CollectionTasks.OrderedByAll(menu, orders))}");
        Console.WriteLine($"Заказывал хотя бы один:      {FormatSet(CollectionTasks.OrderedBySome(menu, orders))}");
        Console.WriteLine($"Не заказывал никто:          {FormatSet(CollectionTasks.OrderedByNone(menu, orders))}");
    }

    private static void RunConsonants()
    {
        Console.WriteLine("--- Задание 4.3. Согласные, входящие ровно в одно слово ---");

        string path = ReadPath("Файл с текстом", CollectionTasks.DefaultTextFile);
        bool needCreate = !File.Exists(path);

        if (!needCreate)
        {
            needCreate = ReadYesNo("Файл уже существует. Записать в него новый текст?");
        }

        if (needCreate)
        {
            CollectionTasks.CreateTextFile(path, ReadMultilineText());
            Console.WriteLine($"Текст записан в файл {path}.");
        }

        string text = File.ReadAllText(path, Encoding.UTF8);
        List<char> letters = CollectionTasks.ConsonantsInExactlyOneWord(text);

        if (letters.Count == 0)
        {
            Console.WriteLine("Таких букв нет.");
        }
        else
        {
            Console.WriteLine($"Результат: {string.Join(" ", letters)}");
        }
    }

    private static void RunParticipants()
    {
        Console.WriteLine("--- Задание 5.3. Многоборье: три лучших участника ---");

        string path = ReadPath("Файл с участниками", CollectionTasks.DefaultParticipantsFile);
        bool needFill = !File.Exists(path);

        if (!needFill)
        {
            needFill = ReadYesNo("Файл уже существует. Заполнить его заново?");
        }

        if (needFill)
        {
            CollectionTasks.FillParticipantsFile(path);
            Console.WriteLine($"Данные записаны в файл {path}.");
        }

        List<string> top = CollectionTasks.FindTopParticipants(path);

        Console.WriteLine("Лучшие участники (с учётом равных баллов):");

        for (int i = 0; i < top.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {top[i]}");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");
            string? line = Console.ReadLine();

            if (int.TryParse(line, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
        }
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (да/нет): ");
            string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (answer == "да" || answer == "д")
            {
                return true;
            }

            if (answer == "нет" || answer == "н")
            {
                return false;
            }

            Console.WriteLine("Ошибка: введите «да» или «нет».");
        }
    }

    private static List<int> ReadIntList(string prompt, int maxCount, bool mustBeSorted)
    {
        while (true)
        {
            Console.Write(
                $"{prompt}, числа через пробел " +
                $"({CollectionTasks.MinElement}..{CollectionTasks.MaxElement}, до {maxCount} шт.): ");
            string line = (Console.ReadLine() ?? string.Empty).Trim();
            string[] tokens = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (tokens.Length == 0 || tokens.Length > maxCount)
            {
                Console.WriteLine($"Ошибка: нужно от 1 до {maxCount} чисел.");
                continue;
            }

            List<int> result = [];
            bool isValid = true;

            for (int i = 0; i < tokens.Length && isValid; i++)
            {
                if (int.TryParse(tokens[i], out int value)
                    && value >= CollectionTasks.MinElement
                    && value <= CollectionTasks.MaxElement)
                {
                    result.Add(value);
                }
                else
                {
                    isValid = false;
                }
            }

            if (!isValid)
            {
                Console.WriteLine(
                    $"Ошибка: каждое число должно быть целым от {CollectionTasks.MinElement} до {CollectionTasks.MaxElement}.");
                continue;
            }

            if (mustBeSorted && !IsSortedAscending(result))
            {
                Console.WriteLine("Ошибка: числа должны идти по возрастанию (равные допускаются).");
                continue;
            }

            return result;
        }
    }

    private static HashSet<string> ReadDishes(
        string prompt,
        HashSet<string>? menu,
        int maxCount,
        bool allowEmpty)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string line = (Console.ReadLine() ?? string.Empty).Trim();

            if (line.Length == 0)
            {
                if (allowEmpty)
                {
                    return [];
                }

                Console.WriteLine("Ошибка: список не может быть пустым.");
                continue;
            }

            string[] parts = line.Split(',');
            HashSet<string> result = [];
            string? error = null;

            for (int i = 0; i < parts.Length && error == null; i++)
            {
                string dish = parts[i].Trim().ToLowerInvariant();

                if (dish.Length == 0 || dish.Length > CollectionTasks.MaxDishLength || !IsWordText(dish))
                {
                    error = $"некорректное название «{parts[i].Trim()}» " +
                        $"(буквы, пробел, дефис, до {CollectionTasks.MaxDishLength} символов)";
                }
                else if (menu != null && !menu.Contains(dish))
                {
                    error = $"блюда «{dish}» нет в меню";
                }
                else
                {
                    result.Add(dish);
                }
            }

            if (error == null && result.Count > maxCount)
            {
                error = $"слишком много блюд (не более {maxCount})";
            }

            if (error != null)
            {
                Console.WriteLine($"Ошибка: {error}.");
                continue;
            }

            return result;
        }
    }

    private static string ReadPath(string prompt, string defaultPath)
    {
        while (true)
        {
            Console.Write($"{prompt} (Enter - {defaultPath}): ");
            string line = (Console.ReadLine() ?? string.Empty).Trim();

            if (line.Length == 0)
            {
                return defaultPath;
            }

            if (line.IndexOfAny(Path.GetInvalidPathChars()) < 0)
            {
                return line;
            }

            Console.WriteLine("Ошибка: путь содержит недопустимые символы.");
        }
    }

    private static string ReadMultilineText()
    {
        while (true)
        {
            Console.WriteLine("Введите текст на русском языке. Пустая строка - конец ввода.");
            StringBuilder text = new();
            bool isTooLong = false;

            while (!isTooLong)
            {
                string line = Console.ReadLine() ?? string.Empty;

                if (line.Trim().Length == 0)
                {
                    break;
                }

                if (text.Length + line.Length > CollectionTasks.MaxTextLength)
                {
                    isTooLong = true;
                }
                else
                {
                    text.AppendLine(line);
                }
            }

            if (isTooLong)
            {
                Console.WriteLine($"Ошибка: текст длиннее {CollectionTasks.MaxTextLength} символов.");
            }
            else if (!HasLetter(text.ToString()))
            {
                Console.WriteLine("Ошибка: в тексте должна быть хотя бы одна буква.");
            }
            else
            {
                return text.ToString();
            }
        }
    }

    private static string FormatSet(HashSet<string> set)
    {
        if (set.Count == 0)
        {
            return "нет";
        }

        List<string> items = [.. set];
        items.Sort();

        return string.Join(", ", items);
    }

    private static bool IsSortedAscending(List<int> list)
    {
        for (int i = 1; i < list.Count; i++)
        {
            if (list[i - 1] > list[i])
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsWordText(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (!char.IsLetter(text[i]) && text[i] != '-' && text[i] != ' ')
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasLetter(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (char.IsLetter(text[i]))
            {
                return true;
            }
        }

        return false;
    }
}
