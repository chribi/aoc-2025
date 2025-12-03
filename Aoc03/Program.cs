using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1Line(string line) {
    var bank = line.Select(c => (long)(c - '0')).ToArray();
    return SolveMaxJoltage(bank, 2);
}

long SolvePart2Line(string line) {
    var bank = line.Select(c => (long)(c - '0')).ToArray();
    return SolveMaxJoltage(bank, 12);
}

long SolveMaxJoltage(long[] bank, int count)
{
    var result = 0L;
    var remaining = count;
    var start = 0;
    while (remaining > 0)
    {
        // find max in bank[start..^remaining]
        var iMax = start;
        var maxDigit = 0L;
        for (var i = start; i < bank.Length - remaining + 1; i++)
        {
            if (bank[i] > maxDigit)
            {
                maxDigit = bank[i];
                iMax = i;
            }
        }

        result = result * 10 + maxDigit;
        start = iMax + 1;
        remaining--;
    }

    return result;
}

if (args.Length == 0) {
    EnableLogging = true;
    var part1Cases = new (string, long)[] {
        ("987654321111111", 98),
        ("811111111111119", 89),
        ("234234234234278", 78),
        ("818181911112111", 92),
    };
    var part2Cases = new (string, long)[] {
        ("987654321111111", 987654321111),
        ("811111111111119", 811111111119),
        ("234234234234278", 434234234278),
        ("818181911112111", 888911112111),
    };
    TestUtils.Test("SolvePart1Line", SolvePart1Line, part1Cases);
    TestUtils.Test("SolvePart2Line", SolvePart2Line, part2Cases);
} else {
    Utils.AocMain(args, Utils.SolveLineByLine(SolvePart1Line));
    Utils.AocMain(args, Utils.SolveLineByLine(SolvePart2Line));
}
