#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:include Matrix.cs
#:project ../AocHelper/AocHelper.csproj

using System.Diagnostics;
using System.Numerics;
using AocHelper;

namespace Aoc.Day07;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new() {
        Title = "\n## Day 7: Lava Flows ##",
        AdventOfCode = "https://adventofcode.com/2026/day/7",
        ExpectedPartOne = "17803,19883",
        ExpectedPartTwo = "15163,11709"
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0) {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private sealed record Direct(Vector2 Coord);
    private sealed record Relative(Vector2 Offset, string From);
    private sealed record Between(string A, string B);
    private union Instruction(Direct, Relative, Between);
    private record Location(string Name, Instruction Instruction);
    private static Dictionary<string, Vector2> _resolvedLocations = [];
    
    private static Result PartOne(string input)
    {
        _resolvedLocations = [];
        List<Location> locations = ParseInput(input);
        
        while (true) {
            int previousCount = _resolvedLocations.Count;
            foreach ((string name, Instruction instruction) in locations) {
                if (_resolvedLocations.ContainsKey(name)) continue;

                switch (instruction) {
                    case Direct d:
                        _resolvedLocations.Add(name, d.Coord);
                        break;
                    
                    case Relative r:
                        if (_resolvedLocations.TryGetValue(r.From, out Vector2 loc ))
                            _resolvedLocations.Add(name, loc + r.Offset);
                        break;
                    case Between b:
                        if (_resolvedLocations.TryGetValue(b.A, out Vector2 first) && _resolvedLocations.TryGetValue(b.B, out Vector2 second))
                            _resolvedLocations.Add(name, (first + second) / 2);
                        break;
                    default:
                        throw new UnreachableException();
                }
            }

            if (_resolvedLocations.Count == previousCount)
                break;
        }
        
        Vector2 shovelLocation = _resolvedLocations["SHOVEL"];
        return $"{shovelLocation.X},{shovelLocation.Y}";
    }

    private static Result PartTwo(string input)
    {
        // don't run this for sample as no X available.
        // check for CS as this does exist for main input.txt
        if (!_resolvedLocations.ContainsKey("CS")) return "No solution";
        
        List<Location> equations = ParseInput(input);
        var variables = equations
            .SelectMany(loc => loc.Instruction switch {
                Direct d => new[] { loc.Name },
                Relative r => [loc.Name, r.From],
                Between b => [loc.Name, b.A, b.B],
                _ => throw new UnreachableException()
            }).Where(name => !_resolvedLocations.ContainsKey(name))
            .Distinct()
            .ToList();

        int rows = equations.Count;
        int cols = variables.Count;
        Matrix matrix = new (rows, cols + 2);

        matrix.AddTerm = (row, name, coefficient) => {
            if (_resolvedLocations.TryGetValue(name, out Vector2 point)) {
                matrix[row, cols] -= coefficient * (double)point.X;
                matrix[row, cols + 1] -= coefficient * (double)point.Y;
            } else {
                matrix[row, variables.IndexOf(name)] += coefficient;
            }
        };

        for (var r = 0; r < rows; r++) {
            Location equation = equations[r];

            switch (equation.Instruction) {
                case Direct direct:
                    matrix[r, cols] = direct.Coord.X;
                    matrix[r, cols + 1] = direct.Coord.Y;
                    matrix.AddTerm(r, equation.Name, 1);
                    break;
                case Relative relative:
                    matrix[r, cols] = relative.Offset.X;
                    matrix[r, cols + 1] = relative.Offset.Y;
                    matrix.AddTerm(r, equation.Name, 1);
                    matrix.AddTerm(r, relative.From, -1);
                    break;
                case Between between:
                    matrix.AddTerm(r, equation.Name, 2);
                    matrix.AddTerm(r, between.A, -1);
                    matrix.AddTerm(r, between.B, -1);
                    break;
                default:
                    throw new UnreachableException();
            }
        }
        
        List<int> pivots = GaussJordanElimination(matrix, 2);

        int targetCol = variables.IndexOf("X");
        int targetRow = pivots.IndexOf(targetCol);
        var x = (int)Math.Round(matrix[targetRow, cols]);
        var y = (int)Math.Round(matrix[targetRow, cols + 1]);
        
        return $"{x},{y}";
    }
    
    public static List<int> GaussJordanElimination(Matrix matrix, int augmentedCols = 0) {
        const double epsilon = 1e-9;
        List<int> pivots = [];
        int pivot = 0;

        for (var c = 0; c < matrix.Cols - augmentedCols && pivot < matrix.Rows; c++) {
            int best = pivot;

            for (int r = pivot + 1; r < matrix.Rows; r++)
                if (Math.Abs(matrix[r, c]) > Math.Abs(matrix[best, c]))
                    best = r;
            if (Math.Abs(matrix[best, c]) < epsilon)
                continue;
            matrix.SwapRows(pivot, best);
            matrix.ScaleRow(pivot, 1 / matrix[pivot, c]);

            for (var r = 0; r < matrix.Rows; r++) {
                if (r == pivot)
                    continue;
                double factor = matrix[r, c];
                if (Math.Abs(factor) > epsilon)
                    matrix.AddRows(r, pivot, -factor);
            }

            pivots.Add(c);
            pivot++;
        }

        return pivots;
    }
    
    private static List<Location> ParseInput(string input)
    {
        List<Location> locations = [];
        string[] lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        foreach (string line in lines) {
            (string name, string instruction) = line.Split(" is ").ToTuplePair();
            var instr = new Instruction();
            if (instruction.Contains("from")) {
                (string delta, string from) = instruction.Split(" from ").ToTuplePair();
                (int dx, int dy) = delta.Split(',').ToIntTuplePair();
                instr = new Relative(new Vector2(dx, dy), from);
            }
            else if (instruction.StartsWith("between")) {
                (string pos1, string pos2) = instruction[8 ..].Split(" and ").ToTuplePair();
                instr = new Between(pos1, pos2);
            }
            else if (instruction.StartsWith("at")) {
                (int x, int y) = instruction[3 ..].Split(',').ToIntTuplePair();
                instr = new Direct(new Vector2(x, y));
            }
            locations.Add(new Location(name, instr!));
        }

        return locations;
    }
}