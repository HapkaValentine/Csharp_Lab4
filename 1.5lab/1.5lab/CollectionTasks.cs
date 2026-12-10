using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
public static class CollectionTasks
{
    public const int MaxListLength = 30;
    public const int MinElement = -1000;
    public const int MaxElement = 1000;
    public const int MaxMenuSize = 20;
    public const int MaxVisitors = 10;
    public const int MaxDishLength = 30;
    public const int MaxTextLength = 5000;
    public const string DefaultTextFile = "text.txt";
    public const int MaxParticipants = 100;
    public const int MaxSurnameLength = 20;
    public const int MaxFirstNameLength = 15;
    public const int ScoresCount = 4;
    public const int MaxScore = 10;
    public const string DefaultParticipantsFile = "participants.txt";
    private const int MaxSum = ScoresCount * MaxScore;
    private const int WinnersCount = 3;
    private static readonly HashSet<char> Consonants = new("бвгджзйклмнпрстфхцчшщ");
    public static void InsertSorted(List<int> l1, List<int> l2)
    {
        ArgumentNullException.ThrowIfNull(l1);
        ArgumentNullException.ThrowIfNull(l2);

        if (ReferenceEquals(l1, l2))
        {
            throw new ArgumentException("Списки L1 и L2 должны быть разными объектами.");
        }

        if (!IsSortedAscending(l1) || !IsSortedAscending(l2))
        {
            throw new ArgumentException("Оба списка должны быть упорядочены по возрастанию.");
        }

        int insertCount = l2.Count;
        int i = l1.Count - 1;
        int j = insertCount - 1;
        int k = l1.Count + insertCount - 1;

        for (int n = 0; n < insertCount; n++)
        {
            l1.Add(0);
        }

        while (j >= 0)
        {
            if (i >= 0 && l1[i] > l2[j])
            {
                l1[k] = l1[i];
                i--;
            }
            else
            {
                l1[k] = l2[j];
                j--;
            }

            k--;
        }
    }

    public static int CountEqualNeighbors(LinkedList<int> list)
    {
        ArgumentNullException.ThrowIfNull(list);

        int count = 0;
        LinkedListNode<int>? node = list.First?.Next;

        while (node != null && node.Next != null)
        {
            if (node.Previous != null && node.Previous.Value == node.Next.Value)
            {
                count++;
            }

            node = node.Next;
        }

        return count;
    }

    public static HashSet<string> OrderedByAll(HashSet<string> menu, List<HashSet<string>> orders)
    {
        ArgumentNullException.ThrowIfNull(menu);
        ArgumentNullException.ThrowIfNull(orders);

        if (orders.Count == 0)
        {
            throw new ArgumentException("Нужен хотя бы один посетитель.", nameof(orders));
        }

        HashSet<string> result = [.. menu];

        for (int i = 0; i < orders.Count && result.Count > 0; i++)
        {
            result.IntersectWith(orders[i]);
        }

        return result;
    }

    public static HashSet<string> OrderedBySome(HashSet<string> menu, List<HashSet<string>> orders)
    {
        ArgumentNullException.ThrowIfNull(menu);
        ArgumentNullException.ThrowIfNull(orders);

        HashSet<string> result = [];

        for (int i = 0; i < orders.Count; i++)
        {
            result.UnionWith(orders[i]);
        }

        result.IntersectWith(menu);

        return result;
    }

    public static HashSet<string> OrderedByNone(HashSet<string> menu, List<HashSet<string>> orders)
    {
        ArgumentNullException.ThrowIfNull(menu);
        ArgumentNullException.ThrowIfNull(orders);

        HashSet<string> result = [.. menu];

        for (int i = 0; i < orders.Count && result.Count > 0; i++)
        {
            result.ExceptWith(orders[i]);
        }

        return result;
    }

    public static void CreateTextFile(string path, string text)
    {
        File.WriteAllText(path, text, Encoding.UTF8);
    }

    public static List<char> ConsonantsInExactlyOneWord(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        HashSet<char> inOneWord = [];
        HashSet<char> inSeveralWords = [];
        HashSet<char> wordConsonants = [];

        for (int i = 0; i <= text.Length; i++)
        {
            if (i < text.Length && char.IsLetter(text[i]))
            {
                char letter = char.ToLowerInvariant(text[i]);

                if (Consonants.Contains(letter))
                {
                    wordConsonants.Add(letter);
                }
            }
            else
            {
                RegisterWord(wordConsonants, inOneWord, inSeveralWords);
                wordConsonants.Clear();
            }
        }

        List<char> result = [.. inOneWord];
        result.Sort();

        return result;
    }

    public static void FillParticipantsFile(string path)
    {
        int count = ReadInt("Количество участников", 1, MaxParticipants);
        List<string> lines = [count.ToString()];

        for (int i = 1; i <= count; i++)
        {
            while (true)
            {
                Console.Write($"Участник {i} (Фамилия Имя и {ScoresCount} балла 0..{MaxScore}): ");
                string line = (Console.ReadLine() ?? string.Empty).Trim();

                if (TryParseParticipant(line, out string fullName, out int sum))
                {
                    lines.Add(line);
                    break;
                }

                Console.WriteLine(
                    $"Ошибка: нужно «Фамилия Имя» (до {MaxSurnameLength} и {MaxFirstNameLength} букв) " +
                    $"и {ScoresCount} целых балла от 0 до {MaxScore}.");
            }
        }

        File.WriteAllLines(path, lines, Encoding.UTF8);
    }

    public static List<string> FindTopParticipants(string path)
    {
        Dictionary<int, List<string>> bySum = [];

        using (StreamReader reader = new(path, Encoding.UTF8))
        {
            string? header = reader.ReadLine();

            if (!int.TryParse(header, out int count) || count < 1 || count > MaxParticipants)
            {
                throw new InvalidDataException(
                    $"Первая строка файла должна содержать число участников от 1 до {MaxParticipants}.");
            }

            for (int i = 1; i <= count; i++)
            {
                string? line = reader.ReadLine();

                if (line == null || !TryParseParticipant(line, out string fullName, out int participantSum))
                {
                    throw new InvalidDataException($"Строка {i + 1} файла содержит некорректные данные.");
                }

                if (!bySum.TryGetValue(participantSum, out List<string>? group))
                {
                    group = [];
                    bySum.Add(participantSum, group);
                }

                group.Add(fullName);
            }
        }

        List<string> result = [];
        int taken = 0;

        for (int sum = MaxSum; sum >= 0 && taken < WinnersCount; sum--)
        {
            if (!bySum.TryGetValue(sum, out List<string>? names))
            {
                continue;
            }

            for (int i = 0; i < names.Count; i++)
            {
                result.Add($"{names[i]} ({sum})");
            }

            taken += names.Count;
        }

        return result;
    }

    private static void RegisterWord(
        HashSet<char> wordConsonants,
        HashSet<char> inOneWord,
        HashSet<char> inSeveralWords)
    {
        foreach (char letter in wordConsonants)
        {
            if (inSeveralWords.Contains(letter))
            {
                continue;
            }

            if (!inOneWord.Add(letter))
            {
                inOneWord.Remove(letter);
                inSeveralWords.Add(letter);
            }
        }
    }

    private static bool TryParseParticipant(string line, out string fullName, out int sum)
    {
        fullName = string.Empty;
        sum = 0;

        string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 2 + ScoresCount)
        {
            return false;
        }

        bool isNameValid = parts[0].Length <= MaxSurnameLength
            && parts[1].Length <= MaxFirstNameLength
            && IsLettersOnly(parts[0])
            && IsLettersOnly(parts[1]);

        if (!isNameValid)
        {
            return false;
        }

        int total = 0;

        for (int i = 2; i < parts.Length; i++)
        {
            if (!int.TryParse(parts[i], out int score) || score < 0 || score > MaxScore)
            {
                return false;
            }

            total += score;
        }

        fullName = $"{parts[0]} {parts[1]}";
        sum = total;

        return true;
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

    private static bool IsLettersOnly(string text)
    {
        for (int i = 0; i < text.Length; i++)
        {
            if (!char.IsLetter(text[i]) && text[i] != '-')
            {
                return false;
            }
        }

        return true;
    }
}
