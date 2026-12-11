﻿using System.Collections.Generic;

HashSet<string> excludedWords = new HashSet<string> { "и", "в", "на" };

Console.Write("Слово для добавления в исключения: ");
string addExclusion = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (excludedWords.Add(addExclusion))
{
    Console.WriteLine("Исключение добавлено");
}
else
{
    Console.WriteLine("Такое исключение уже есть");
}

Console.Write("Слово для удаления из исключений: ");
string removeExclusion = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (excludedWords.Remove(removeExclusion))
{
    Console.WriteLine("Исключение удалено");
}
else
{
    Console.WriteLine("Такого исключения нет");
}

Console.WriteLine($"Количество исключений: {excludedWords.Count}");

Console.Write("Введите текст: ");
string text = Console.ReadLine() ?? "";

string[] words = text.ToLowerInvariant()
    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

Dictionary<string, int> frequencies = new Dictionary<string, int>();

foreach (string word in words)
{
    if (!excludedWords.Contains(word))
    {
        AddWord(frequencies, word);
    }
}

int counted = SumFrequencies(frequencies);

Console.WriteLine();
Console.WriteLine(">>> Анализ слов <<<");
Console.WriteLine();
Console.WriteLine($"Исходная строка: [{text}]");
Console.WriteLine($"Всего слов: {words.Length}");
Console.WriteLine($"Пропущено слов: {words.Length - counted}");
Console.WriteLine($"Учтено слов: {counted}");
Console.WriteLine($"Разных учтённых слов: {frequencies.Count}");
Console.WriteLine();
Console.WriteLine("Частоты слов:");
PrintFrequencies(frequencies);

Console.Write("Слово для поиска: ");
string searchWord = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

if (frequencies.TryGetValue(searchWord, out int occurrences))
{
    Console.WriteLine($"Количество вхождений: {occurrences}");
}
else
{
    Console.WriteLine("Слово не найдено");
}

void PrintFrequencies(Dictionary<string, int> frequencies)
{
    if (frequencies.Count == 0)
    {
        Console.WriteLine("Нет слов для анализа");
        return;
    }

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

int SumFrequencies(Dictionary<string, int> frequencies)
{
    int sum = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        sum += entry.Value;
    }

    return sum;
}

void AddWord(Dictionary<string, int> frequencies, string word)
{
    if (frequencies.TryGetValue(word, out int count))
    {
        frequencies[word] = count + 1;
    }
    else
    {
        frequencies.Add(word, 1);
    }
}
Console.WriteLine();
Console.Write("Минимальная частота (от 1 до 100): ");
int limit = Convert.ToInt32(Console.ReadLine());
int frequentCount = CountFrequentWords(frequencies, limit);
Console.WriteLine($"Слов с частотой не меньше {limit}: {frequentCount}");

int CountFrequentWords(Dictionary<string, int> frequencies, int limit)
{
    int matches = 0;

    foreach (KeyValuePair<string, int> entry in frequencies)
    {
        if (entry.Value >= limit)
        {
            matches++;
        }
    }

    return matches;
}