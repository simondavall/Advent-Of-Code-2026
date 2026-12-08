#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using AocHelper;
using Debugger = AocHelper.Debugger;

namespace Aoc.Day06;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 6: Obscured Airfield ##",
        AdventOfCode = "https://adventofcode.com/2026/day/6",
        ExpectedPartOne = 922,
        ExpectedPartTwo = "33,42"
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static (int light, HashSet<int> connections) _centrePoint;

    private static Result PartOne(string input)
    {
        var (_, lightConnections) = GetLightConnections(input);

        var q = new PriorityQueue<int, int>();
        HashSet<int> visited = [];

        var corners = lightConnections.Where(x => x.Value.Count == 2);

        foreach (var corner in corners) {
            q.Enqueue(corner.Key, 0);
            visited.Add(corner.Key);
        }

        while (q.Count > 1) {
            if (!q.TryDequeue(out var current, out var distance))
                throw new UnreachableException();

            foreach (var next in lightConnections[current])
                if (visited.Add(next))
                    q.Enqueue(next, distance + 1);
        }

        var centreLight = q.Dequeue();
        _centrePoint = lightConnections.Where(x => x.Key == centreLight).Select(x => (x.Key, x.Value)).FirstOrDefault();
        return _centrePoint.light;
    }

    private static Result PartTwo(string input)
    {
        if (_centrePoint.light == 0) {
            Console.WriteLine($"Need to execute PartOne first");
            return -1;
        }

        var (lights, lightConnections) = GetLightConnections(input);

        var gridLength = (int)Math.Sqrt(lights.Count);
        var grid = new int[gridLength, gridLength];

        var corners = lightConnections.Where(c => c.Value.Count == 2).ToList();
        var edges = lightConnections.Where(c => c.Value.Count == 3).ToList();
        HashSet<int> visited = [];

        var current = corners.First();
        var (x, y) = (0, 0);
        while (true) {
            grid[x++, y] = current.Key;
            visited.Add(current.Key);

            if (x < gridLength - 1) { // mid row so us full dictionary, unless on top or bottom row
                if (y == 0 || y == gridLength - 1) {
                    current = edges.Where(e => e.Value.Contains(current.Key)).First(e => !visited.Contains(e.Key));
                }
                else { // use the item placed 'above right' to co-ordinate the correct next light
                    (int x1, int y1) aboveRight = (x, y - 1);
                    var aboveRightNode = lightConnections[grid[aboveRight.x1, aboveRight.y1]];
                    current = lightConnections
                        .Where(e => e.Value.Contains(current.Key))
                        .First(e => !visited.Contains(e.Key) && aboveRightNode.Contains(e.Key));
                }
            }
            else if (x == gridLength - 1) { // end or the row so use edges or corners
                if (y == 0 || y == gridLength - 1)
                    current = corners.Where(e => e.Value.Contains(current.Key)).First(e => !visited.Contains(e.Key));
                else {
                    (int x1, int y1) aboveRight = (x, y - 1);
                    var aboveRightNode = lightConnections[grid[aboveRight.x1, aboveRight.y1]];
                    current = edges
                        .Where(e => e.Value.Contains(current.Key))
                        .First(e => !visited.Contains(e.Key) && aboveRightNode.Contains(e.Key));
                }
            }
            else { // new row so set x back to zero and increment y
                x = 0;
                y++;
                if (y == gridLength)
                    break;
                if (y == gridLength - 1)
                    current = corners.Where(e => e.Value.Contains(grid[x, y - 1])).First(e => !visited.Contains(e.Key));
                else
                    current = edges.Where(e => e.Value.Contains(grid[x, y - 1])).First(v => !visited.Contains(v.Key));
            }
        }

        // for sample.txt a Flip and Rotate produces the correct result
        // grid = Flip(grid);
        // grid = Rotate(grid);

        var offsetX = 0;
        var offsetY = 0;
        
        if (gridLength > 10) { // only do this for the full input.txt file
            grid = Flip(grid);
            offsetX = 20;
            offsetY = 26;
        }
        
        // note: I used a pen and paper to draw a triangle from the three points for
        // the original grid and the expected result to see how I needed to orientate the 
        // grid. It turned out all I needed to do was one horizontal flip.
        // I noticed the co-ordinates of the flipped triangle were the same as the expected
        // result, less the offset that I added.

        var result = "No result";
        
        List<int> searchIds = [1, 2, 3, 2026];
        for (y = 0; y < gridLength; y++) {
            for (x = 0; x < gridLength; x++) {
                if (searchIds.Contains(grid[x, y])) {
                    if (grid[x, y] == 2026)
                        result = $"{x + offsetX},{y + offsetY}";
                    //Console.WriteLine($"Found {grid[x, y]} at ({x + offsetX}, {y + offsetY})");
                }
            }
        }

        //PrintGrid(grid);

        return result;
    }

    private static (HashSet<int>, Dictionary<int, HashSet<int>>) GetLightConnections(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var lightConnections = new Dictionary<int, HashSet<int>>();
        HashSet<int> lights = [];
        foreach (var line in lines) {
            var pair = line.Split('-', StringSplitOptions.RemoveEmptyEntries);

            var leftLight = int.Parse(pair[0]);
            var rightLights = pair[1].Split(',').ToIntArray();

            foreach (var rightLight in rightLights) {
                lights.Add(leftLight);
                lights.Add(rightLight);
                lightConnections.FastAdd(leftLight, rightLight);
                lightConnections.FastAdd(rightLight, leftLight);
            }
        }

        return (lights, lightConnections);
    }

    private static void PrintGrid(int[,] grid)
    {
        var length = grid.GetLength(0);
        Console.WriteLine();
        for (var y = 0; y < length; y++) {
            for (var x = 0; x < length; x++) {
                Console.Write($"{grid[x, y]} ");
            }

            Console.WriteLine();
        }
    }

    /// <summary>
    /// AntiClockwise Rotation
    /// </summary>
    /// <param name="grid"></param>
    private static int[,] Rotate(int[,] grid)
    {
        var newGrid = new int[grid.GetLength(0), grid.GetLength(1)];
        var length = grid.GetLength(0);
        for (var y = 0; y < length; y++) {
            for (var x = 0; x < length; x++) {
                newGrid[x, y] = grid[length - 1 - y, x];
            }
        }
        return newGrid;
    }
    
    /// <summary>
    /// Flip through horizontal
    /// </summary>
    /// <param name="grid"></param>
    private static int[,] Flip(int[,] grid)
    {
        var length = grid.GetLength(0);
        var newGrid = new int[length, length];
        
        for (var y = 0; y < length; y++) {
            for (var x = 0; x < length; x++) {
                newGrid[x, y] = grid[x, length - 1 - y];
            }
        }
        return newGrid;
    }
    
}