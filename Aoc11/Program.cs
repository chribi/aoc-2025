using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> lines) {
    var nodes = ReadInput(lines);

    var memo = new Dictionary<(string, string), long>();
    return CountPathsMemo(nodes, "you", "out", memo);
}

long SolvePart2(IEnumerable<string> lines) {
    var nodes = ReadInput(lines);

    var memo = new Dictionary<(string, string), long>();
    // There are no cycles, so either we need to go dac ==> fft or fft ==> dac
    var fftDac = CountPathsMemo(nodes, "fft", "dac", memo);
    Log("fft => dac", fftDac);
    if (fftDac > 0)
    {
        var svrFft = CountPathsMemo(nodes, "svr", "fft", memo);
        Log("svr => fft", svrFft);

        var dacOut = CountPathsMemo(nodes, "dac", "out", memo);
        Log("dac => out", svrFft);

        return svrFft * fftDac * dacOut;
    }
    else
    {
        var svrDac = CountPathsMemo(nodes, "svr", "dac", memo);
        Log("svr => dac", svrDac);

        var dacFft = CountPathsMemo(nodes, "dac", "fft", memo);
        Log("dac => fft", dacFft);

        var fftOut = CountPathsMemo(nodes, "fft", "out", memo);
        Log("fft => out", fftOut);
        return svrDac * dacFft * fftOut;
    }
}

long CountPathsMemo(Dictionary<string, List<string>> nodes, string from, string to, Dictionary<(string, string), long> memo)
{
    if (from == to) return 1;
    if (memo.TryGetValue((from, to), out var memoResult)) return memoResult;

    if (from == "out") return 0;
    var result = nodes[from].Sum(succ => CountPathsMemo(nodes, succ, to, memo));
    memo[(from, to)] = result;
    return result;
}

Dictionary<string, List<string>> ReadInput(IEnumerable<string> lines)
{
    var result = new Dictionary<string, List<string>>();
    foreach (var line in lines)
    {
        var parts = line.Replace(":", "").Split(' ');
        var node = parts[0];
        var succ = parts[1..].ToList();
        result.Add(node, succ);
    }

    return result;
}

if (args.Length == 0) {
    EnableLogging = true;
} else {
    // !!! Sample input for part 1 and 2 is different
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}
