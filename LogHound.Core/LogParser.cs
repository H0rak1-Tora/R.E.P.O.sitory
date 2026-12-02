using System.Text.RegularExpressions;
using System.Net;
using System.Globalization;

namespace LogHound.Core;

public static class LogParser
{
    private static readonly Regex LogPattern = new Regex(
        @"^(\S+) - - \[([^\]]+)\] ""(\S+) (\S+) (HTTP/\d\.\d)"" (\d{3}) (\d+)$"
    );

    public static LogEntry? Parse(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        Match match = LogPattern.Match(line);

        if (!match.Success)
        {
            return null;
        }

        string ip = match.Groups[1].Value;
        string date = match.Groups[2].Value;
        string method = match.Groups[3].Value;
        string path = match.Groups[4].Value;
        string statusText = match.Groups[6].Value;

        if (!int.TryParse(statusText, out int status))
        {
            return null;
        }

        if (!IPAddress.TryParse(ip, out _))
        {
            return null;
        }

        string normalizedDate = date.Insert(date.Length - 2, ":");

        if (!DateTimeOffset.TryParseExact(
            normalizedDate,
            "dd/MMM/yyyy:HH:mm:ss zzz",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTimeOffset time))
        {
            return null;
        }

        return new LogEntry
        {
            Ip = ip,
            Time = time,
            Method = method,
            Path = path,
            Status = status
        };
    }
}