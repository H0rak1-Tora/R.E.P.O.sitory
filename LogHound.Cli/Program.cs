
using LogHound.Core;

Console.WriteLine("=== LogHound ===");

Console.Write("Введите путь к файлу access.log: ");
string? filePath = Console.ReadLine();

if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
{
    Console.WriteLine("Файл не найден!");
    return;
}

int validCount = 0;
int invalidCount = 0;

foreach (string line in File.ReadLines(filePath))
{
    LogEntry? entry = LogParser.Parse(line);

    if (entry == null)
    {
        invalidCount++;
        continue;
    }

    validCount++;

    Console.WriteLine($"IP: {entry.Ip}");
    Console.WriteLine($"Time: {entry.Time}");
    Console.WriteLine($"Method: {entry.Method}");
    Console.WriteLine($"Path: {entry.Path}");
    Console.WriteLine($"Status: {entry.Status}");
    Console.WriteLine("--------------------------");
}

Console.WriteLine("=== Результат обработки ===");
Console.WriteLine($"Успешно обработано: {validCount}");
Console.WriteLine($"Ошибочных строк: {invalidCount}");
