#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using AocHelper;
using Debugger = AocHelper.Debugger;

namespace Aoc.Day09;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 9: Peaceful Parlor ##",
        AdventOfCode = "https://adventofcode.com/2026/day/9",
        ExpectedPartOne = 8048844179,
        ExpectedPartTwo = 0
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static readonly (int dr, int dc)[] Directions = [(-1, 0), (0, 1), (1, 0), (0, -1)];

    private static readonly Dictionary<char, int> Traces = new() {
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13,
        ['|'] = 2,
        ['-'] = 3
    };

    private static readonly Dictionary<(int r, int c), char[]> TraceAccessFrom = new() {
        [(-1, 0)] = ['L', 'J', '|'],
        [(0, 1)] = ['F', 'L', '-'],
        [(1, 0)] = ['F', '7', '|'],
        [(0, -1)] = ['J', '7', '-']
    };

    //              (-1, 0)
    //     (0, -1) ----|---- ( 0, 1)
    //              ( 1, 0)

    private static readonly Dictionary<(char, (int r, int c)), char[]> TraceNeighbourMatch = new() {
        [('F', (0, -1))] = ['7', 'J', '-'],
        [('F', (-1, 0))] = ['L', 'J', '|'],
        [('F', (0, 1))] = ['7', 'J', '|'],
        [('F', (1, 0))] = ['L', 'J', '-'],

        [('7', (0, 1))] = ['L', 'F', '-'],
        [('7', (-1, 0))] = ['L', 'J', '|'],
        [('7', (0, -1))] = ['L', 'F', '|'],
        [('7', (1, 0))] = ['L', 'J', '-'],

        [('L', (0, -1))] = ['7', 'J', '-'],
        [('L', (1, 0))] = ['F', '7', '|'],
        [('L', (0, 1))] = ['7', 'J', '|'],
        [('L', (-1, 0))] = ['F', '7', '-'],

        [('J', (0, 1))] = ['F', 'L', '-'],
        [('J', (1, 0))] = ['F', '7', '|'],
        [('J', (0, -1))] = ['F', 'L', '|'],
        [('J', (-1, 0))] = ['F', '7', '-'],

        [('|', (-1, 0))] = ['L', 'J', '|'],
        [('|', (1, 0))] = ['F', '7', '|'],
        [('|', (0, -1))] = ['L', 'F', '|'],
        [('|', (0, 1))] = ['J', '7', '|'],

        [('-', (0, 1))] = ['L', 'F', '-'],
        [('-', (0, -1))] = ['J', '7', '-'],
        [('-', (1, 0))] = ['L', 'J', '-'],
        [('-', (-1, 0))] = ['F', '7', '-']
    };

    private static char[][] _grid = [];
    private static Dictionary<(int r, int c), char[]> _possibles = [];
    private static int _fullCircuitLength = 0;
    
    private static Result PartOne(string input)
    {
        _possibles = [];
        //Debugger.Activate();
        _grid = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToGrid();

        int height = _grid.Length;
        int width = _grid[0].Length;

        bool stillAddingItems = true;
        while (stillAddingItems) {
            stillAddingItems = false;
            for (int r = 0; r < height; r++) {
                for (int c = 0; c < width; c++) {
                    if (_grid[r][c] != '.') continue;
                    var candidates = Traces.Keys.ToList();

                    foreach ((int dr, int dc) in Directions) {
                        (int nr, int nc) = (r + dr, c + dc);
                        if (!IsInBounds(nr, nc, _grid) || _grid[nr][nc] == '#') {
                            foreach (char trace in TraceAccessFrom[(dr, dc)])
                                candidates.Remove(trace);
                            continue;
                        }

                        char neighbour = _grid[nr][nc];
                        if (neighbour == '.') continue;
                        if (!TraceNeighbourMatch.TryGetValue((neighbour, (dr, dc)), out char[]? list)) continue;

                        IEnumerable<char> incompatibleItems = Traces.Keys.Except(list);
                        foreach (char item in incompatibleItems)
                            candidates.Remove(item);
                    }

                    switch (candidates.Count) {
                        case 1:
                            _grid[r][c] = candidates[0];
                            stillAddingItems = true;
                            break;
                        case > 1:
                            _possibles[(r, c)] = candidates.ToArray();
                            break;
                        default:
                            throw new UnreachableException($"No solution available for location ({r},{c})");
                    }
                }
            }
        }

        //PrintGrid(_grid);

        
        long tally = 0;
        for (int r = 0; r < height; r++) {
            for (int c = 0; c < width; c++) {
                char trace = _grid[r][c];
                if (trace is '.' or '#') continue;
                tally += (1 + r + (1000 * c)) * (long)Traces[trace];
            }
        }

        return tally;
    }

    private static Result PartTwo(string input)
    {
        _fullCircuitLength = 0;
        _nextPointCache = new();
        _cache = new();
        int height = _grid.Length;
        int width = _grid[0].Length;
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                _fullCircuitLength += _grid[r][c] == '#' ? 0 : 1;

        //Debugger.Activate();
        
        // point 0, 0 will always contain an 'F'
        // so 0,0 and 0,1 will always be connected on the path
        var path = new Dictionary<(int, int), char> { { (0,0), 'F' } };
        FindSinglePath((0, 1), (0, 0), path);
        
        //PrintGrid(_grid);

        long tally = 0;
        for (int r = 0; r < height; r++) {
            for (int c = 0; c < width; c++) {
                char trace = _grid[r][c];
                if (trace is '.' or '#') continue;
                tally += (1 + r + (1000 * c)) * (long)Traces[trace];
            }
        }

        return tally;
    }

    private static HashSet<((int r, int c), (int r, int c), char)> _cache = [];
    private static HashSet<string> _visited = [];
    private static Dictionary<Guid, HashSet<(int, int)>> _trackedPaths = new();

    private static bool FindSinglePath((int r, int c) current, (int r, int c) prev, Dictionary<(int r, int c), char> path)
    {
        while (true) {
            if (path.Count == _fullCircuitLength) {
                for (int r = 0; r < _grid.Length; r++) {
                    for (int c = 0; c < _grid[0].Length; c++) {
                        if (path.ContainsKey((r, c))) _grid[r][c] = path[(r, c)];
                    }
                }

                return true;
            }

            if (path.ContainsKey(current)) return false;
            
            char trace = _grid[current.r][current.c];
            (int, int) diff = (prev.r - current.r, prev.c - current.c);

            if (trace == '#') return false;
            if (trace != '.') {
                if (!TraceCompatible(trace, diff)) return false;
                (int r, int c) nextPoint = GetNextPoint(current, prev, trace);
                path.Add(current, trace);
                (prev, current) = (current, nextPoint);
                continue;
            }
            
            foreach (char possible in _possibles[(current.r, current.c)]) {
                if (!TraceCompatible(possible, diff)) continue;
                (int r, int c) nextPoint = GetNextPoint(current, prev, possible);
                //var nextTrace = _grid[nextPoint.r][nextPoint];
                var newPath = path.ToDictionary();
                newPath.Add(current, possible);
                if (FindSinglePath(nextPoint, current, newPath)) return true;
            }

            return false;
            break;
        }
    }

    private static Dictionary<((int, int), (int, int), char), (int, int)> _nextPointCache = new();

    private static bool TraceCompatible(char trace, (int dr, int dc) from)
    {
        return TraceAccessFrom[from].Contains(trace);
    }
    
    private static (int r, int c) GetNextPoint((int r, int c) current, (int r, int c) prev, char trace)
    {
        if (_nextPointCache.ContainsKey((current, prev, trace)))
            return _nextPointCache[(current, prev, trace)];
        //Console.WriteLine($"GetNextPoint: current:{current}, prev:{prev}, trace:{trace}");
        (int, int) nextPoint = trace switch {
            'J' => current.r == prev.r ? (current.r - 1, current.c) : (current.r, current.c - 1),
            'L' => current.r == prev.r ? (current.r - 1, current.c) : (current.r, current.c + 1),
            'F' => current.r == prev.r ? (current.r + 1, current.c) : (current.r, current.c + 1),
            '7' => current.r == prev.r ? (current.r + 1, current.c) : (current.r, current.c - 1),
            '|' => current.r > prev.r ? (current.r + 1, current.c) : (current.r - 1, current.c),
            '-' => current.c > prev.c ? (current.r, current.c + 1) : (current.r, current.c - 1),
            _ => throw new UnreachableException()
        };
        //Console.WriteLine($"NextPoint: nextPoint:{nextPoint}");
        _nextPointCache[(current, prev, trace)] = nextPoint;
        return nextPoint;
    }
    
    private static bool IsInBounds(int r, int c, char[][] grid)
    {
        return r >= 0 && r < grid.Length && c >= 0 && c < grid[0].Length;
    }
    
    private static void PrintGrid(char[][] grid)
    {
        Console.WriteLine();
        foreach (char[] row in grid) {
            for (int c = 0; c < grid[0].Length; c++)
                Console.Write(row[c]);
            Console.WriteLine();
        }
        Console.WriteLine();
    }
}