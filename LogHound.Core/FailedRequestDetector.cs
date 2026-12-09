namespace LogHound.Core;

public class FailedRequestDetector
{
    public IReadOnlyList<Finding> Detect(
        IEnumerable<LogEntry> entries,
        ISet<int> codes,
        int threshold,
        TimeSpan window)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(codes);

        if (threshold < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold));
        }

        if (codes.Count == 0)
        {
            return Array.Empty<Finding>();
        }

        var findings = new List<Finding>();

        foreach (var group in entries
            .Where(entry => codes.Contains(entry.Status))
            .GroupBy(entry => entry.Ip))
        {
            var ordered = group.OrderBy(entry => entry.Time).ToList();

            int left = 0;

            for (int right = 0; right < ordered.Count; right++)
            {
                while (left <= right &&
                       ordered[right].Time - ordered[left].Time > window)
                {
                    left++;
                }

                int count = right - left + 1;

                if (count >= threshold)
                {
                    findings.Add(new Finding
                    {
                        Ip = group.Key,
                        Count = count,
                        First = ordered[left].Time,
                        Last = ordered[right].Time
                    });

                    break;
                }
            }
        }

        return findings;
    }
}
