using System;
using System.Globalization;
using System.Text;

public static class Program
{
    private const int MaxOffset = 1000;
    private static readonly CultureInfo RuCulture = new("ru-RU");
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = RuCulture;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("===== Лабораторная работа №4. Задания 6 и 7 (Point) =====");
            Console.WriteLine("1. Задание 6.3 - класс Point: конструкторы, методы доступа, DistanceTo");
            Console.WriteLine("2. Задание 7.3 - перегрузка операций для Point");
            Console.WriteLine("0. Выход");

            int choice = ReadInt("Выберите пункт", 0, 2);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    RunTask6();
                    break;
                case 2:
                    RunTask7();
                    break;
                default:
                    isRunning = false;
                    Console.WriteLine("Работа завершена.");
                    break;
            }
        }
    }

    private static void RunTask6()
    {
        Console.WriteLine("--- Задание 6.3. Класс Point ---");

        Console.WriteLine("1) Конструктор по умолчанию Point():");
        Point origin = new();
        Console.WriteLine($"   {origin}");

        Console.WriteLine("2) Конструктор Point(x, y):");
        Point first = ReadPoint("Первая точка");
        Console.WriteLine($"   {first}");

        Console.WriteLine("3) Конструктор копирования Point(Point):");
        Point copy = new(first);
        Console.WriteLine($"   копия = {copy}");

        Console.WriteLine("4) Методы SetX и SetY (меняем копию, оригинал не должен измениться):");
        copy.SetX(ReadDouble("Новое X для копии", -Point.MaxCoordinate, Point.MaxCoordinate));
        copy.SetY(ReadDouble("Новое Y для копии", -Point.MaxCoordinate, Point.MaxCoordinate));
        Console.WriteLine($"   копия = {copy}, оригинал = {first}");
        Console.WriteLine($"   GetX() = {copy.GetX()}, GetY() = {copy.GetY()}");

        Console.WriteLine("5) Метод DistanceTo:");
        Point second = ReadPoint("Вторая точка");
        double distance = first.DistanceTo(second);
        Console.WriteLine($"   расстояние от {first} до {second} = {distance:0.####}");

        Console.WriteLine("6) Защита полей от некорректных значений:");

        try
        {
            first.SetX(double.NaN);
            Console.WriteLine("   значение принято (так быть не должно)");
        }
        catch (ArgumentOutOfRangeException exception)
        {
            Console.WriteLine($"   перехвачено {exception.GetType().Name}: значение NaN отклонено");
        }
    }

    private static void RunTask7()
    {
        Console.WriteLine("--- Задание 7.3. Перегрузка операций ---");

        Point p = ReadPoint("Точка p");
        Point q = ReadPoint("Точка q");
        int n = ReadInt("Целое число n", -MaxOffset, MaxOffset);

        Console.WriteLine();
        Console.WriteLine($"p = {p}, q = {q}, n = {n}");

        try
        {
            Point incremented = p;
            incremented++;
            Console.WriteLine($"p++  -> {incremented} (исходная p = {p})");

            Point decremented = p;
            decremented--;
            Console.WriteLine($"p--  -> {decremented} (исходная p = {p})");

            int whole = (int)p;
            Console.WriteLine($"(int)p     = {whole}  (целая часть X)");

            double y = p;
            Console.WriteLine($"double y = p -> {y}  (координата Y)");

            double distance = p + q;
            Console.WriteLine($"p + q      = {distance:0.####}  (расстояние между точками)");

            Point right = p + n;
            Console.WriteLine($"p + n      = {right}");

            Point left = n + p;
            Console.WriteLine($"n + p      = {left}");
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine(
                $"Результат вышел за допустимые границы координат (±{Point.MaxCoordinate}).");
        }
    }

    private static Point ReadPoint(string title)
    {
        Console.WriteLine($"{title}:");
        double x = ReadDouble("  X", -Point.MaxCoordinate, Point.MaxCoordinate);
        double y = ReadDouble("  Y", -Point.MaxCoordinate, Point.MaxCoordinate);

        return new Point(x, y);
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

    private static double ReadDouble(string prompt, double min, double max)
    {
        while (true)
        {
            Console.Write($"{prompt} [{min}..{max}]: ");
            string? line = Console.ReadLine();

            if (line != null)
            {
                line = line.Trim().Replace('.', ',');

                if (double.TryParse(line, NumberStyles.Float, RuCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
            }

            Console.WriteLine($"Ошибка: введите число от {min} до {max}.");
        }
    }
}
