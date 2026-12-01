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
        if (args.Length == 0)
        {
            Console.Write("No input files specified in command line");
            return 1;
        }

        return Execute(args, AocArgs, PartOne, PartTwo);
    }

    private static Result PartOne(string input)
    {
        var codes = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToIntArray();

        var dict = new Dictionary<int, int>();
        foreach (var code in codes)
        {
            ref var count = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, code, out _);
            count++;
        }

        var highest = new (int value, int count)[3];
        foreach (var (code, count) in dict)
        {
            if (count < highest[2].count)
                continue;
            
            if (count > highest[0].count)
            {
                highest[2] = highest[1];
                highest[1] = highest[0];
                highest[0] = (code, count);
            }
            else if (count > highest[1].count)
            {
                highest[2] = highest[1];
                highest[1] = (code, count);
            }
            else if (count > highest[2].count)
            {
                highest[2] = (code, count);
            }
        }

        return highest[0].value * highest[1].value * highest[2].value;
    }

    private static Result PartTwo(string input)
    {
        var codes = input.Split('\n', StringSplitOptions.RemoveEmptyEntries).ToIntArray();

        var dict = new Dictionary<int, int>();
        foreach (var code in codes)
        {
            ref var count = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, code, out _);
            count++;
        }

        (int value, int count)[] lowest =
        [
            (int.MaxValue, int.MaxValue),
            (int.MaxValue, int.MaxValue),
            (int.MaxValue, int.MaxValue)
        ];
        foreach (var (code, count) in dict)
        {
            if (count > lowest[2].count)
                continue;

            if (count < lowest[0].count)
            {
                lowest[2] = lowest[1];
                lowest[1] = lowest[0];
                lowest[0] = (code, count);
            }
            else if (count < lowest[1].count)
            {
                lowest[2] = lowest[1];
                lowest[1] = (code, count);
            }
            else if (count < lowest[2].count)
            {
                lowest[2] = (code, count);
            }
        }

        return lowest[0].value * lowest[1].value * lowest[2].value;
    }
}