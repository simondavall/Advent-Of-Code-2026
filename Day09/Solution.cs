#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj
#:package Microsoft.Extensions.ObjectPool@11.0.1

using System.Buffers;
using System.Diagnostics;
using AocHelper;
using Debugger = AocHelper.Debugger;
using Microsoft.Extensions.ObjectPool;

namespace Aoc.Day09;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 9: Peaceful Parlor ##",
        AdventOfCode = "https://adventofcode.com/2026/day/9",
        ExpectedPartOne = 8048844179,
        ExpectedPartTwo = 8753653269
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }
    
    private static readonly (int dr, int dc) Top = (-1, 0);
    private static readonly (int dr, int dc) Right = (0, 1);
    private static readonly (int dr, int dc) Bottom = (1, 0);
    private static readonly (int dr, int dc) Left = (0, -1);
    
    private static readonly (int dr, int dc)[] Directions = [Top, Right, Bottom, Left];

    private static readonly Dictionary<char, (int score, (int r, int c)[] access)> Traces = new() {
        ['F'] = (5, [Bottom, Right]),
        ['7'] = (7, [Bottom, Left]),
        ['L'] = (11, [Top, Right]),
        ['J'] = (13, [Top, Left]),
        ['|'] = (2, [Top, Bottom]),
        ['-'] = (3, [Left, Right])
    };

    private static readonly Dictionary<(int r, int c), char[]> TraceAccessFrom = new() {
        [Top] = ['L', 'J', '|'],
        [Right] = ['F', 'L', '-'],
        [Bottom] = ['F', '7', '|'],
        [Left] = ['J', '7', '-']
    };

    //              (-1, 0)
    //     (0, -1) ----|---- ( 0, 1)
    //              ( 1, 0)
    
    private static readonly Dictionary<(char, (int r, int c)), char[]> FromNeighbourIncompatible = new() {
        [('F', Top)] = ['F', '7', '-'],
        [('F', Right)] = ['F', 'L', '-'],
        [('F', Bottom)] = ['F', '7', '|'],
        [('F', Left)] = ['F', 'L', '|'],

        [('7', Top)] = ['F', '7', '-'],
        [('7', Right)] = ['J', '7', '|'],
        [('7', Bottom)] = ['F', '7', '|'],
        [('7', Left)] = ['J', '7', '-'],

        [('L', Top)] = ['L', 'J', '|'],
        [('L', Right)] = ['L', 'F', '-'],
        [('L', Bottom)] = ['L', 'J', '-'],
        [('L', Left)] = ['L', 'F', '|'],

        [('J', Top)] = ['J', 'L', '|'],
        [('J', Right)] = ['J', '7', '|'],
        [('J', Bottom)] = ['J', 'L', '-'],
        [('J', Left)] = ['J', '7', '-'],

        [('|', Top)] = ['F', '7', '-'],
        [('|', Right)] = ['F', 'L', '-'],
        [('|', Bottom)] = ['J', 'L', '-'],
        [('|', Left)] = ['J', '7', '-'],

        [('-', Top)] = ['J', 'L', '|'],
        [('-', Right)] = ['J', '7', '|'],
        [('-', Bottom)] = ['F', '7', '|'],
        [('-', Left)] = ['F', 'L', '|'],
    };
    
    private static char[][] _grid = [];
    private static Dictionary<(int r, int c), char[]> _possibles = [];
    private static int _fullCircuitLength = 0;
    
    private static Result PartOne(string input)
    {
        _grid = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToGrid();
        _possibles = PartiallyCompleteGrid();
        
        //Print.PrintGrid(_grid);
        
        return CalculateScore();
    }
    
    
    private static Result PartTwo(string input)
    {
        _nextPointCache = new();
        
        _fullCircuitLength = 0;
        int height = _grid.Length;
        int width = _grid[0].Length;
        for (int r = 0; r < height; r++)
            for (int c = 0; c < width; c++)
                _fullCircuitLength += _grid[r][c] == '#' ? 0 : 1;
        
        int iteration = 0;
        bool progressMade = true;
        while (progressMade) {
            progressMade = false;
            iteration++;
            foreach (var current in _possibles.Where(x => x.Value.Length == 2)) {
                ((int r, int c) location, char[] traces) = (current.Key, current.Value);
                (char trace1, char trace2) = (traces[0], traces[1]);
            
                char[][] grid1 = RentGridCopy(_grid);
                var (visited1, success1) = TryPossibility(trace1, location, grid1);
                ReturnGridCopy(grid1, _grid.Length);
            
                char[][] grid2 = RentGridCopy(_grid);
                var (visited2, success2) = TryPossibility(trace2, location, grid2);
                ReturnGridCopy(grid2, _grid.Length);

                if (!success1 && !success2)
                    throw new UnreachableException($"Placement of {trace1} and {trace2} lead to incompatible grids. Oops");
                
                if (success1 & !success2) {
                    foreach ((int r, int c, char trace) in visited1)
                        _grid[r][c] = trace;
                    progressMade = true;
                    break;
                } 
                
                if (!success1 && success2) {
                    foreach ((int r, int c, char trace) in visited2)
                        _grid[r][c] = trace;
                    progressMade = true;
                    break;
                }

                var commonEntries = visited1.Intersect(visited2).ToList();
                if (commonEntries.Count != 0) {
                    foreach ((int r, int c, char trace) in commonEntries) {
                        _grid[r][c] = trace;
                    }
                    progressMade = true;
                }

                if (progressMade)
                    break;
            }
            // todo: Improvement, make PartiallyComp use possibilities rather than loop the whole grid.
            _possibles = PartiallyCompleteGrid();
            if (_possibles.Count == 0)
                break;
        }
        
        //PrintGrid(_grid);

        return CalculateScore();;
    }

    private static (HashSet<(int r, int c, char trace)> visited, bool success) TryPossibility(char candidateTrace, (int r, int c) location, char[][] grid)
    {
        HashSet<(int r, int c, char trace)> visited = [];
        var q = new PriorityQueue<(int, int, char), int>();
        q.Enqueue((location.r, location.c, candidateTrace), 0);
        
        while (q.Count > 0) {
            if (!q.TryDequeue(out var current, out var depth))
                throw new UnreachableException();
            (int r, int c, char trace) = current;
            
            grid[r][c] = trace;
            visited.Add((r, c, trace));
            
            foreach ((int dr, int dc)  in Directions) {
                var (nr, nc) = (r + dr, c + dc);
                if (!IsInBounds(nr, nc, _grid) || grid[nr][nc] != '.')
                    continue;
                
                char forcedTrace = GetForcedPlacement((nr, nc), grid);
                if (forcedTrace == '\0')
                    continue;
                
                if (!_possibles[(nr, nc)].Contains(forcedTrace)) {
                    // we have an impossible situation therefore the original trace char was not correct.
                    // We should probably return false here.
                    Console.WriteLine($"We found an incompatible forced trace {forcedTrace} at {(r, c)}");
                    return ([], false);
                }
                
                q.Enqueue((nr, nc, forcedTrace), depth + 1);
            }
        }
        
        foreach ((int r, int c, char trace) in visited) {
            var (dr, dc) = Traces[trace].access[0];
            var (nr, nc) = (r + dr, c + dc);
            var (pr, pc) = (r, c);
            HashSet<(int, int)> seen = [(r, c)];
            while (true) {
                if (grid[nr][nc] == '.')
                    break;

                if (seen.Add((nr, nc)))
                    ((pr, pc), (nr, nc)) = ((nr, nc), GetNextPoint((nr, nc), (pr, pc), grid[nr][nc]));
                else
                    return seen.Count == _fullCircuitLength ? (visited, true) : ([], false);
            }
        }
        
        return (visited, true);
    }

    private static char GetForcedPlacement((int r, int c) current, char[][] grid)
    {
        List<(int, int)> compatibleNeighbours = [];

        // first check if there are two compatible traces as neighbours
        foreach ((int dr, int dc) in Directions) {
            (int nr, int nc) = (current.r + dr, current.c + dc);
            if (!IsInBounds(nr, nc, _grid) || grid[nr][nc] is '#' or '.')
                continue;
            switch (dr, dc) {
                case (-1, 0): // above
                    if (Traces[grid[nr][nc]].access.Contains(Bottom)) compatibleNeighbours.Add(Top);
                    break;
                case (0, 1): // right
                    if (Traces[grid[nr][nc]].access.Contains(Left)) compatibleNeighbours.Add(Right);
                    break;
                case (1, 0): // down
                    if (Traces[grid[nr][nc]].access.Contains(Top)) compatibleNeighbours.Add(Bottom);
                    break;
                case(0, -1): // left
                    if (Traces[grid[nr][nc]].access.Contains(Right)) compatibleNeighbours.Add(Left);
                    break;
                default:
                    throw new UnreachableException();
            }
        }

        if (compatibleNeighbours.Count == 2)
            return Traces.Single(x => x.Value.access.Contains(compatibleNeighbours[0]) && x.Value.access.Contains(compatibleNeighbours[1])).Key;

        // now add any '.'s that are neighbours to see if there is a forced placement.
        foreach ((int dr, int dc) in Directions) {
            (int nr, int nc) = (current.r + dr, current.c + dc);
            if (!IsInBounds(nr, nc, _grid) || grid[nr][nc] == '#' || grid[nr][nc] != '.')
                continue;
            switch (dr, dc) {
                case (-1, 0): // above
                    if (grid[nr][nc] == '.') compatibleNeighbours.Add(Top);
                    break;
                case (0, 1): // right
                    if (grid[nr][nc] == '.') compatibleNeighbours.Add(Right);
                    break;
                case (1, 0): // down
                    if (grid[nr][nc] == '.') compatibleNeighbours.Add(Bottom);
                    break;
                case(0, -1): // left
                    if (grid[nr][nc] == '.') compatibleNeighbours.Add(Left);
                    break;
                default:
                    throw new UnreachableException();
            }
        }
        
        return compatibleNeighbours.Count == 2 ? 
            Traces.Single(x => x.Value.access.Contains(compatibleNeighbours[0]) && x.Value.access.Contains(compatibleNeighbours[1])).Key 
            : '\0';
    }
    
    /// <summary>
    /// We create many thousand dictionaries in the recursion below, hence creating a dictionary pool so
    /// that instances are reused rather than created each time.
    /// </summary>
    private static readonly DefaultObjectPool<Dictionary<(int r, int c), char>>  Pool = new (
        new DictionaryPoolPolicy<(int r, int c), char>(),
        maximumRetained: 10000
    );
    
    private static Dictionary<(int r, int c), char[]> PartiallyCompleteGrid()
    {
        Dictionary<(int r, int c), char[]> possibles = [];
        int height = _grid.Length;
        int width = _grid[0].Length;

        bool stillAddingItems = true;
        while (stillAddingItems) {
            stillAddingItems = false;
            possibles = [];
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
                        if (!FromNeighbourIncompatible.TryGetValue((neighbour, (dr, dc)), out char[]? incompatibleItems)) continue;
                        foreach (char item in incompatibleItems)
                            candidates.Remove(item);
                    }

                    switch (candidates.Count) {
                        case 1:
                            _grid[r][c] = candidates[0];
                            stillAddingItems = true;
                            break;
                        case > 1:
                            possibles[(r, c)] = candidates.ToArray();
                            break;
                        case 0:
                            // no possibilities for (r, c) in the current configuration
                            return [];
                        default:
                            throw new UnreachableException($"No solution available for location ({r},{c})");
                    }
                }
            }
        }

        return possibles;
    }

    private static long CalculateScore()
    {
        int height = _grid.Length;
        int width = _grid[0].Length;
        
        long score = 0;
        for (int r = 0; r < height; r++) {
            for (int c = 0; c < width; c++) {
                char trace = _grid[r][c];
                if (trace is '.' or '#') continue;
                score += (1 + r + 1000 * c) * (long)Traces[trace].score;
            }
        }

        return score;
    }

    private static Dictionary<((int, int), (int, int), char), (int, int)> _nextPointCache = new();
    
    private static (int r, int c) GetNextPoint((int r, int c) current, (int r, int c) prev, char trace)
    {
        if (_nextPointCache.ContainsKey((current, prev, trace)))
            return _nextPointCache[(current, prev, trace)];
        (int, int) nextPoint = trace switch {
            'J' => current.r == prev.r ? (current.r - 1, current.c) : (current.r, current.c - 1),
            'L' => current.r == prev.r ? (current.r - 1, current.c) : (current.r, current.c + 1),
            'F' => current.r == prev.r ? (current.r + 1, current.c) : (current.r, current.c + 1),
            '7' => current.r == prev.r ? (current.r + 1, current.c) : (current.r, current.c - 1),
            '|' => current.r > prev.r ? (current.r + 1, current.c) : (current.r - 1, current.c),
            '-' => current.c > prev.c ? (current.r, current.c + 1) : (current.r, current.c - 1),
            _ => throw new UnreachableException()
        };
        _nextPointCache[(current, prev, trace)] = nextPoint;
        return nextPoint;
    }
    
    private static char[][] RentGridCopy(char[][] original)
    {
        var copy = ArrayPool<char[]>.Shared.Rent(original.Length);

        for (int r = 0; r < original.Length; r++) {
            copy[r] = ArrayPool<char>.Shared.Rent(original[r].Length);
            original[r].AsSpan().CopyTo(copy[r]);
        }

        return copy;
    }

    private static void ReturnGridCopy(char[][] copy, int rows)
    {
        for (int r = 0; r < rows; r++)
            ArrayPool<char>.Shared.Return(copy[r]);

        ArrayPool<char[]>.Shared.Return(copy, clearArray: true);
    }
    
    private static bool IsInBounds(int r, int c, char[][] grid)
    {
        return r >= 0 && r < grid.Length && c >= 0 && c < grid[0].Length;
    }
}