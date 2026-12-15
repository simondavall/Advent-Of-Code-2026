namespace AocHelper;

public static class Print
{
    /// <summary>
    /// If a filename is specified the output will be sent to the file as well.
    /// If no absolute path is used, the file will be placed in the current working directory.
    /// </summary>
    /// <param name="grid"></param>
    /// <param name="filename"></param>
    public static void PrintGrid(char[][] grid, string? filename = null)
    {
        if (filename is null) {
            Console.WriteLine();
            WriteGrid(Console.Out, grid);
            Console.WriteLine();
        } else {
            using var writer = File.CreateText(filename);
            WriteGrid(writer, grid);
        }
        return;

        static void WriteGrid(TextWriter writer, char[][] grid)
        {
            foreach (char[] row in grid) {
                writer.Write(row);
                writer.Write('\n');
            }
        }
    }
}