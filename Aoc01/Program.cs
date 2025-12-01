using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> lines)
{
    var count = 0;
    var current = 50L;

    foreach (var rot in lines.Select(ToChange))
    {
        current += rot;

        current = (current + 100) % 100;
        if (current == 0) count++;
    }

    return count;
}

long SolvePart2(IEnumerable<string> lines)
{
    var count = 0L;
    var current = 50L;

    foreach (var rot in lines.Select(ToChange))
    {
        var fullRotations = Math.Abs(rot) / 100;
        count += fullRotations;

        var last = current;

        current += rot % 100;
        if (current >= 100) count++;
        if (current <= 0 && last > 0) count++;

        current = (current + 100) % 100;
    }

    return count;
}

long ToChange(string rot)
{
    var num = ParseUtils.GetNumbers(rot)[0];
    return rot[0] == 'L' ? -num : num;
}

if (args.Length == 0) {
    EnableLogging = true;
    var sampleInput = "L68,L30,R48,L5,R60,L55,L1,L99,R14,L82";
    TestUtils.TestCase("Part1", s => SolvePart1(s.Split(",")), sampleInput, 3);
    TestUtils.TestCase("Part2", s => SolvePart2(s.Split(",")), sampleInput, 6);

    var otherInput = "L150,R200,L200";
    TestUtils.TestCase("Part2", s => SolvePart2(s.Split(",")), otherInput, 6);
} else {
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}
