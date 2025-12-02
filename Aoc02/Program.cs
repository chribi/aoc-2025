using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1Line(string line) {
    var ranges = line.Split(",");
    return ranges.Select(InvalidIdSumPart1).Sum();
}

long SolvePart2Line(string line) {
    var ranges = line.Split(",");
    return ranges.Select(InvalidIdSumPart2).Sum();
}

// split range into sub ranges where start and end of range have the same digit length
IEnumerable<(string from, string to)> SplitRange(string range)
{
    var parts = range.Split('-');
    var from = parts[0];
    var to = parts[1];

    for (var l = from.Length; l <= to.Length; l++)
    {
        var subRangeFrom = l == from.Length ? from : '1' + new string('0', l - 1);
        var subRangeTo = l == to.Length ? to : new string('9', l);
        yield return (subRangeFrom, subRangeTo);
    }
}

long InvalidIdSumPart1(string range) {
    return SplitRange(range)
        .Select(r => InvalidIdSumRepeats(r.from, r.to, 2))
        .Sum();
}

long InvalidIdSumPart2(string range) {
    return SplitRange(range)
        .Select(r => InvalidIdSumAllRepeats(r.from, r.to))
        .Sum();
}

long InvalidIdSumAllRepeats(string from, string to)
{
    var result = 0L;
    for (var repeat = 2; repeat <= from.Length; repeat++)
    {
        result += InvalidIdSumRepeats(from, to, repeat, ignoreReducible: true);
    }
    return result;
}

long InvalidIdSumRepeats(string from, string to, int repeats, bool ignoreReducible = false)
{
    if (from.Length != to.Length) throw new ArgumentException("Arguments must have same length");
    if (from.Length % repeats != 0) return 0L;

    var partLength = from.Length / repeats;
    var partFactor = long.Parse('1' + new string('0', partLength));

    var fromNum = long.Parse(from);
    var toNum = long.Parse(to);

    var fromFirstPart = long.Parse(from[.. partLength]);
    var toFirstPart = long.Parse(to[.. partLength]);

    var sum = 0L;
    for (var p = fromFirstPart; p <= toFirstPart; p++)
    {
        // Part 2: filter out invalid IDs as parts otherwise we would
        // count the resulting numbers multiple times.
        // i.e. 222222 would be counted as 22|22|22, 222|222 and 2|2|2|2|2|2
        if (ignoreReducible && IsReducible(p)) continue;
        var num = MakeFullNum(p);
        if (fromNum <= num && num <= toNum)
            sum += num;
    }

    return sum;

    long MakeFullNum(long part)
    {
        var result = 0L;
        for (var i = 0; i < repeats; i++)
        {
            result *= partFactor;
            result += part;
        }
        return result;
    }
}

bool IsReducible(long num)
{
    // Stupid, but fast enough
    return InvalidIdSumAllRepeats(num.ToString(), num.ToString()) > 0;
}

if (args.Length == 0) {
    EnableLogging = true;

    var sampleInput = "11-22,95-115,998-1012,1188511880-1188511890,222220-222224,"
        + "1698522-1698528,446443-446449,38593856-38593862,565653-565659,"
        + "824824821-824824827,2121212118-2121212124";
    TestUtils.TestCase("Part1", SolvePart1Line, sampleInput, 1227775554);
    TestUtils.TestCase("Part2", SolvePart2Line, sampleInput, 4174379265);

    var part1Ranges = new (string, long)[] {
        ("11-22", 33),
        ("100-999", 0),
        ("2121212118-2121212124", 0),
    };

    TestUtils.Test("Part1.Range", InvalidIdSumPart1, part1Ranges);

} else {
    Utils.AocMain(args, Utils.SolveLineByLine(SolvePart1Line));
    Utils.AocMain(args, Utils.SolveLineByLine(SolvePart2Line));
}
