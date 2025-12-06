using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> lines) {
    var result = 0L;
    foreach (var problem in ReadInputs(lines))
    {
        result += SolveProblem(problem.col, problem.op);
    }

    return result;
}

long SolvePart2(IEnumerable<string> lines) {
    var result = 0L;
    foreach (var problem in ReadInputsPart2(lines))
    {
        result += SolveProblem(problem.col, problem.op);
    }

    return result;
}

long SolveProblem(List<long> column, string op)
{
    if (op == "+")
    {
        return column.Sum();
    }
    else
    {
        return column.Aggregate((a, b) => a * b);
    }
}

IEnumerable<(List<long> col, string op)> ReadInputs(IEnumerable<string> lines)
{
    var input = lines.ToList();
    var ops = input[^1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var numbers = input[..^1].Select(ParseUtils.GetNumbers).ToList();

    for (var i = 0; i < numbers[0].Count; i++)
    {
        var column = new List<long>();
        for (var j = 0; j < numbers.Count; j++)
        {
            column.Add(numbers[j][i]);
        }
        yield return (column, ops[i]);
    }
}

IEnumerable<(List<long> col, string op)> ReadInputsPart2(IEnumerable<string> lines)
{
    var map = new Map2D(lines.ToList());

    var numbers = new List<long>();
    for (var col = map.Width - 1; col >= 0; col--)
    {
        var column = new string(map.GetCol(col));
        if (string.IsNullOrWhiteSpace(column)) continue;
        var num = long.Parse(column[..^1]);
        numbers.Add(num);

        if (column[^1] != ' ')
        {
            yield return (numbers, column[^1..]);
            numbers = new List<long>();
        }
    }
}

if (args.Length == 0) {
    EnableLogging = true;
} else {
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}
