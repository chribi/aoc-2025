using LibAoc;
using static LibAoc.LogUtils;

long SolvePart1(IEnumerable<string> line) {
    var rows = line.ToList();
    var startRow = rows[0];
    var beams = new bool[startRow.Length];
    for (var i = 0; i < startRow.Length; i++)
    {
        beams[i] = startRow[i] == 'S';
    }
    var splitCount = 0;

    foreach (var row in rows)
    {
        for (var i = 0; i < beams.Length; i++)
        {
            if (beams[i] && row[i] == '^')
            {
                splitCount++;
                beams[i - 1] = true;
                beams[i + 1] = true;
                beams[i] = false;
            }
        }
    }

    return splitCount;
}

long SolvePart2(IEnumerable<string> line) {
    var rows = line.ToList();
    var numCols = rows[0].Length;
    var nextRowTimelines = Enumerable.Repeat(1L, numCols).ToArray();
    var timelines = new long[numCols];
    for (var row = rows.Count - 1; row >= 0; row--)
    {
        var curRow = rows[row];
        for (var col = 0; col < numCols; col++)
        {
            if (curRow[col] == '^')
            {
                timelines[col] = nextRowTimelines[col - 1] + nextRowTimelines[col + 1];
            }
            else
            {
                timelines[col] = nextRowTimelines[col];
            }
        }

        for (var col = 0; col < numCols; col++)
        {
            nextRowTimelines[col] = timelines[col];
        }
    }

    return timelines[rows[0].IndexOf('S')];
}

if (args.Length == 0) {
    EnableLogging = true;
} else {
    Utils.AocMain(args, SolvePart1);
    Utils.AocMain(args, SolvePart2);
}
