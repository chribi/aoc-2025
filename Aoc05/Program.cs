using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> lines) {
    var (ranges, numbers) = ReadInput(lines);
    return numbers.Count(n => ranges.Any(r => InRange(n, r)));
}

long SolvePart2(IEnumerable<string> lines) {
    var (ranges, _) = ReadInput(lines);

    var merged = new List<(long, long)>();

    foreach (var range in ranges)
    {
        AddRange(merged, range);
    }

    return merged.Sum(r => r.Item2 - r.Item1);
}

void AddRange(List<(long, long)> merged, (long, long) range)
{
    var (min, max) = range;
    for (var i = merged.Count - 1; i >= 0; i--)
    {
        if (max >= merged[i].Item1 && min <= merged[i].Item2)
        {

            min = Math.Min(min, merged[i].Item1);
            max = Math.Max(max, merged[i].Item2);
            merged.RemoveAt(i);
        }
    }

    merged.Add((min, max));
}

// ranges: [min, max)
bool InRange(long num, (long, long) range)
{
    return range.Item1 <= num && num < range.Item2;
}

(List<(long, long)> Ranges, List<long> Numbers) ReadInput(IEnumerable<string> lines)
{
    var blocks = Utils.SplitAtEmptyLines(lines).ToArray();
    var ranges = new List<(long, long)>();
    foreach (var range in blocks[0])
    {
        var nums = ParseUtils.GetNumbers(range);
        ranges.Add((nums[0], 1-nums[1]));
    }

    var numbers = new List<long>();
    foreach (var num in blocks[1])
    {
        numbers.Add(ParseUtils.GetNumbers(num)[0]);
    }

    return (ranges, numbers);
}

if (args.Length == 0) {
    EnableLogging = true;
} else {
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}
