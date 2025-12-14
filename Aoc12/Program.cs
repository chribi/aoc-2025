using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> lines) {
    var (shapes, regions) = ReadInput(lines);
    var shapeFill = shapes.Select(shape => shape.Positions().Count(p => shape[p] == '#')).ToArray();

    var count = 0;
    foreach (var region in regions)
    {
        var regionArea = region.Width * region.Height;

        if (TotalFilledArea(region, shapeFill) >= regionArea) continue;

        // all shapes fit into a 3x3
        var totalShapeCount = region.ShapeCounts.Sum();
        var blockWidth = region.Width / 3;
        var blockHeight = region.Height / 3;
        if (blockWidth * blockHeight >= totalShapeCount)
        {
            count++;
            continue;
        }

        // TODO, but not actually ...
        Log("Hard region:", region);
    }

    return count;
}

long TotalFilledArea(Region r, int[] shapeFill)
{
    var result = 0L;
    for (var i = 0; i < shapeFill.Length; i++)
    {
        result += shapeFill[i] * r.ShapeCounts[i];
    }
    return result;
}

(List<Map2D> Shapes, List<Region> Regions) ReadInput(IEnumerable<string> lines)
{
    var shapes = new List<Map2D>();
    var current = new List<string>();
    foreach (var line in lines)
    {
        if (line == "")
        {
            current.RemoveAt(0);
            shapes.Add(new Map2D(current));
            current.Clear();
        }
        else
        {
            current.Add(line);
        }
    }

    var regions = current.Select(ReadRegion).ToList();
    return (shapes, regions);
}

Region ReadRegion(string line)
{
    var nums = ParseUtils.GetNumbers(line);
    var width = nums[0];
    var height = nums[1];
    var shapeCounts = nums[2..].ToArray();
    return new Region(width, height, shapeCounts);
}

if (args.Length == 0) {
    EnableLogging = true;
    // var part1Cases = new (string, int)[] {
    //     ("1", 1),
    // };
    // TestUtils.Test("SolvePart1Line", SolvePart1Line, part1Cases);
} else {
    Utils.AocMain(args, SolvePart1);
    // Utils.AocMain(args, Utils.SolveLineByLine(SolvePart1Line));
}

record class Region(long Width, long Height, long[] ShapeCounts);
