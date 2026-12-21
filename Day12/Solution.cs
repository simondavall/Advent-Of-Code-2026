#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using AocHelper;
// ReSharper disable InconsistentNaming

namespace Aoc.Day12;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 12: Unfathomable Workshop ##",
        AdventOfCode = "https://adventofcode.com/2026/day/12",
        ExpectedPartOne = 886941768387302,
        ExpectedPartTwo = "No Part 2"
    };

    private static readonly (int dr, int dc) Up = (-1, 0);
    private static readonly (int dr, int dc) Right = (0, 1);
    private static readonly (int dr, int dc) Down = (1, 0);
    private static readonly (int dr, int dc) Left = (0, -1);

    private static readonly (int dr, int dc)[] Directions = [Up, Right, Down, Left];

    private record Room(char[][] recursive, char[][] mundane, Dictionary<(int dr, int dc), (int r, int c)> openings)
    {
        public Dictionary<(int, int), List<((int r, int c) exit, long pathLength)>> ShortestPaths { get; } = [];
    }
    
    private static int _roomLength;
    private static Dictionary<char, Room> _rooms = [];
    

    private static Result PartOne(string input)
    {
        _cache = [];
        _rooms = ParseInput(input);
        
        // calculate the shortest paths for each mundane map
        foreach ((char _, Room room) in _rooms) {
            char[][] grid = room.mundane;
            foreach (((int dr, int dc) direction, (int r, int c) opening) in room.openings) {
                HashSet<(int, int)> visited = [];
                List<((int, int), long)> mapShortestPaths = [];
                var q = new PriorityQueue<((int dr, int dc), (int r, int c)), long>();
                q.Enqueue((direction, opening), 0);

                while (q.Count > 0) {
                    if (!q.TryDequeue(out var current, out long pathLength))
                        throw new UnreachableException("Q ran out of stuff");

                    ((int r, int c) delta, (int r, int c)) = current;

                    if (!visited.Add((r, c)))
                        continue;

                    if (room.openings.ContainsValue((r, c)) && pathLength > 0) {
                        mapShortestPaths.Add(((delta.r, delta.c), pathLength));
                        continue;
                    }

                    foreach ((int dr, int dc) in Directions) {
                        var (nr, nc) = (r + dr, c + dc);
                        if (!IsInBounds(nr, nc, grid) || grid[nr][nc] == '#')
                            continue;

                        q.Enqueue(((dr, dc), (nr, nc)), pathLength + 1);
                    }
                }

                room.ShortestPaths.Add(direction, mapShortestPaths);
            }
        }

        List<((int r, int c) exit, long pathLength)> shortPaths = FindShortestPathsAcrossRoom('T', Left, 1, 0);

        return shortPaths[0].pathLength;
    }

    private static Result PartTwo(string input)
    {
        return "No Part 2";
    }
    
    private static Dictionary<(char roomId, (int, int) direction, int level), List<((int r, int c) exit, long pathLength)>> _cache = [];
    
    private static List<((int r, int c) exit, long pathLength)> FindShortestPathsAcrossRoom(char roomId, (int, int) direction, int level, long pathLength)
    {
        if (_cache.ContainsKey((roomId, direction, level)))
            return _cache[(roomId, direction, level)];
        
        Room room = _rooms[roomId];
        if (level > 9) {
            List<((int r, int c), long)> shortestPaths = [];
            foreach (((int r, int c), long length) in _rooms[roomId].ShortestPaths[direction]) {
                shortestPaths.Add(((r, c), length));
            }
            
            _cache.Add((roomId, direction, level), shortestPaths);
            return shortestPaths;
        }

        Dictionary<((int, int), (int, int)), long> visited = [];
        List<((int r, int c) exit, long pathLength)> shortestPathsThatReachedAnExit = [];

        var q = new PriorityQueue<(int, int, (int, int)), long>();
        for (var i = 0; i < room.recursive.Length; i++) {
            (int r, int c) point = GetPoint(i, direction);
            q.Enqueue((point.r, point.c, direction), pathLength);
        }

        while (q.Count > 0) {
            if (!q.TryDequeue(out (int r, int c, (int, int) direction) current, out long depth))
                throw new UnreachableException("Q ran out of stuff");
            
            if (!visited.TryFastAdd(((current.r, current.c), current.direction), depth, out long existingValue)) {
                if (existingValue <= depth)
                    continue;
                visited[((current.r, current.c), current.direction)] = depth;
            }

            var currentRoomId = room.recursive[current.r][current.c];
            var result = FindShortestPathsAcrossRoom(currentRoomId, current.direction, level + 1, pathLength);
            
            foreach (((int dr, int dc), long length) in result) {
                var (nr, nc) = (current.r + dr, current.c + dc);

                if (!IsInBounds(nr, nc, room.recursive)) {
                    shortestPathsThatReachedAnExit.Add(((dr, dc), length + depth));
                    continue;
                }

                if (!IsInBounds(nr, nc, room.recursive))
                    continue;
                q.Enqueue((nr, nc, FlipDirection((dr, dc))), depth + length + 1);
            }
        }

        _cache.Add((roomId, direction, level), shortestPathsThatReachedAnExit);
        
        return shortestPathsThatReachedAnExit;
    }

    private static (int, int) FlipDirection((int r, int c) direction) => (-direction.r, -direction.c);

    private static (int, int) GetPoint(int i, (int dr, int dc) dir) => dir switch {
        (0, -1) => (i, 0),
        (0, 1) => (i, _roomLength - 1),
        (-1, 0) => (0, i),
        (1, 0) => (_roomLength - 1, i),
        _ => throw new ArgumentOutOfRangeException(nameof(dir))
    };

    private static bool IsInBounds(int r, int c, char[][] grid) => r >= 0 && r < grid.Length && c >= 0 && c < grid.Length;

    private static Dictionary<char, Room> ParseInput(string input)
    {
        string[] roomData = input.Split("\n\n\n", StringSplitOptions.RemoveEmptyEntries);

        Dictionary<char, Room> rooms = [];
        foreach (string rm in roomData) {
            string[] data = rm.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);
            Debug.Assert(data.Length == 3);
            char title = data[0][6];
            char[][] recursiveRoom = Grids.CreateGrid(data[1]);
            char[][] mundaneRoom = Grids.CreateGrid(data[2]);
            int roomLength = mundaneRoom.Length;
            Dictionary<(int, int), (int, int)> openings = [];
            for (var r = 0; r < roomLength; r++) {
                if (mundaneRoom[r][0] == '.')
                    openings.Add(Left, (r, 0));
                if (mundaneRoom[0][r] == '.')
                    openings.Add(Up, (0, r));
                if (mundaneRoom[r][roomLength - 1] == '.')
                    openings.Add(Right, (r, roomLength - 1));
                if (mundaneRoom[roomLength - 1][r] == '.')
                    openings.Add(Down, (roomLength - 1, r));
            }

            rooms.Add(title, new Room(recursiveRoom, mundaneRoom, openings));
        }

        _roomLength = rooms.First().Value.recursive[0].Length;
            
        return rooms;
    }

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }
}