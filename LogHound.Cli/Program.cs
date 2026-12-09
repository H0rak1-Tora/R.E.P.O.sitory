using LogHound.Core;

string? filePath = null;
string codesArgument = "401";
string thresholdArgument = "5";
string windowArgument = "60";

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--codes":
            if (++i >= args.Length)
            {
                Console.WriteLine("Не указаны коды ошибок.");
                return 1;
            }
            codesArgument = args[i];
            break;

        case "--threshold":
            if (++i >= args.Length)
            {
                Console.WriteLine("Не указан порог запросов.");
                return 1;
            }
            thresholdArgument = args[i];
            break;

        case "--window":
            if (++i >= args.Length)
            {
                Console.WriteLine("Не указано временное окно.");
                return 1;
            }
            windowArgument = args[i];
            break;

        default:
            if (args[i].StartsWith("--"))
            {
                Console.WriteLine($"Неизвестный параметр: {args[i]}");
                return 1;
            }

            if (filePath != null)
            {
                Console.WriteLine("Указано несколько файлов.");
                return 1;
            }

            filePath = args[i];
            break;
    }
}

if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
{
    Console.WriteLine("Файл не найден.");
    return 1;
}

var codes = new HashSet<int>();

foreach (string code in codesArgument.Split(','))
{
    if (!int.TryParse(code, out int parsedCode))
    {
        Console.WriteLine("Некорректный код ошибки.");
        return 1;
    }

    codes.Add(parsedCode);
}

if (!int.TryParse(thresholdArgument, out int threshold) || threshold < 1)
{
    Console.WriteLine("Некорректный threshold.");
    return 1;
}

if (!int.TryParse(windowArgument, out int window))
{
    Console.WriteLine("Некорректный window.");
    return 1;
}

var entries = new List<LogEntry>();
int invalidCount = 0;

foreach (string line in File.ReadLines(filePath))
{
    LogEntry? entry = LogParser.Parse(line);

    if (entry == null)
    {
        invalidCount++;
        continue;
    }

    entries.Add(entry);
}

var detector = new FailedRequestDetector();

var findings = detector.Detect(
    entries,
    codes,
    threshold,
    TimeSpan.FromSeconds(window));

Console.WriteLine("=== LogHound ===");
Console.WriteLine($"Успешно обработано: {entries.Count}");
Console.WriteLine($"Ошибочных строк: {invalidCount}");
Console.WriteLine("=== Результат обнаружения ===");

foreach (var finding in findings)
{
    Console.WriteLine($"IP: {finding.Ip}");
    Console.WriteLine($"Количество запросов: {finding.Count}");
    Console.WriteLine($"Первый запрос: {finding.First}");
    Console.WriteLine($"Последний запрос: {finding.Last}");
    Console.WriteLine("--------------------------");
}

return 0;
