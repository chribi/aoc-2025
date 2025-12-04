using LibAoc;
using static LibAoc.LogUtils;

int SolvePart1(IEnumerable<string> lines) {
    var map = new Map2D(lines.ToList());
    return map.Positions().Count(p => CanRemove(map, p));
}

int SolvePart2(IEnumerable<string> lines) {
    var map = new Map2D(lines.ToList());
    var removed = 0;
    var cycle = 0;
    var total = 0;
    do
    {
        removed = 0;
        foreach (var p in map.Positions())
        {
            if (CanRemove(map, p))
            {
                map[p] = '.';
                removed++;
            }
        }
        Log(cycle, "Removed ", removed);
        cycle++;
        total += removed;
    }
    while (removed > 0);

    return total;
}

bool CanRemove(Map2D map, Point2D p)
{
    return map[p] == '@' && map.NeighborsDiag(p).Count(nb => map[nb] == '@') < 4;
}

if (args.Length == 0) {
    EnableLogging = true;
} else {
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}
