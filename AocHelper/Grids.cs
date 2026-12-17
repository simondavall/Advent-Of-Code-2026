namespace AocHelper;

public static class Grids
{
    public static char[][] CreateGrid(string map)
    {
        string[] lines = map.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        int height = lines.Length;
        int width = lines[0].Length;
        char[][] grid = new char[height][];
        for (int r = 0; r < height; r++) {
            grid[r] = new char[width];
            lines[r].AsSpan().CopyTo(grid[r]);
        }

        return grid;
    }
}