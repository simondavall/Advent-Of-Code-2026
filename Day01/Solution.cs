#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

using System.Runtime.InteropServices;
using AocHelper;

namespace Aoc.Day01;

internal abstract class Solution : AocBase
{
    private static readonly AocArgs AocArgs = new()
    {
        Title = "\n## Day 1: Dusty Shed ##",
        AdventOfCode = "https://adventofcode.com/2026/day/1",
        ExpectedPartOne = 182499840,
        ExpectedPartTwo = 138043584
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
        var codes = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToIntArray();

        var dict = new Dictionary<int, int>();
        foreach (var code in codes) {
            ref var count = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, code, out _);
            count++;
        }
        
        var topThreeCodes = dict
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Select(x => x.Key);
        
        return topThreeCodes.Aggregate<int, long>(1, (current, n) => current * n);
    }

    private static Result PartTwo(string input)
    {
        var codes = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToIntArray();

        var dict = new Dictionary<int, int>();
        foreach (var code in codes) {
            ref var count = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, code, out _);
            count++;
        }

        var bottomThreeCodes = dict
            .OrderBy(x => x.Value)
            .Take(3)
            .Select(x => x.Key);
        
        return bottomThreeCodes.Aggregate<int, long>(1, (current, n) => current * n);
    }
}