using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> lines) {
    var tiles = ReadInput(lines);
    long maxSize = 0L;
    for (var i = 0; i < tiles.Count - 1; i++) {
        for (var j = i + 1; j < tiles.Count; j++) {
            var size = RectSize(tiles[i], tiles[j]);
            if (size > maxSize) maxSize = size;
        }
    }
    return maxSize;
}

// ugliest solution so far :(
long SolvePart2(IEnumerable<string> lines) {
    var tiles = ReadInput(lines);
    long maxSize = 0L;

    // add empty border around simplified map (makes flood fill easier)
    var xs = tiles.Select(t => t.X)
        .Concat(new long[] { -1, 1_000_000_000 })
        .Order().ToList();
    var ys = tiles.Select(t => t.Y)
        .Concat(new long[] { -1, 1_000_000_000 })
        .Order().ToList();

    var map = new Map2D(xs.Count, ys.Count, '#');

    // draw loop into map
    for (var i = 0; i < tiles.Count - 1; i++) {
        DrawEdge(map, xs, ys, tiles[i], tiles[i+1]);
    }

    DrawEdge(map, xs, ys, tiles[^1], tiles[0]);

    // flood fill with ' ' from corner
    FloodFill(map);

    if (EnableLogging)
        map.Print();

    for (var i = 0; i < tiles.Count - 1; i++) {
        for (var j = i + 1; j < tiles.Count; j++) {
            var size = RectSize(tiles[i], tiles[j]);
            if (size > maxSize && CheckInside(map, xs, ys, tiles[i], tiles[j])) {
                maxSize = size;
            }
        }
    }
    return maxSize;
}

void FloodFill(Map2D map)
{
    var q = new Queue<Point2D>();
    q.Enqueue((0,0));

    while (q.Any())
    {
        var current = q.Dequeue();

        if (map[current] != '#') continue;
        map[current] = ' ';
        foreach (var nb in map.Neighbors(current))
        {
            if (map[nb] == '#')
            {
                q.Enqueue(nb);
            }
        }

    }
}

bool CheckInside(Map2D map, List<long> xs, List<long> ys, Tile corner1, Tile corner2)
{
    var p1 = ToMapCoords(xs, ys, corner1);
    var p2 = ToMapCoords(xs, ys, corner2);
    var left = Math.Min(p1.X, p2.X);
    var right = Math.Max(p1.X, p2.X);
    var top = Math.Min(p1.Y, p2.Y);
    var bottom = Math.Max(p1.Y, p2.Y);

    for (var x = left; x <= right; x++)
    {
        for (var y = top; y <= bottom; y++)
        {
            if (map[(x,y)] == ' ') return false;
        }
    }

    return true;
}

Point2D ToMapCoords(List<long> xs, List<long> ys, Tile t)
{
    var x = xs.IndexOf(t.X);
    var y = ys.IndexOf(t.Y);
    return (x, y);
}

void DrawEdge(Map2D map, List<long> xs, List<long> ys, Tile from, Tile to)
{
    var p0 = ToMapCoords(xs, ys, from);
    var p1 = ToMapCoords(xs, ys, to);
    var (dir, count) = new Line(p0, p1).GetMove();
    for (var i = 0; i <= count; i++)
    {
        map[p0.Move(dir, i)] = 'X';
    }
}

long RectSize(Tile c1, Tile c2) {
    var width = Math.Abs(c1.X - c2.X) + 1;
    var height = Math.Abs(c1.Y - c2.Y) + 1;
    return width * height;
}

List<Tile> ReadInput(IEnumerable<string> lines)
    => lines.Select(ReadLine).ToList();

Tile ReadLine(string line) {
    var nums = ParseUtils.GetNumbers(line);
    return new Tile(nums[0], nums[1]);
}

if (args.Length == 0) {
    EnableLogging = true;
} else {
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}

record struct Tile(long X, long Y);

