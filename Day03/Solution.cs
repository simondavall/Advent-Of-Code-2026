#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

namespace Aoc.Day03;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 3: Foggy Forest ##",
        AdventOfCode = "https://adventofcode.com/2026/day/3",
        ExpectedPartOne = 270,
        ExpectedPartTwo = 821
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static Result PartOne(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var squaresCount = 0;

        for (var i = 0; i < lines.Length - 1; i++)
            for (var j = 0; j < lines.Length - 1; j++) {
                if (lines[i][j] != '#')
                    continue;
                var maxCoord = Math.Max(i, j);
                for (var k = 1; k < lines.Length - maxCoord; k++)
                    if (lines[i][j + k] == '#' && lines[i + k][j] == '#' && lines[i + k][j + k] == '#')
                        squaresCount++;
            }

        return squaresCount;
    }

    private static readonly (int x, int y)[] CurrentSquare = new (int, int)[4];

    private static Result PartTwo(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var squaresCount = 0;

        for (var i = 0; i < lines.Length - 1; i++)
            for (var j = 0; j < lines.Length - 1; j++) {
                if (lines[i][j] != '#')
                    continue;
                var minCoord = Math.Min(i, j);
                var maxSquareSize = lines.Length - minCoord;

                next_square: for (var size = 1; size <= maxSquareSize; size++) {
                    SetCurrentSquare((i, j), size);
                    
                    rotating: for (var rotation = 0; rotation < size; rotation++) {
                        if (rotation > 0) {
                            Rotate(CurrentSquare);
                            // Optimization: if bottom left goes out of bounds stop rotating as it never comes back in bounds
                            if (CurrentSquare[3].y < 0)
                                continue next_square;
                        }

                        foreach (var (x, y) in CurrentSquare)
                            if (!IsInBounds(x, y, lines.Length) || lines[x][y] != '#')
                                continue rotating;

                        squaresCount++;
                    }
                }
            }

        return squaresCount;
    }

    private static readonly (int dx, int dy)[] Vertices = [(0, 0), (0, 1), (1, 1), (1, 0)];

    private static void SetCurrentSquare((int x, int y) start, int size)
    {
        for (var idx = 0; idx < Vertices.Length; idx++)
            CurrentSquare[idx] = (start.x + Vertices[idx].dx * size, start.y + Vertices[idx].dy * size);
    }

    private static readonly (int dx, int dy)[] Rotation = [(0, 0), (1, -1), (0, -2), (-1, -1)];

    private static void Rotate((int x, int y)[] square)
    {
        for (var idx = 0; idx < Rotation.Length; idx++)
            square[idx] = (square[idx].x + Rotation[idx].dx, square[idx].y + Rotation[idx].dy);
    }

    private static void PrintSquare((int x, int y)[] square, string[] grid)
    {
        Console.WriteLine();
        var length = grid.Length;
        for (var x = 0; x < length; x++) {
            for (var y = 0; y < length; y++)
                Console.Write(square.Contains((x, y)) ? 'O' : grid[x][y]);
            Console.WriteLine();
        }
    }

    private static bool IsInBounds(int x, int y, int length)
    {
        return x >= 0 && x < length && y >= 0 && y < length;
    }
}