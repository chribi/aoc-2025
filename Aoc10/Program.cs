using LibAoc;
using static LibAoc.LogUtils;

using PatternDb = System.Collections.Generic.Dictionary<int,
      System.Collections.Generic.List<(int Presses, int[] Joltage)>>;
using MemoTable = System.Collections.Generic.Dictionary<(int, long), long>;

long SolvePart1Line(string line)
{
    var (goal, buttons, _) = ReadProblem(line);

    return SolvePart1(goal, buttons);
}

long SolvePart1(int goal, List<int> buttons)
{
    for (var size = 0; size <= buttons.Count; size++)
    {
        foreach (var pressedButtons in SublistsWithSize(buttons, size))
        {
            var (pressResult, _) = EvaluatePresses(pressedButtons, 32);
            if (pressResult == goal)
            {
                Log("Found solution:", goal.ToString("B6"), "Size", size, "Pressed:",
                        string.Join(" ", pressedButtons.Select(b => b.ToString("B6"))));
                return size;
            }
        }
    }

    return -1;
}

IEnumerable<List<int>> SublistsWithSize(List<int> list, int sublistSize, int skip = 0)
{
    var available = list.Count - skip;
    if (available < sublistSize) yield break;

    if (sublistSize == 0)
    {
        yield return new List<int>();
        yield break;
    }

    for (var first = skip; first < list.Count; first++)
    {
        foreach (var sublist in SublistsWithSize(list, sublistSize - 1, first + 1))
        {
            sublist.Add(list[first]);
            yield return sublist;
        }
    }
}

long SolvePart2Line(string line)
{
    var (_, buttons, joltage) = ReadProblem(line);

    var patterns = AvailablePatterns(buttons, joltage.Length);
    var memo = new MemoTable();

    return RecSolve(patterns, memo, joltage);
}

long RecSolve(PatternDb patterns, MemoTable memo, int[] joltage)
{
    var jpattern = GetJoltagePattern(joltage);
    var jhash = GetJoltageHash(joltage);

    Log("Solve for", string.Join(", ", joltage));

    if (memo.TryGetValue((jpattern, jhash), out var result))
    {
        Log("Return cached", result);
        return result;
    }

    if (joltage.Sum() == 0)
    {
        memo[(jpattern, jhash)] = 0;
        return 0;
    }

    if (!patterns.TryGetValue(jpattern, out var useablePatterns))
    {
        Log("no useable patterns", -1);
        memo[(jpattern, jhash)] = -1;
        return -1;
    }

    var min = long.MaxValue;
    foreach (var p in useablePatterns)
    {
        var newJoltage = new int[joltage.Length];
        for (var i = 0; i < joltage.Length; i++)
        {
            newJoltage[i] = (joltage[i] - p.Joltage[i]) / 2;
        }

        if (newJoltage.Any(j => j < 0)) continue;

        var subResult = RecSolve(patterns, memo, newJoltage);
        var total = 2 * subResult + p.Presses;
        if (subResult >= 0 && total < min)
        {
            min = total;
        }
    }

    var finalResult = min == long.MaxValue ? -1 : min;

    Log("Return calculated result", finalResult, min);
    memo[(jpattern, jhash)] = finalResult;
    return finalResult;
}

int GetJoltagePattern(int[] joltage)
{
    var pattern = 0;
    for (var i = 0; i < joltage.Length; i++)
    {
        if (joltage[i] % 2 == 1)
        {
            pattern |= 1 << i;
        }
    }
    return pattern;
}

long GetJoltageHash(int[] joltage)
{
    var q = 137;
    var result = 0;
    foreach (var j in joltage)
    {
        result = result * q + j;
    }

    return result;
}

PatternDb AvailablePatterns(List<int> buttons, int psize)
{
    var result = new PatternDb();
    for (var size = 0; size <= buttons.Count; size++)
    {
        foreach (var buttonSelection in SublistsWithSize(buttons, size))
        {
            var (pattern, joltage) = EvaluatePresses(buttonSelection, psize);
            result.AppendOrSet(pattern, (size, joltage));
        }
    }

    return result;
}

(int pattern, int[] joltage) EvaluatePresses(List<int> buttons, int psize)
{
    var joltage = new int[psize];
    var pattern = 0;
    foreach (var button in buttons)
    {
        pattern ^= button;
        for (var i = 0; i < psize; i++)
        {
            if ((button & (1 << i)) != 0)
            {
                joltage[i]++;
            }
        }
    }

    return (pattern, joltage);
}

(int Goal, List<int> Buttons, int[] Joltage) ReadProblem(string line)
{
    var parts = line.Split(' ');
    var goalString = parts[0][1..^1];
    var goal = 0;
    for (var i = 0; i < goalString.Length; i++)
    {
        if (goalString[i] == '#')
        {
            goal |= 1 << i;
        }
    }

    var buttonCount = parts.Length - 2;
    var buttons = new List<int>(buttonCount);
    for (var btnIdx = 0; btnIdx < buttonCount; btnIdx++)
    {
        var button = 0;
        var lights = ParseUtils.GetNumbers(parts[btnIdx + 1]);
        foreach (var l in lights)
        {
            button |= 1 << (int)l;
        }
        buttons.Add(button);
    }

    var joltageData = ParseUtils.GetNumbers(parts[^1]).Select(n => (int)n).ToArray();

    return (goal, buttons, joltageData);
}

if (args.Length == 0) {
    EnableLogging = true;

    var part1Cases = new (string, long)[] {
        ("[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}", 2),
        ("[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}", 3),
        ("[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}", 2),
    };
    TestUtils.Test("SolvePart1Line", SolvePart1Line, part1Cases);

    var part2Cases = new (string, long)[] {
        ("[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}", 10),
        ("[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}", 12),
        ("[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}", 11),
    };
    TestUtils.Test("SolvePart2Line", SolvePart2Line, part2Cases);

} else {
    Utils.AocMain(args, Utils.SolveLineByLine(SolvePart1Line));
    Utils.AocMain(args, Utils.SolveLineByLine(SolvePart2Line));
}
