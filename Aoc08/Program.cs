using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> lines) {
    var points = ReadInput(lines);
    // Each point is its own circuit initially
    var circuits = Enumerable.Range(0, points.Count).ToList();
    var sizes = new Dictionary<int, long>(circuits.Select(n => new KeyValuePair<int, long>(n, 1L)));

    var connections = GetOrderedConnections(points);

    var bound = points.Count < 50 ? 10 : 1000; // hack for sample
    for (var n = 0; n < bound; n++)
    {
        var connection = connections[n];
        Log("Join", points[connection.from], points[connection.to], connection.dist2);
        JoinCircuits(circuits, sizes, circuits[connection.from], circuits[connection.to]);
    }

    var result = 1L;
    foreach (var circuitSize in sizes.Values.OrderDescending().Take(3))
    {
        Log("CircuitSize", circuitSize);
        result *= circuitSize;
    }
    return result;
}

long SolvePart2(IEnumerable<string> lines) {
    var points = ReadInput(lines);
    // Each point is its own circuit initially
    var circuits = Enumerable.Range(0, points.Count).ToList();
    var sizes = new Dictionary<int, long>(circuits.Select(n => new KeyValuePair<int, long>(n, 1L)));

    var connections = GetOrderedConnections(points);

    for (var n = 0; n < connections.Count; n++)
    {
        var connection = connections[n];
        var combined = JoinCircuits(circuits, sizes, circuits[connection.from], circuits[connection.to]);
        Log("Join", points[connection.from], points[connection.to], combined);
        if (combined == points.Count)
        {
            var from = points[connection.from];
            var to = points[connection.to];
            return from.X * to.X;
        }
    }

    return -1;
}

List<(int from, int to, long dist2)> GetOrderedConnections(List<Point3D> points)
{
    var result = new List<(int from, int to, long dist2)>();
    for (var from = 0; from < points.Count; from++)
    {
        for (var to = from + 1; to < points.Count; to++)
        {
            result.Add((from, to, Dist2(points[from], points[to])));
        }
    }

    result.Sort((left, right) => Math.Sign(left.dist2 - right.dist2));

    return result;
}

long JoinCircuits(List<int> circuits, Dictionary<int, long> sizes, int circuit1, int circuit2)
{
    if (circuit1 == circuit2)
    {
        return 0;
    }

    var combined = Math.Min(circuit1, circuit2);
    var other = Math.Max(circuit1, circuit2);

    var combinedSize = sizes[combined] + sizes[other];
    sizes[combined] = combinedSize;
    sizes.Remove(other);

    for (var i = 0; i < circuits.Count; i++)
    {
        if (circuits[i] == other)
            circuits[i] = combined;
    }

    return combinedSize;
}

long Dist2(Point3D a, Point3D b)
{
    return (a.X - b.X)*(a.X - b.X)
        + (a.Y - b.Y)*(a.Y - b.Y)
        + (a.Z - b.Z)*(a.Z - b.Z);
}

List<Point3D> ReadInput(IEnumerable<string> lines)
{
    var result = new List<Point3D>();
    foreach (var line in lines)
    {
        var nums = ParseUtils.GetNumbers(line);
        result.Add(new Point3D(nums[0], nums[1], nums[2]));
    }

    return result;
}

if (args.Length == 0) {
    EnableLogging = true;
} else {
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}

public record Point3D(long X, long Y, long Z);
