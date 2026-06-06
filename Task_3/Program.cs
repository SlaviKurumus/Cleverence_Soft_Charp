using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static readonly Dictionary <string, string> LevelMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["INFORMATION"] = "INFO", ["WARNING"] = "WARN",
        ["INFO"] = "INFO", ["WARN"] = "WARN", ["ERROR"] = "ERROR", ["DEBUG"] = "DEBUG"
    };

    static void Main(string[] args)
    {/*Пример запуска: Task_3.exe input.txt output.txt*/
        string input = args.Length > 0 ? args[0] : "input.txt";
        string output = args.Length > 1 ? args[1] : "output.txt";
        string problems = "problems.txt";

        if (!File.Exists(input))
        {
            Console.WriteLine($"Ошибка: файл '{input}' не найден");
            return;
        }

        var errorLines = new List<string>();
        
        using var reader = new StreamReader(input);
        using var writer = new StreamWriter(output);
        
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            var (date, time, level, method, message) = Parse(line.Trim());
            if (date == default)
                errorLines.Add(line);
            else
                writer.WriteLine($"{date:dd-MM-yyyy}\t{time}\t{LevelMap[level]}\t{method ?? "DEFAULT"}\t{message}");
        }

        if (errorLines.Count > 0)
        {
            File.WriteAllLines(problems, errorLines);
            Console.WriteLine($"Найдено проблемных записей: {errorLines.Count}. Сохранено в '{problems}'");
        }

        Console.WriteLine("Обработка завершена");
    }

    static (DateTime date, string time, string level, string method, string message) Parse(string line)
    {
        // Формат 1: dd.MM.yyyy HH:mm:ss.fff LEVEL message
        var m1 = Regex.Match(line, @"^(\d{2}\.\d{2}\.\d{4})\s+(\d{2}:\d{2}:\d{2}\.\d+)\s+(INFO|INFORMATION|WARN|WARNING|ERROR|DEBUG)\s+(.+)$");
        if (m1.Success && DateTime.TryParseExact(m1.Groups[1].Value, "dd.MM.yyyy", null, DateTimeStyles.None, out var d1))
            return (d1, m1.Groups[2].Value, m1.Groups[3].Value, null, m1.Groups[4].Value);

        // Формат 2: yyyy-MM-dd HH:mm:ss.ffff| LEVEL|id|method| message
        var m2 = Regex.Match(line, @"^(\d{4}-\d{2}-\d{2})\s+(\d{2}:\d{2}:\d{2}\.\d+)\|\s*(INFO|INFORMATION|WARN|WARNING|ERROR|DEBUG)\|\d+\|([^|]+)\|\s*(.+)$");
        if (m2.Success && DateTime.TryParseExact(m2.Groups[1].Value, "yyyy-MM-dd", null, DateTimeStyles.None, out var d2))
            return (d2, m2.Groups[2].Value, m2.Groups[3].Value, m2.Groups[4].Value.Trim(), m2.Groups[5].Value);

        return default;
    }
}