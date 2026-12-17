#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using System.Text;
using AocHelper;

namespace Aoc.Day10;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 10: Icy Expanse ##",
        AdventOfCode = "https://adventofcode.com/2026/day/10",
        ExpectedPartOne = 46953553920,
        ExpectedPartTwo = 1083440000
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static readonly (int dr, int dc) Up = (-1, 0);
    private static readonly (int dr, int dc) Right = (0, 1);
    private static readonly (int dr, int dc) Down = (1, 0);
    private static readonly (int dr, int dc) Left = (0, -1);

    private static readonly (int dr, int dc)[] Directions = [Up, Right, Down, Left];

    private static Result PartOne(string input)
    {
        var dataSets = ParseInput(input);

        long total = 1;
        
        foreach (((int, int)[] robots, _, char[][] grid) in dataSets) {
            HashSet<(int, int)> visited = [];
            var mapTotal = 0;
            foreach ((int r, int c) in robots.AsSpan()) {
                var robotShortestPath = 0;
                
                var q = new Queue<(int r, int c, int pathLength)>();
                q.Enqueue((r, c, 0));

                while (q.Count > 0) {
                    var current = q.Dequeue();

                    if (grid[current.r][current.c] == 'S') {
                        robotShortestPath = current.pathLength;
                        break;
                    }

                    foreach ((int dr, int dc) in Directions.AsSpan()) {
                        var (nr, nc) = (current.r + dr, current.c + dc);
                        if (grid[nr][nc] == '#' || !visited.Add((nr, nc)))
                            continue;
                        q.Enqueue((nr, nc, current.pathLength + 1));
                    }
                }
                mapTotal += robotShortestPath;
            }
            total *= mapTotal;
        }
        
        return total;
    }
    
    private static Result PartTwo(string input)
    {
        ((int, int)[] robots, (int, int)[] shelters, char[][] grid)[] dataSets = ParseInput(input);

        long total = 1;

        foreach (var (robots, shelters, grid) in dataSets) {
            Dictionary<(int, int), int> distances = CalcDistances(shelters, grid);
            Dictionary<string, int> visited = [];

            var q = new PriorityQueue<((int, int)[], int), int>();
            q.Enqueue((robots, 0), 0);

            var cacheKey = GetCacheKey(robots);
            visited.Add(cacheKey, 0);

            while (q.Count > 0) {
                if (!q.TryDequeue(out var current, out int _))
                    throw new UnreachableException();

                ((int r, int c)[] bots, int pathLength) = current;
                
                cacheKey = GetCacheKey(bots);
                if (pathLength > visited[cacheKey])
                    continue;
                
                var longest = GetLongestDistance(bots, distances);
                if (longest == 0) {
                    total *= pathLength;
                    break;
                }
                
                foreach ((int dr, int dc) in Directions) {
                    var newBots = new (int, int)[bots.Length];
                    for (var i = 0; i < bots.Length; i++) {
                        (int r, int c) = bots[i];
                        (int nr, int nc) = (r + dr, c + dc);
                        newBots[i] = grid[nr][nc] == '#' ? (r, c) : (nr, nc);
                    }

                    cacheKey = GetCacheKey(newBots);
                    if (!visited.TryFastAdd(cacheKey, pathLength + 1, out int existingValue)) {
                        if (existingValue <= pathLength + 1)
                            continue;
                        visited[cacheKey] = pathLength + 1;
                    }
                    
                    int newLongest = GetLongestDistance(newBots, distances);
                    q.Enqueue((newBots, pathLength + 1), pathLength + newLongest);
                }
            }
        }

        return total;
    }

    private static int GetLongestDistance((int, int)[] robots, Dictionary<(int, int), int> distances)
    {
        var longest = 0;
        foreach ((int r, int c) in robots)
            longest = Math.Max(longest, distances[(r, c)]);
        
        return longest;
    }
    
    private static Dictionary<(int, int), int> CalcDistances((int r, int c)[] shelters, char[][] grid)
    {
        Dictionary<(int, int), int> distances = [];
        HashSet<(int, int)> visited = [];
        foreach ((int r, int c) in shelters) {
            var q = new Queue<(int, int, int)>();
            q.Enqueue((r, c, 0));
            visited.Add((r, c));
            
            while (q.Count > 0) {
                (int r, int c, int distance) current = q.Dequeue();

                distances[(current.r, current.c)] = current.distance;

                foreach ((int dr, int dc) in Directions) {
                    var (nr, nc) = (current.r + dr, current.c + dc);
                    if (grid[nr][nc] == '#' || !visited.Add((nr, nc)))
                        continue;

                    q.Enqueue((nr, nc, current.distance + 1));
                }
            }
        }

        return distances;
    }
    
    private static string GetCacheKey((int, int)[] robots)
    {
        var cacheKey = new StringBuilder();
        foreach ((int r, int c) in robots.AsSpan()) {
            cacheKey.Append($"{r},{c},");
        }

        return cacheKey.ToString();
    }
    
    private static ((int, int)[], (int, int)[], char[][])[] ParseInput(string input)
    {
        var grids = new List<((int, int)[], (int, int)[], char[][])>();

        string[] maps = input.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

        foreach (string map in maps) {
            var robots = new List<(int, int)>();
            var shelters = new List<(int, int)>();
            char[][] grid = Grids.CreateGrid(map);
            int height = grid.Length;
            int width = grid[0].Length;

            for (var r = 0; r < height; r++) {
                for (var c = 0; c < width; c++) {
                    if (grid[r][c] == '@')
                        robots.Add((r, c));
                    else if (grid[r][c] == 'S')
                        shelters.Add((r, c));
                }
            }

            grids.Add((robots.ToArray(), shelters.ToArray(), grid.ToArray()));
        }

        return grids.ToArray();
    }
}